using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008E0 RID: 2272
public class CameraController : MonoBehaviour
{
	// Token: 0x06003FE3 RID: 16355 RVA: 0x00112CF4 File Offset: 0x00110EF4
	private void Awake()
	{
		CameraController.instance = this;
	}

	// Token: 0x06003FE4 RID: 16356 RVA: 0x00112CFC File Offset: 0x00110EFC
	private void Start()
	{
		this._cameraForwardElasticity = UnityEngine.Object.FindObjectsOfType<CameraFollowOnVolume>();
		this._cameraBlockedDepth = UnityEngine.Object.FindObjectsOfType<CameraBlockedDepthTrigger>();
		this._camerasOrientativeThirdPerson = UnityEngine.Object.FindObjectsOfType<CameraOrientativeThirdPerson>();
		if (GameController.instance && GameController.instance.Is2DLevel)
		{
			GameObject gameObject = GameObject.Find("SpawnPlayer");
			base.transform.rotation = Quaternion.Euler(CameraController.kStartEulerAngles2DLevel);
			base.transform.position = -CameraController.kStartForwardToDistance * CameraController.kDistanceCameraPlayerInit + gameObject.transform.position;
		}
		this._mainCamera = Camera.main;
	}

	// Token: 0x17000853 RID: 2131
	// (get) Token: 0x06003FE5 RID: 16357 RVA: 0x00112DA4 File Offset: 0x00110FA4
	public static CameraController Instance
	{
		get
		{
			return CameraController.instance;
		}
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x00112DAC File Offset: 0x00110FAC
	private void Update()
	{
		switch (this._typeCamera)
		{
		case CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY:
			this.UpdateDragonIsInside();
			break;
		}
		if (this._makeLookAt)
		{
			this.MakeLookAt();
		}
		if (IGameController.IGCInstance.LevelStarted && this._typeCamera == CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			this._refreshTime += Time.deltaTime;
			if (this._refreshTime > 1f)
			{
				Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
				if (this._camerasBehaviour.ContainsKey(this._typeCamera))
				{
					CameraOrientativeTrigger cameraOrientativeTrigger = this._camerasBehaviour[this._typeCamera] as CameraOrientativeTrigger;
					if (cameraOrientativeTrigger.CameraVolume != null && !cameraOrientativeTrigger.CameraVolume.GetComponent<Collider>().bounds.Contains(position))
					{
						this.SwitchToBoundedCameraTrigger();
					}
				}
				else
				{
					this.SwitchToBoundedCameraTrigger();
				}
				this._refreshTime -= 1f;
			}
		}
		if (this._endAnimationEnabled)
		{
			this.CheckAnimation();
		}
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x00112EE4 File Offset: 0x001110E4
	private void CheckAnimation()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > 3f)
		{
			base.transform.position = this._endPointCamera;
			base.transform.rotation = this._endRotationCamera;
			if (this._deltaTime >= 3f)
			{
				this._endAnimationEnabled = false;
				if (this._callbackEndPositionCamera != null)
				{
					this._callbackEndPositionCamera();
				}
			}
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startEndAnimationPoint, this._endPointCamera, HelperEaseCurves.GetLerpEaseOut(this._deltaTime / 3f));
			base.transform.rotation = Quaternion.Slerp(this._startEndAnimationRotation, this._endRotationCamera, HelperEaseCurves.GetLerpEaseOut(this._deltaTime / 3f));
		}
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x00112FC4 File Offset: 0x001111C4
	public void Shake(float time, Vector3 localMovement, bool isLocal)
	{
		iTween.ShakePosition(this._mainCamera.gameObject, iTween.Hash(new object[]
		{
			"amount",
			localMovement,
			"time",
			time,
			"islocal",
			isLocal,
			"oncomplete",
			"UnlockCamera",
			"oncompletetarget",
			base.gameObject
		}));
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = this._camerasBehaviour[this._typeCamera] as CameraOrientativeTrigger;
			cameraOrientativeTrigger.SetFreezeCamera(true);
		}
	}

	// Token: 0x06003FE9 RID: 16361 RVA: 0x0011306C File Offset: 0x0011126C
	public void UnlockCamera()
	{
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = this._camerasBehaviour[this._typeCamera] as CameraOrientativeTrigger;
			cameraOrientativeTrigger.SetFreezeCamera(false);
		}
	}

	// Token: 0x06003FEA RID: 16362 RVA: 0x001130A4 File Offset: 0x001112A4
	public void SetEndCamera(Action callbackEndMovement)
	{
		this._endPointCamera = this.DummyPointEndAnimation.transform.position;
		this._endRotationCamera = this.DummyPointEndAnimation.transform.rotation;
		this._callbackEndPositionCamera = callbackEndMovement;
		this._startEndAnimationPoint = base.transform.position;
		this._startEndAnimationRotation = base.transform.rotation;
		this._endAnimationEnabled = true;
	}

	// Token: 0x06003FEB RID: 16363 RVA: 0x00113110 File Offset: 0x00111310
	public void SwitchToBoundedCameraTrigger()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		for (int i = 0; i < this._camerasOrientativeThirdPerson.Length; i++)
		{
			if (this._camerasOrientativeThirdPerson[i].GetComponent<Collider>().bounds.Contains(position))
			{
				this._camerasOrientativeThirdPerson[i].PlayerEntersTrigger();
			}
		}
	}

	// Token: 0x06003FEC RID: 16364 RVA: 0x00113180 File Offset: 0x00111380
	private DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	// Token: 0x06003FED RID: 16365 RVA: 0x00113194 File Offset: 0x00111394
	private void MakeLookAt()
	{
		this._deltaTimeLookAt += Time.deltaTime;
		if (this._deltaTimeLookAt > 1f)
		{
			this._makeLookAt = false;
			this._deltaTimeLookAt = 0f;
		}
		else
		{
			Camera.main.transform.LookAt(this.GetDragon().transform.position);
		}
	}

	// Token: 0x06003FEE RID: 16366 RVA: 0x001131FC File Offset: 0x001113FC
	public void SetCameraDead(bool isEndLevel, EventDelegate.Callback callback = null)
	{
		CameraDragonLand cameraDragonLand;
		if (this._camerasBehaviour != null && this._typeCamera == CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO && this._camerasBehaviour.TryGetValue(this._typeCamera, out cameraDragonLand) && cameraDragonLand != null)
		{
			CameraRailAutomatic cameraRailAutomatic = (CameraRailAutomatic)cameraDragonLand;
			cameraRailAutomatic.StopCamera = true;
			if (!isEndLevel)
			{
				this.FadeOut(0.5f, callback);
			}
		}
	}

	// Token: 0x06003FEF RID: 16367 RVA: 0x00113264 File Offset: 0x00111464
	public void PrepareCameraDead(ProxyPlayer player)
	{
		bool isEndLevel = false;
		if (player.GetDragon() != null && player.GetDragon().GetComponent<LifePlayer>() != null)
		{
			isEndLevel = (player.GetDragon().GetComponent<LifePlayer>().GetHP() <= 0);
		}
		CameraController.Instance.SetCameraDead(isEndLevel, null);
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x001132C0 File Offset: 0x001114C0
	public void SavePositionDead()
	{
		this._previousRotationCamera = base.transform.rotation;
		this._haveSetPreviousRotation = true;
		CameraDragonLand cameraDragonLand;
		if (this._camerasBehaviour != null && this._typeCamera == CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED && this._camerasBehaviour.TryGetValue(this._typeCamera, out cameraDragonLand) && cameraDragonLand != null)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = (CameraOrientativeTrigger)cameraDragonLand;
			cameraOrientativeTrigger.CanApplyKinematic = false;
		}
	}

	// Token: 0x06003FF1 RID: 16369 RVA: 0x00113330 File Offset: 0x00111530
	private void RestoreRotationDead()
	{
		if (!this._haveSetPreviousRotation)
		{
			return;
		}
		Vector3 eulerAngles = this._previousRotationCamera.eulerAngles;
		eulerAngles.z = 0f;
		this._previousRotationCamera = Quaternion.Euler(eulerAngles);
		base.transform.rotation = this._previousRotationCamera;
		this._previousRotationCamera = Quaternion.identity;
	}

	// Token: 0x06003FF2 RID: 16370 RVA: 0x0011338C File Offset: 0x0011158C
	public void RestorePositionDead(bool takeDamage)
	{
		CameraDragonLand cameraDragonLand;
		if (this._typeCamera != CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO)
		{
			this.RestoreRotationDead();
		}
		else if (this._camerasBehaviour != null && this._camerasBehaviour.TryGetValue(this._typeCamera, out cameraDragonLand) && cameraDragonLand != null)
		{
			CameraRailAutomatic cRA = (CameraRailAutomatic)cameraDragonLand;
			cRA.RestoreCameraToPlayerPosition();
			this.FadeIn(0.5f, null);
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate()
			{
				cRA.RestoreMovementCamera(takeDamage);
			};
		}
		CameraDragonLand cameraDragonLand2;
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED && this._camerasBehaviour != null && this._camerasBehaviour.TryGetValue(this._typeCamera, out cameraDragonLand2) && cameraDragonLand2 != null)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = (CameraOrientativeTrigger)cameraDragonLand2;
			cameraOrientativeTrigger.CanApplyKinematic = true;
		}
	}

	// Token: 0x06003FF3 RID: 16371 RVA: 0x00113498 File Offset: 0x00111698
	public void EnabledCamera(CameraController.TypeCamera type)
	{
		this.SwitchCamera(type);
	}

	// Token: 0x06003FF4 RID: 16372 RVA: 0x001134A4 File Offset: 0x001116A4
	public void EnabledCamera()
	{
		if (this._camerasBehaviour != null && this._camerasBehaviour.ContainsKey(this._typeCamera))
		{
			this._camerasBehaviour[this._typeCamera].enabled = true;
		}
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x001134EC File Offset: 0x001116EC
	public float AddOffsetHeight(float offset)
	{
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY)
		{
			CameraForwardElasticity cameraForwardElasticity = this._camerasBehaviour[this._typeCamera] as CameraForwardElasticity;
			if (cameraForwardElasticity)
			{
				return cameraForwardElasticity.AddOffsetHeight(offset);
			}
		}
		return 0f;
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x00113534 File Offset: 0x00111734
	private void SwitchAddCamera(CameraController.TypeCamera type)
	{
		CameraDragonLand cameraDragonLand = null;
		switch (type)
		{
		case CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraOrientativeTrigger>();
			break;
		case CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraForwardElasticity>();
			break;
		case CameraController.TypeCamera.CAMERA_ON_RAILS:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRail>();
			break;
		case CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRailAutomatic>();
			break;
		case CameraController.TypeCamera.CAMERA_ON_RAILS_BASIC:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRailBasic>();
			break;
		case CameraController.TypeCamera.CAMERA_HIDDEN_SPACES:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<StaticCamera>();
			break;
		case CameraController.TypeCamera.CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraFollowInsideVolume>();
			break;
		}
		if (cameraDragonLand != null)
		{
			this._camerasBehaviour[type] = cameraDragonLand;
		}
	}

	// Token: 0x06003FF7 RID: 16375 RVA: 0x0011363C File Offset: 0x0011183C
	public CameraDragonLand GetCamera(CameraController.TypeCamera type)
	{
		if (this._camerasBehaviour != null && this._camerasBehaviour.ContainsKey(type))
		{
			return this._camerasBehaviour[type];
		}
		return null;
	}

	// Token: 0x06003FF8 RID: 16376 RVA: 0x00113674 File Offset: 0x00111874
	public MonoBehaviour SwitchCamera(CameraController.TypeCamera type)
	{
		this._typeCamera = type;
		foreach (KeyValuePair<CameraController.TypeCamera, CameraDragonLand> keyValuePair in this._camerasBehaviour)
		{
			keyValuePair.Value.enabled = false;
		}
		if (!this._camerasBehaviour.ContainsKey(type))
		{
			this.SwitchAddCamera(type);
		}
		else
		{
			this._camerasBehaviour[type].enabled = true;
		}
		return this._camerasBehaviour[type];
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x00113724 File Offset: 0x00111924
	public void SaveState()
	{
		this._previousPositionCamera = base.transform.position;
		this._previousRotationCamera = base.transform.rotation;
	}

	// Token: 0x06003FFA RID: 16378 RVA: 0x00113754 File Offset: 0x00111954
	public void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if (this._camerasBehaviour != null && this._camerasBehaviour.ContainsKey(this._typeCamera))
		{
			this._camerasBehaviour[this._typeCamera].ForceEndPosition(ref outPosition, ref rotation);
		}
	}

	// Token: 0x06003FFB RID: 16379 RVA: 0x00113790 File Offset: 0x00111990
	public void MoveCamera(Transform dummyCamera)
	{
		if (dummyCamera)
		{
			this._dummyPoint = dummyCamera;
			base.transform.position = dummyCamera.position;
			base.transform.rotation = dummyCamera.rotation;
			this._previousFov = base.transform.GetComponent<Camera>().fieldOfView;
			base.transform.GetComponent<Camera>().fieldOfView = dummyCamera.GetComponent<Camera>().fieldOfView;
		}
	}

	// Token: 0x06003FFC RID: 16380 RVA: 0x00113804 File Offset: 0x00111A04
	public Transform GetDummyPoint()
	{
		return this._dummyPoint;
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x0011380C File Offset: 0x00111A0C
	public void EnabledTriggersCamera(bool enabled)
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("TriggersCamera");
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			if (gameObject.transform.GetChild(i) && gameObject.transform.GetChild(i).GetComponent<Collider>())
			{
				gameObject.transform.GetChild(i).GetComponent<Collider>().enabled = enabled;
			}
			else if (gameObject.transform.GetChild(i) && gameObject.transform.GetChild(i).childCount > 0 && gameObject.transform.GetChild(i).GetChild(0).GetComponent<Collider>())
			{
				gameObject.transform.GetChild(i).GetChild(0).GetComponent<Collider>().enabled = enabled;
			}
		}
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x001138F8 File Offset: 0x00111AF8
	public void RestoreFov()
	{
		if (this._previousFov != -1f)
		{
			this._dummyPoint = null;
			base.transform.GetComponent<Camera>().fieldOfView = this._previousFov;
			this._previousFov = -1f;
		}
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x00113940 File Offset: 0x00111B40
	public void RestoreCamera()
	{
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_ON_RAILS_BASIC)
		{
			base.transform.position = this._previousPositionCamera;
			base.transform.rotation = this._previousRotationCamera;
		}
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x0011397C File Offset: 0x00111B7C
	public bool DragonIsInside()
	{
		return this._dragonIsInsideVolume;
	}

	// Token: 0x06004001 RID: 16385 RVA: 0x00113984 File Offset: 0x00111B84
	private void UpdateDragonIsInsideOnRailBasic()
	{
		this._dragonIsInsideVolume = false;
		for (int i = 0; i < this._cameraBlockedDepth.Length; i++)
		{
			this._dragonIsInsideVolume = this._cameraBlockedDepth[i].GetDragonIsInside();
			if (this._dragonIsInsideVolume)
			{
				break;
			}
		}
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x001139D4 File Offset: 0x00111BD4
	private void UpdateDragonIsInside()
	{
		this._dragonIsInsideVolume = false;
		for (int i = 0; i < this._cameraForwardElasticity.Length; i++)
		{
			this._dragonIsInsideVolume = this._cameraForwardElasticity[i].GetDragonIsInside();
			if (this._dragonIsInsideVolume)
			{
				break;
			}
		}
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x00113A24 File Offset: 0x00111C24
	public void FadeOut(float timeFade, EventDelegate.Callback callback)
	{
		GameController.instance.GuiMain.SpriteFadePanel.alpha = 0f;
		GameController.instance.GuiMain.SpriteFade.enabled = true;
		TweenAlpha tweenAlpha = TweenAlpha.Begin(GameController.instance.GuiMain.SpriteFadePanel.gameObject, timeFade, 1f);
		tweenAlpha.ignoreTimeScale = true;
		if (callback != null)
		{
			tweenAlpha.SetOnFinished(callback);
		}
	}

	// Token: 0x06004004 RID: 16388 RVA: 0x00113A94 File Offset: 0x00111C94
	public void FadeIn(float timeFade, EventDelegate.Callback callback)
	{
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = timeFade + 0.1f;
		waitForSecondsUpdate.Callback = new Action(this.FinishTransitionFade);
		TweenAlpha tweenAlpha = TweenAlpha.Begin(GameController.instance.GuiMain.SpriteFadePanel.gameObject, timeFade, 0f);
		tweenAlpha.ignoreTimeScale = true;
		if (callback != null)
		{
			tweenAlpha.SetOnFinished(callback);
		}
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x00113B00 File Offset: 0x00111D00
	public void RestoreParameters()
	{
		this._camerasBehaviour[this._typeCamera].RestoreParameters();
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x00113B18 File Offset: 0x00111D18
	public void DisableCamera()
	{
		if (this._camerasBehaviour != null && this._camerasBehaviour.ContainsKey(this._typeCamera))
		{
			this._camerasBehaviour[this._typeCamera].enabled = false;
		}
	}

	// Token: 0x06004007 RID: 16391 RVA: 0x00113B60 File Offset: 0x00111D60
	public bool IsCameraScroll()
	{
		return this._typeCamera == CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO;
	}

	// Token: 0x06004008 RID: 16392 RVA: 0x00113B6C File Offset: 0x00111D6C
	public bool IsDeadByCamera()
	{
		return this._typeCamera == CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO && ((CameraRailAutomatic)this._camerasBehaviour[this._typeCamera]).IsDead;
	}

	// Token: 0x06004009 RID: 16393 RVA: 0x00113BA4 File Offset: 0x00111DA4
	public void SetDeadByCamera()
	{
		((CameraRailAutomatic)this._camerasBehaviour[this._typeCamera]).IsDead = true;
	}

	// Token: 0x0600400A RID: 16394 RVA: 0x00113BC4 File Offset: 0x00111DC4
	public bool IsCameraScrollTakingDamage()
	{
		return this._camerasBehaviour[this._typeCamera] is CameraRailAutomatic && ((CameraRailAutomatic)this._camerasBehaviour[this._typeCamera]).IsTakingDamage;
	}

	// Token: 0x0600400B RID: 16395 RVA: 0x00113C00 File Offset: 0x00111E00
	public void StopCameraScroll()
	{
		if (this._typeCamera == CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO)
		{
			((CameraRailAutomatic)this._camerasBehaviour[this._typeCamera]).StopCameraDead();
		}
	}

	// Token: 0x0600400C RID: 16396 RVA: 0x00113C2C File Offset: 0x00111E2C
	private void FinishTransitionFade()
	{
		if (GUIMain.Instance)
		{
			GUIMain.Instance.ResetFadePanel();
		}
	}

	// Token: 0x0600400D RID: 16397 RVA: 0x00113C48 File Offset: 0x00111E48
	public void EnableCameraController(bool enabled)
	{
		if (this._camerasBehaviour.ContainsKey(this._typeCamera))
		{
			this._camerasBehaviour[this._typeCamera].enabled = enabled;
			base.enabled = enabled;
		}
	}

	// Token: 0x04003275 RID: 12917
	private const float kMaxTimeEndPointAnimation = 3f;

	// Token: 0x04003276 RID: 12918
	private const float kMaxTimeAfterEndPointAnimation = 3f;

	// Token: 0x04003277 RID: 12919
	private const float kMaxTimeLookAt = 1f;

	// Token: 0x04003278 RID: 12920
	public GameObject DummyPointEndAnimation;

	// Token: 0x04003279 RID: 12921
	private static readonly Vector3 kStartForwardToDistance = new Vector3(-0.2f, -0.4f, 0.9f);

	// Token: 0x0400327A RID: 12922
	private static readonly Vector3 kStartEulerAngles2DLevel = Vector3.right;

	// Token: 0x0400327B RID: 12923
	private static readonly float kDistanceCameraPlayerInit = 14f;

	// Token: 0x0400327C RID: 12924
	private static CameraController instance = null;

	// Token: 0x0400327D RID: 12925
	private CameraFollowOnVolume[] _cameraForwardElasticity;

	// Token: 0x0400327E RID: 12926
	private CameraBlockedDepthTrigger[] _cameraBlockedDepth;

	// Token: 0x0400327F RID: 12927
	private CameraOrientativeThirdPerson[] _camerasOrientativeThirdPerson;

	// Token: 0x04003280 RID: 12928
	private bool _dragonIsInsideVolume;

	// Token: 0x04003281 RID: 12929
	private Transform _dummyPoint;

	// Token: 0x04003282 RID: 12930
	private float _previousFov = -1f;

	// Token: 0x04003283 RID: 12931
	private Vector3 _previousPositionCamera = Vector3.zero;

	// Token: 0x04003284 RID: 12932
	private Quaternion _previousRotationCamera = Quaternion.identity;

	// Token: 0x04003285 RID: 12933
	private bool _makeLookAt;

	// Token: 0x04003286 RID: 12934
	private float _deltaTimeLookAt;

	// Token: 0x04003287 RID: 12935
	private bool _haveSetPreviousRotation;

	// Token: 0x04003288 RID: 12936
	private Vector3 _endPointCamera = Vector3.zero;

	// Token: 0x04003289 RID: 12937
	private Quaternion _endRotationCamera = Quaternion.identity;

	// Token: 0x0400328A RID: 12938
	private Action _callbackEndPositionCamera;

	// Token: 0x0400328B RID: 12939
	private Vector3 _startEndAnimationPoint = Vector3.zero;

	// Token: 0x0400328C RID: 12940
	private Quaternion _startEndAnimationRotation = Quaternion.identity;

	// Token: 0x0400328D RID: 12941
	private Camera _mainCamera;

	// Token: 0x0400328E RID: 12942
	private bool _endAnimationEnabled;

	// Token: 0x0400328F RID: 12943
	private float _deltaTime;

	// Token: 0x04003290 RID: 12944
	private CameraController.TypeCamera _typeCamera;

	// Token: 0x04003291 RID: 12945
	private Dictionary<CameraController.TypeCamera, CameraDragonLand> _camerasBehaviour = new Dictionary<CameraController.TypeCamera, CameraDragonLand>();

	// Token: 0x04003292 RID: 12946
	private float _refreshTime;

	// Token: 0x020008E1 RID: 2273
	public enum TypeCamera
	{
		// Token: 0x04003294 RID: 12948
		CAMERA_THIRD_PERSON_FIXED,
		// Token: 0x04003295 RID: 12949
		CAMERA_FORWARD_ELASTICITY,
		// Token: 0x04003296 RID: 12950
		CAMERA_ON_RAILS,
		// Token: 0x04003297 RID: 12951
		CAMERA_ON_RAILS_AUTO,
		// Token: 0x04003298 RID: 12952
		CAMERA_ON_RAILS_BASIC,
		// Token: 0x04003299 RID: 12953
		CAMERA_HIDDEN_SPACES,
		// Token: 0x0400329A RID: 12954
		CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD
	}
}
