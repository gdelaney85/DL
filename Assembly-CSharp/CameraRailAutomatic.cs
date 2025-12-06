using System;
using UnityEngine;

// Token: 0x020008EF RID: 2287
public class CameraRailAutomatic : CameraDragonLand
{
	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x06004089 RID: 16521 RVA: 0x00117D2C File Offset: 0x00115F2C
	// (set) Token: 0x06004088 RID: 16520 RVA: 0x00117D20 File Offset: 0x00115F20
	public bool StopCamera
	{
		get
		{
			return this._stopCamera;
		}
		set
		{
			this._stopCamera = value;
		}
	}

	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x0600408B RID: 16523 RVA: 0x00117D40 File Offset: 0x00115F40
	// (set) Token: 0x0600408A RID: 16522 RVA: 0x00117D34 File Offset: 0x00115F34
	public bool IsDead
	{
		get
		{
			return this._isInDeadMode;
		}
		set
		{
			this._isInDeadMode = value;
		}
	}

	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x0600408C RID: 16524 RVA: 0x00117D48 File Offset: 0x00115F48
	public bool IsTakingDamage
	{
		get
		{
			return this._canFreezeFinalCoin;
		}
	}

	// Token: 0x0600408D RID: 16525 RVA: 0x00117D50 File Offset: 0x00115F50
	private void Start()
	{
		this._damage = (float)GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, "AUTO_SCROLL", base.gameObject.name).Damage;
	}

	// Token: 0x0600408E RID: 16526 RVA: 0x00117D98 File Offset: 0x00115F98
	private Transform GetMinDistance(Transform route, DragonCharacterController dcc)
	{
		float num = 1000f;
		Transform result = null;
		for (int i = 0; i < route.childCount; i++)
		{
			float num2 = Vector3.Magnitude(dcc.transform.position - route.GetChild(i).position);
			if (num2 < num)
			{
				result = route.GetChild(i);
				num = num2;
				this._index = i + 1;
			}
		}
		return result;
	}

	// Token: 0x0600408F RID: 16527 RVA: 0x00117E04 File Offset: 0x00116004
	private void TakesDamage()
	{
		UIController.Instance.ShowBlockScreen(false);
		DragonCharacterController dragon = base.GetDragon();
		dragon.GetInputController().IgnoreInput = true;
		this._endPoint = PhysicsHelper.GetGroundCollision(Camera.main.transform.position, Camera.main.transform.forward);
		dragon.transform.LookAt(this._endPoint);
		dragon.DisableShadow();
		GameController.instance.GuiMain.DoFlash();
		this._takesDamage = true;
		this._canFreezeFinalCoin = true;
		this._deltaTime = 0f;
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			DragonAnimationDeadCameraScroll dragonAnimationDeadCameraScroll = dragon.gameObject.AddComponent<DragonAnimationDeadCameraScroll>();
			dragonAnimationDeadCameraScroll.MaxTimeAnimation = CameraRailAutomatic.kMaxTimeAppearDragon;
			dragonAnimationDeadCameraScroll.endPoint = this._endPoint;
		}
		else
		{
			dragon.GetLifePlayer().TakesDamage(dragon.GetLifePlayer().GetHP(), "CameraRailAutomatic");
			GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
			gameModeMicro.SetDeathSource("CameraRailAutomatic");
			gameModeMicro.GameLose();
			this._stopCamera = true;
			this.IsDead = true;
			this._takesDamage = false;
			this._canFreezeFinalCoin = false;
		}
		dragon.GetCollisionController().TemporallyInmuneInGUIScene(2f);
	}

	// Token: 0x06004090 RID: 16528 RVA: 0x00117F38 File Offset: 0x00116138
	public void StopCameraDead()
	{
		this._stopCamera = true;
		this.IsDead = true;
		this._takesDamage = false;
		this._canFreezeFinalCoin = false;
	}

	// Token: 0x06004091 RID: 16529 RVA: 0x00117F58 File Offset: 0x00116158
	private void UpdateAnimationDeadDragon(ProxyPlayer dcc)
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > CameraRailAutomatic.kMaxTimeAppearDragon * 0.5f && !GameController.instance.LevelEnded)
		{
			if (dcc.GetDragon().GetLifePlayer().GetHP() <= 0)
			{
				GameController.instance.LevelEnded = true;
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
				GameController.instance.GameMode.GameLose(false);
				dcc.GetDragon().Dead();
			}
			else
			{
				this._takesDamage = false;
				this._deltaTime = 0f;
				this._stopCamera = true;
				CameraController.Instance.SetCameraDead(false, null);
				WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
				waitForSecondsUpdate.Callback = new Action(this.RestorePlayer);
				waitForSecondsUpdate.MaxTime = 0.5f;
			}
		}
	}

	// Token: 0x06004092 RID: 16530 RVA: 0x00118044 File Offset: 0x00116244
	public void RestorePlayer()
	{
		UIController.Instance.HideBlockScreen();
		DragonCharacterController dragon = base.GetDragon();
		DragonAnimationDeadCameraScroll component = dragon.GetComponent<DragonAnimationDeadCameraScroll>();
		if (component)
		{
			component.InstantDestroy = true;
		}
		IGameController.IGCInstance.RestartController.ResetPosition();
		GameObject gRespawn = UnityEngine.Object.Instantiate(ResourcesEx.Load("tornado_spawn"), dragon.transform.position, Quaternion.identity) as GameObject;
		this._canFreezeFinalCoin = false;
		WaitForSecondsUpdate waitForSecondsUpdate = gRespawn.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 1f;
		waitForSecondsUpdate.Callback = delegate()
		{
			gRespawn.GetComponentInChildren<ParticleSystem>().Stop();
			UnityEngine.Object.Destroy(gRespawn, 1f);
		};
		CameraController.Instance.RestorePositionDead(true);
	}

	// Token: 0x06004093 RID: 16531 RVA: 0x001180F8 File Offset: 0x001162F8
	public void ConfigureParameters(Transform route, float ElasticityCamera, Transform dummy, float timeBetweenNodes)
	{
		DragonCharacterController dragon = base.GetDragon();
		if (this._configurationReady)
		{
			return;
		}
		this._maxTimeBetweenPoints = timeBetweenNodes;
		this._deltaTime = 0f;
		this._route = route;
		this._startPositionCamera = Camera.main.transform.position;
		this._startRotationCamera = Camera.main.transform.rotation;
		this._currentPointInRail = this.GetMinDistance(route, dragon);
		if (this._index < this._route.childCount - 1)
		{
			this._nextPointInRail = this._route.GetChild(this._index);
		}
		else
		{
			this._nextPointInRail = this._currentPointInRail;
		}
		float num = Vector3.Distance(this._nextPointInRail.position, this._currentPointInRail.position);
		this._velocity = num / this._maxTimeBetweenPoints;
		this._dummyEndPosition = dummy.position;
		this._dummyEndRotation = dummy.rotation;
		this._endPoint = this._currentPointInRail.position;
		this._elasticityCamera = ElasticityCamera;
		this._kinematicActive = true;
		this._distanceForward = Vector3.Distance(dragon.transform.position, this._dummyEndPosition);
		this._forwardDirection = (dragon.transform.position - this._dummyEndPosition).normalized;
		this._configurationReady = true;
	}

	// Token: 0x06004094 RID: 16532 RVA: 0x00118254 File Offset: 0x00116454
	public void ConfigureDeadZones(bool leftDead, bool upDead, bool rightDead, bool downDead)
	{
		this._leftDead = leftDead;
		this._upDead = upDead;
		this._rightDead = rightDead;
		this._downDead = downDead;
	}

	// Token: 0x06004095 RID: 16533 RVA: 0x00118274 File Offset: 0x00116474
	public void RestoreMovementCamera(bool takeDamage)
	{
		bool isMicroLevel = IGameController.IGCInstance.IsMicroLevel();
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		DragonCharacterController dcc = base.GetDragon();
		if (takeDamage && !isMicroLevel)
		{
			dcc.GetLifePlayer().TakesDamage((int)this._damage, "CameraRailAutomatic");
		}
		waitForSecondsUpdate.MaxTime = 1f;
		waitForSecondsUpdate.Callback = delegate()
		{
			if (dcc.GetLifePlayer().GetHP() > 0 || isMicroLevel)
			{
				this.IsDead = false;
				this.StopCamera = false;
				dcc.GetInputController().IgnoreInput = false;
				this.ReloadPositionInViewportPoint();
				dcc.EnableShadow();
			}
			else
			{
				this.IsDead = false;
				GameController.instance.GameMode.GameLose(false);
			}
		};
	}

	// Token: 0x06004096 RID: 16534 RVA: 0x00118300 File Offset: 0x00116500
	public void RestoreCameraToPlayerPosition()
	{
		this._currentPointInRail = this.GetMinDistance(this._route, base.GetDragon());
		this._index = Mathf.Min(this._index, this._route.childCount - 1);
		this._nextPointInRail = this._route.GetChild(this._index);
		float num = Vector3.Distance(this._nextPointInRail.position, this._currentPointInRail.position);
		this._deltaTimeBetweenPoints = 0f;
		this._maxTimeBetweenPoints = num / this._velocity;
		this._endPoint = this._currentPointInRail.position;
		base.transform.rotation = this._dummyEndRotation;
		base.transform.position = this._endPoint - this._forwardDirection * this._distanceForward;
	}

	// Token: 0x06004097 RID: 16535 RVA: 0x001183D8 File Offset: 0x001165D8
	private void DisableKinematic()
	{
		this._kinematicActive = false;
		this._endPoint = Camera.main.transform.position;
	}

	// Token: 0x06004098 RID: 16536 RVA: 0x001183F8 File Offset: 0x001165F8
	private bool IsOutsideCamera()
	{
		bool flag = false || (this._leftDead && this._localPositionByCamera.x < -0.05f) || (this._rightDead && this._localPositionByCamera.x > 1.05f) || (this._upDead && this._localPositionByCamera.y > 1.05f) || (this._downDead && this._localPositionByCamera.y < -0.05f);
		return flag && !this._takesDamage;
	}

	// Token: 0x06004099 RID: 16537 RVA: 0x001184C4 File Offset: 0x001166C4
	public void ReloadPositionInViewportPoint()
	{
		this._localPositionByCamera = base.transform.GetComponent<Camera>().WorldToViewportPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
	}

	// Token: 0x0600409A RID: 16538 RVA: 0x00118500 File Offset: 0x00116700
	private void FixedUpdate()
	{
		if (this._stopCamera)
		{
			return;
		}
		ProxyPlayer proxyDragon = base.GetProxyDragon();
		if (proxyDragon == null || !proxyDragon.IsValidDragon())
		{
			return;
		}
		if (GameController.instance && !GameController.instance.LevelEnded && this.IsOutsideCamera() && !this.IsDead)
		{
			this.TakesDamage();
		}
		this._localPositionByCamera = base.transform.GetComponent<Camera>().WorldToViewportPoint(proxyDragon.GetDragon().transform.position);
		if (!this._takesDamage)
		{
			if (this._kinematicActive)
			{
				this.CheckTransitionCamera();
			}
			else
			{
				this.CheckCameraRail();
			}
		}
		else
		{
			this.UpdateAnimationDeadDragon(proxyDragon);
		}
	}

	// Token: 0x0600409B RID: 16539 RVA: 0x001185C8 File Offset: 0x001167C8
	public override void RestoreParameters()
	{
		this._takesDamage = false;
	}

	// Token: 0x0600409C RID: 16540 RVA: 0x001185D4 File Offset: 0x001167D4
	private void CheckTransitionCamera()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTime)
		{
			base.transform.rotation = this._dummyEndRotation;
			this.DisableKinematic();
		}
		else
		{
			Camera.main.transform.position = Vector3.Lerp(this._startPositionCamera, this._dummyEndPosition, this._deltaTime / this._maxTime);
			Camera.main.transform.rotation = Quaternion.Slerp(this._startRotationCamera, this._dummyEndRotation, this._deltaTime / this._maxTime);
		}
	}

	// Token: 0x0600409D RID: 16541 RVA: 0x0011867C File Offset: 0x0011687C
	private void CheckCameraRail()
	{
		this._positionCamera = Camera.main.transform.position;
		Quaternion quaternion = Camera.main.transform.rotation;
		float x = quaternion.eulerAngles.x;
		Vector3 eulerAngles = Quaternion.LookRotation(-this._currentPointInRail.right).eulerAngles;
		eulerAngles.x = x;
		Quaternion b = Quaternion.Euler(eulerAngles);
		eulerAngles = Quaternion.Slerp(quaternion, b, this._elasticityCamera * 0.1f * PrototypeHelper.GetDeltaTimeToLerp()).eulerAngles;
		eulerAngles.x = x;
		quaternion = Quaternion.Euler(eulerAngles);
		Camera.main.transform.rotation = quaternion;
		this._dummyEndRotation = base.transform.rotation;
		this._deltaTimeBetweenPoints += Time.deltaTime;
		if (this._deltaTimeBetweenPoints >= this._maxTimeBetweenPoints)
		{
			this._index++;
			if (this._index < this._route.childCount - 1)
			{
				this._deltaTimeBetweenPoints = 0f;
				this._currentPointInRail = this._nextPointInRail;
				this._nextPointInRail = this._route.GetChild(this._index);
				float num = Vector3.Distance(this._nextPointInRail.position, this._currentPointInRail.position);
				this._maxTimeBetweenPoints = num / this._velocity;
			}
		}
		this._endPoint = Vector3.Lerp(this._currentPointInRail.position, this._nextPointInRail.position, this._deltaTimeBetweenPoints / this._maxTimeBetweenPoints);
		Camera.main.transform.position = Vector3.Lerp(this._positionCamera, this._endPoint - this._forwardDirection * this._distanceForward, this._elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
	}

	// Token: 0x0400332D RID: 13101
	private const string CameraRailDamageSource = "CameraRailAutomatic";

	// Token: 0x0400332E RID: 13102
	private static readonly float kMaxTimeAppearDragon = 2f;

	// Token: 0x0400332F RID: 13103
	private float _damage = 20f;

	// Token: 0x04003330 RID: 13104
	private Transform _route;

	// Token: 0x04003331 RID: 13105
	private Transform _currentPointInRail;

	// Token: 0x04003332 RID: 13106
	private Transform _nextPointInRail;

	// Token: 0x04003333 RID: 13107
	private Vector3 _dummyEndPosition = Vector3.zero;

	// Token: 0x04003334 RID: 13108
	private Quaternion _dummyEndRotation = Quaternion.identity;

	// Token: 0x04003335 RID: 13109
	private bool _isInDeadMode;

	// Token: 0x04003336 RID: 13110
	private bool _configurationReady;

	// Token: 0x04003337 RID: 13111
	private bool _leftDead = true;

	// Token: 0x04003338 RID: 13112
	private bool _rightDead;

	// Token: 0x04003339 RID: 13113
	private bool _upDead;

	// Token: 0x0400333A RID: 13114
	private bool _downDead;

	// Token: 0x0400333B RID: 13115
	private Vector3 _endPoint = Vector3.zero;

	// Token: 0x0400333C RID: 13116
	private Vector3 _startPositionCamera = Vector3.zero;

	// Token: 0x0400333D RID: 13117
	private Quaternion _startRotationCamera = Quaternion.identity;

	// Token: 0x0400333E RID: 13118
	private float _elasticityCamera = 0.01f;

	// Token: 0x0400333F RID: 13119
	private bool _kinematicActive;

	// Token: 0x04003340 RID: 13120
	private float _distanceForward;

	// Token: 0x04003341 RID: 13121
	private Vector3 _positionCamera = Vector3.zero;

	// Token: 0x04003342 RID: 13122
	private int _index = 1;

	// Token: 0x04003343 RID: 13123
	private float _deltaTime;

	// Token: 0x04003344 RID: 13124
	private float _maxTime;

	// Token: 0x04003345 RID: 13125
	private float _velocity;

	// Token: 0x04003346 RID: 13126
	private bool _takesDamage;

	// Token: 0x04003347 RID: 13127
	private bool _canFreezeFinalCoin;

	// Token: 0x04003348 RID: 13128
	private float _maxTimeBetweenPoints;

	// Token: 0x04003349 RID: 13129
	private float _deltaTimeBetweenPoints;

	// Token: 0x0400334A RID: 13130
	private Vector3 _localPositionByCamera = Vector3.one;

	// Token: 0x0400334B RID: 13131
	private Vector3 _forwardDirection = Vector3.zero;

	// Token: 0x0400334C RID: 13132
	private bool _stopCamera;
}
