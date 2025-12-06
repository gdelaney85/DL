using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020008B8 RID: 2232
public class CinematicEventController : MonoBehaviour
{
	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x06003F46 RID: 16198 RVA: 0x0010ECEC File Offset: 0x0010CEEC
	private bool NeedSetPosition
	{
		get
		{
			return this._cinematicCurrentEvent != null && (this._cinematicCurrentEvent.TypeMovement == CinematicEventController.TYPE_MOVEMENT.POSITION || this._cinematicCurrentEvent.TypeMovement == CinematicEventController.TYPE_MOVEMENT.POSITION_AND_ROTATION);
		}
	}

	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x06003F47 RID: 16199 RVA: 0x0010ED2C File Offset: 0x0010CF2C
	private bool NeedSetRotation
	{
		get
		{
			return this._cinematicCurrentEvent != null && (this._cinematicCurrentEvent.TypeMovement == CinematicEventController.TYPE_MOVEMENT.ROTATION || this._cinematicCurrentEvent.TypeMovement == CinematicEventController.TYPE_MOVEMENT.POSITION_AND_ROTATION);
		}
	}

	// Token: 0x06003F48 RID: 16200 RVA: 0x0010ED6C File Offset: 0x0010CF6C
	private void Start()
	{
		this.SortListEvents();
		this.CheckInitConditions();
	}

	// Token: 0x06003F49 RID: 16201 RVA: 0x0010ED7C File Offset: 0x0010CF7C
	public void SortListEvents()
	{
		this.CinematicEvents.Sort((CinematicEvent x, CinematicEvent y) => x.ExecutionOrder.CompareTo(y.ExecutionOrder));
	}

	// Token: 0x06003F4A RID: 16202 RVA: 0x0010EDB4 File Offset: 0x0010CFB4
	public void SetEndCallback(Action callback)
	{
		this._endCallback = callback;
	}

	// Token: 0x06003F4B RID: 16203 RVA: 0x0010EDC0 File Offset: 0x0010CFC0
	private void CheckInitConditions()
	{
		CinematicEventController.TRIGGER trigger = this.Trigger;
		if (trigger != CinematicEventController.TRIGGER.ACTIVATION)
		{
			if (trigger == CinematicEventController.TRIGGER.DESTRUCTION)
			{
				this._state = CinematicEventController.STATE.CHECKING_CONDITIONS;
			}
		}
		else
		{
			this._state = CinematicEventController.STATE.NONE;
		}
	}

	// Token: 0x06003F4C RID: 16204 RVA: 0x0010EE00 File Offset: 0x0010D000
	private void Update()
	{
		if (this._finish)
		{
			return;
		}
		this.UpdateStates();
	}

	// Token: 0x06003F4D RID: 16205 RVA: 0x0010EE14 File Offset: 0x0010D014
	public void ForceStartAnimation()
	{
		this.StartCinematic();
	}

	// Token: 0x06003F4E RID: 16206 RVA: 0x0010EE1C File Offset: 0x0010D01C
	private void OnTriggerEnter(Collider other)
	{
		if (this.Trigger == CinematicEventController.TRIGGER.ACTIVATION && !this._finish && !this._enter)
		{
			bool flag = other.CompareTag("Player") && (this.TypeActivation == CinematicEventController.TYPE_ACTIVATION.BOTH || this.TypeActivation == CinematicEventController.TYPE_ACTIVATION.PLAYER);
			bool flag2 = other.CompareTag("Enemy") && (this.TypeActivation == CinematicEventController.TYPE_ACTIVATION.BOTH || this.TypeActivation == CinematicEventController.TYPE_ACTIVATION.ENEMY);
			if (flag || flag2)
			{
				this.StartCinematic();
			}
		}
	}

	// Token: 0x06003F4F RID: 16207 RVA: 0x0010EEB4 File Offset: 0x0010D0B4
	private void CheckConditionDestroyElement()
	{
		if (this.parent == null || this.parent.childCount == 0)
		{
			this.StartCinematic();
		}
	}

	// Token: 0x06003F50 RID: 16208 RVA: 0x0010EEE0 File Offset: 0x0010D0E0
	private void UpdateStates()
	{
		switch (this._state)
		{
		case CinematicEventController.STATE.CHECKING_CONDITIONS:
			this.CheckConditionDestroyElement();
			break;
		case CinematicEventController.STATE.NEXT_EVENT:
			this.NextEvent();
			break;
		case CinematicEventController.STATE.DELAY:
			this.WaitTime();
			break;
		case CinematicEventController.STATE.START_ACTION:
			this.ActivateAction();
			break;
		case CinematicEventController.STATE.IN_ACTION:
			this.UpdateAction();
			break;
		case CinematicEventController.STATE.END_ACTION:
			this.FinishAction();
			break;
		}
	}

	// Token: 0x06003F51 RID: 16209 RVA: 0x0010EF5C File Offset: 0x0010D15C
	private void NextEvent()
	{
		if (this._eventId == this.CinematicEvents.Count)
		{
			this.Finish();
			return;
		}
		this._cinematicCurrentEvent = this.CinematicEvents[this._eventId];
		this._delay = (this._deltaTime = 0f);
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
		}
		else if (this._cinematicCurrentEvent.DelayInit > 0f)
		{
			this._state = CinematicEventController.STATE.DELAY;
		}
		else
		{
			this._state = CinematicEventController.STATE.START_ACTION;
		}
	}

	// Token: 0x06003F52 RID: 16210 RVA: 0x0010EFF0 File Offset: 0x0010D1F0
	private void EndAction()
	{
		this._state = CinematicEventController.STATE.END_ACTION;
	}

	// Token: 0x06003F53 RID: 16211 RVA: 0x0010EFFC File Offset: 0x0010D1FC
	private void ActivateAction()
	{
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
			return;
		}
		switch (this._cinematicCurrentEvent.TypeEvent)
		{
		case CinematicEventController.TYPE_EVENT.MOVEMENT:
			this.PrepareMovement();
			break;
		case CinematicEventController.TYPE_EVENT.ANIMATION:
			this.UpdateAnimation();
			break;
		case CinematicEventController.TYPE_EVENT.SHAKE_CAMERA:
			this.ShakeCamera();
			break;
		case CinematicEventController.TYPE_EVENT.INSTANTIATE_OBJECT:
			this.InstantiateObject();
			break;
		case CinematicEventController.TYPE_EVENT.ENABLE_OBJECT:
			this.EnableObject();
			break;
		case CinematicEventController.TYPE_EVENT.DISABLE_OBJECT:
			this.DisableObject();
			break;
		case CinematicEventController.TYPE_EVENT.DESTROY_OBJECT:
			this.DestroyObject();
			break;
		case CinematicEventController.TYPE_EVENT.FLASH_UI:
			this.DoFlash();
			break;
		case CinematicEventController.TYPE_EVENT.DISABLE_SCRIPT:
			this.CheckAllScripts(false);
			break;
		case CinematicEventController.TYPE_EVENT.ENABLE_SCRIPT:
			this.CheckAllScripts(true);
			break;
		case CinematicEventController.TYPE_EVENT.SAVE_POINT:
			this.SavePoint();
			break;
		case CinematicEventController.TYPE_EVENT.RESTORE_POINT:
			this.RestorePoint();
			break;
		case CinematicEventController.TYPE_EVENT.RESTORE_POINT_MOVEMENT:
			this.RestorePointMovement();
			break;
		case CinematicEventController.TYPE_EVENT.SOUND:
			this.TriggerSound();
			break;
		case CinematicEventController.TYPE_EVENT.WAIT:
			this.Wait();
			break;
		case CinematicEventController.TYPE_EVENT.SEND_FUNNEL:
			this.SendFunnel();
			break;
		case CinematicEventController.TYPE_EVENT.MESH_TEXTURE_OFFSET:
			this.MeshTextureOffset();
			break;
		}
	}

	// Token: 0x06003F54 RID: 16212 RVA: 0x0010F134 File Offset: 0x0010D334
	private void MeshTextureOffset()
	{
		if (this._cinematicCurrentEvent == null || this._cinematicCurrentEvent.Mesh == null || this._cinematicCurrentEvent.Mesh.material == null)
		{
			this.EndAction();
			return;
		}
		this._cinematicCurrentEvent.Mesh.material.mainTextureOffset = this._cinematicCurrentEvent.OffsetTile;
		this.EndAction();
	}

	// Token: 0x06003F55 RID: 16213 RVA: 0x0010F1AC File Offset: 0x0010D3AC
	private void SendFunnel()
	{
		if (this._cinematicCurrentEvent == null || string.IsNullOrEmpty(this._cinematicCurrentEvent.NamePrefabToInstantiate))
		{
			this.EndAction();
			return;
		}
		EventTrackerHelper.Funnel("GameEvent", this._cinematicCurrentEvent.NamePrefabToInstantiate);
		this.EndAction();
	}

	// Token: 0x06003F56 RID: 16214 RVA: 0x0010F1FC File Offset: 0x0010D3FC
	private void Wait()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._cinematicCurrentEvent.TimeAction)
		{
			this._deltaTime = 0f;
			this.EndAction();
		}
	}

	// Token: 0x06003F57 RID: 16215 RVA: 0x0010F238 File Offset: 0x0010D438
	private void TriggerSound()
	{
		if (this._cinematicCurrentEvent == null || string.IsNullOrEmpty(this._cinematicCurrentEvent.NamePrefabToInstantiate))
		{
			this.EndAction();
			return;
		}
		MasterAudio.PlaySoundAndForget(this._cinematicCurrentEvent.NamePrefabToInstantiate, 1f, null, 0f, null);
		this.EndAction();
	}

	// Token: 0x06003F58 RID: 16216 RVA: 0x0010F298 File Offset: 0x0010D498
	private void SavePoint()
	{
		if (this._cinematicCurrentEvent == null || this._cinematicCurrentEvent.Target == null)
		{
			this.EndAction();
			return;
		}
		this._saveStates[this._cinematicCurrentEvent.Target] = new CinematicEventController.PositionAndRotation(this._cinematicCurrentEvent.Target.transform.position, this._cinematicCurrentEvent.Target.transform.rotation);
		this.EndAction();
	}

	// Token: 0x06003F59 RID: 16217 RVA: 0x0010F318 File Offset: 0x0010D518
	private void SetPositionAndRotation(Vector3 position, Quaternion rotation)
	{
		if (this._rigidBodyObjectToMove)
		{
			if (this.NeedSetPosition)
			{
				this._rigidBodyObjectToMove.MovePosition(position);
			}
			if (this.NeedSetRotation)
			{
				this._rigidBodyObjectToMove.MoveRotation(rotation);
			}
		}
		else
		{
			if (this.NeedSetPosition)
			{
				this._cinematicCurrentEvent.Target.transform.position = position;
			}
			if (this.NeedSetRotation)
			{
				this._cinematicCurrentEvent.Target.transform.rotation = rotation;
			}
		}
	}

	// Token: 0x06003F5A RID: 16218 RVA: 0x0010F3AC File Offset: 0x0010D5AC
	private void EndRestoreMovement()
	{
		if (this._cinematicCurrentEvent.Target != null)
		{
			this.EndMovement(this._saveStates[this._cinematicCurrentEvent.Target].Position, this._saveStates[this._cinematicCurrentEvent.Target].Rotation);
			this._saveStates.Remove(this._cinematicCurrentEvent.Target);
		}
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x0010F424 File Offset: 0x0010D624
	private void RestorePointMovement()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._cinematicCurrentEvent.TimeAction || this._cinematicCurrentEvent.Target == null || !this._saveStates.ContainsKey(this._cinematicCurrentEvent.Target))
		{
			this.EndRestoreMovement();
		}
		else
		{
			float lerp = this.GetLerp(this._cinematicCurrentEvent.EaseType, this._deltaTime, this._cinematicCurrentEvent.TimeAction);
			Vector3 position = (!this.NeedSetPosition) ? Vector3.zero : Vector3.Lerp(this._startPosition, this._saveStates[this._cinematicCurrentEvent.Target].Position, lerp);
			Quaternion rotation = (!this.NeedSetRotation) ? Quaternion.identity : Quaternion.Slerp(this._startRotation, this._saveStates[this._cinematicCurrentEvent.Target].Rotation, lerp);
			this.SetPositionAndRotation(position, rotation);
		}
	}

	// Token: 0x06003F5C RID: 16220 RVA: 0x0010F53C File Offset: 0x0010D73C
	private void RestorePoint()
	{
		if (this._cinematicCurrentEvent == null || this._cinematicCurrentEvent.Target == null || !this._saveStates.ContainsKey(this._cinematicCurrentEvent.Target))
		{
			this.EndAction();
			return;
		}
		this._startPosition = this._cinematicCurrentEvent.Target.transform.position;
		this._startRotation = this._cinematicCurrentEvent.Target.transform.rotation;
		this._rigidBodyObjectToMove = this._cinematicCurrentEvent.Target.GetComponent<Rigidbody>();
		this._cinematicCurrentEvent.TypeEvent = CinematicEventController.TYPE_EVENT.RESTORE_POINT_MOVEMENT;
	}

	// Token: 0x06003F5D RID: 16221 RVA: 0x0010F5E8 File Offset: 0x0010D7E8
	private void CheckAllScripts(bool enable)
	{
		if (this._cinematicCurrentEvent == null || this._cinematicCurrentEvent.Target == null)
		{
			this.EndAction();
			return;
		}
		MonoBehaviour[] components = this._cinematicCurrentEvent.Target.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].enabled = enable;
		}
		this.EndAction();
	}

	// Token: 0x06003F5E RID: 16222 RVA: 0x0010F654 File Offset: 0x0010D854
	private void PrepareMovement()
	{
		if (this._cinematicCurrentEvent == null || this._cinematicCurrentEvent.Target == null || this._cinematicCurrentEvent.EndPoint == null || (this._cinematicCurrentEvent.TypeInitMovement == CinematicEventController.TYPE_INIT_MOVEMENT.START_AND_END && this._cinematicCurrentEvent.StartPoint == null))
		{
			this.EndAction();
			return;
		}
		this._rigidBodyObjectToMove = this._cinematicCurrentEvent.Target.GetComponent<Rigidbody>();
		if (this._cinematicCurrentEvent.TypeInitMovement == CinematicEventController.TYPE_INIT_MOVEMENT.START_AND_END)
		{
			this._startPosition = this._cinematicCurrentEvent.StartPoint.transform.position;
			this._startRotation = this._cinematicCurrentEvent.StartPoint.transform.rotation;
		}
		else
		{
			this._startPosition = this._cinematicCurrentEvent.Target.transform.position;
			this._startRotation = this._cinematicCurrentEvent.Target.transform.rotation;
		}
		this.SetPositionAndRotation(this._startPosition, this._startRotation);
		this._state = CinematicEventController.STATE.IN_ACTION;
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x0010F778 File Offset: 0x0010D978
	private void EndMovement(Vector3 position, Quaternion rotation)
	{
		this._deltaTime = 0f;
		this.SetPositionAndRotation(position, rotation);
		this._rigidBodyObjectToMove = null;
		this.EndAction();
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x0010F7A8 File Offset: 0x0010D9A8
	private void UpdateMovement()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._cinematicCurrentEvent.TimeAction)
		{
			this.EndMovement(this._cinematicCurrentEvent.EndPoint.transform.position, this._cinematicCurrentEvent.EndPoint.transform.rotation);
		}
		else
		{
			float lerp = this.GetLerp(this._cinematicCurrentEvent.EaseType, this._deltaTime, this._cinematicCurrentEvent.TimeAction);
			Vector3 position = (!this.NeedSetPosition) ? Vector3.zero : Vector3.Lerp(this._startPosition, this._cinematicCurrentEvent.EndPoint.transform.position, lerp);
			Quaternion rotation = (!this.NeedSetRotation) ? Quaternion.identity : Quaternion.Slerp(this._startRotation, this._cinematicCurrentEvent.EndPoint.transform.rotation, lerp);
			this.SetPositionAndRotation(position, rotation);
		}
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x0010F8AC File Offset: 0x0010DAAC
	private float GetLerp(CinematicEventController.EASE ease, float delta, float max)
	{
		float result = 0f;
		switch (ease)
		{
		case CinematicEventController.EASE.LINEAL:
			result = HelperEaseCurves.GetLerpLinear(delta, max);
			break;
		case CinematicEventController.EASE.EASE_OUT:
			result = HelperEaseCurves.GetLerpEaseOut(delta, max);
			break;
		case CinematicEventController.EASE.EASE_IN:
			result = HelperEaseCurves.GetLerpEaseIn(delta, max);
			break;
		case CinematicEventController.EASE.EASE_IN_OUT:
			result = HelperEaseCurves.GetLerpEaseInOut(delta, max);
			break;
		case CinematicEventController.EASE.EASE_IN_OUT_SMOOTH:
			result = HelperEaseCurves.GetLerpSmootherInOut(delta, max);
			break;
		case CinematicEventController.EASE.EASE_EXPONENTIAL:
			result = HelperEaseCurves.GetLerpExponential(delta, max);
			break;
		}
		return result;
	}

	// Token: 0x06003F62 RID: 16226 RVA: 0x0010F938 File Offset: 0x0010DB38
	private void UpdateAnimation()
	{
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
			return;
		}
		if (this._cinematicCurrentEvent.TargetAnimator)
		{
			switch (this._cinematicCurrentEvent.TypeAnimation)
			{
			case CinematicEventController.TYPE_ANIMATION.BOOL:
				this._cinematicCurrentEvent.TargetAnimator.SetBool(this._cinematicCurrentEvent.AnimationToTrigger, this._cinematicCurrentEvent.BoolValueAnimator);
				break;
			case CinematicEventController.TYPE_ANIMATION.INT:
				this._cinematicCurrentEvent.TargetAnimator.SetInteger(this._cinematicCurrentEvent.AnimationToTrigger, this._cinematicCurrentEvent.IntValueAnimator);
				break;
			case CinematicEventController.TYPE_ANIMATION.FLOAT:
				this._cinematicCurrentEvent.TargetAnimator.SetFloat(this._cinematicCurrentEvent.AnimationToTrigger, this._cinematicCurrentEvent.FloatValueAnimator);
				break;
			case CinematicEventController.TYPE_ANIMATION.TRIGGER:
				this._cinematicCurrentEvent.TargetAnimator.SetTrigger(this._cinematicCurrentEvent.AnimationToTrigger);
				break;
			}
		}
		this.EndAction();
	}

	// Token: 0x06003F63 RID: 16227 RVA: 0x0010FA3C File Offset: 0x0010DC3C
	private void DoFlash()
	{
		if (this._cinematicCurrentEvent == null || GUIMain.Instance == null)
		{
			this.EndAction();
			return;
		}
		GUIMain.Instance.DoFlash();
		this.EndAction();
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x0010FA7C File Offset: 0x0010DC7C
	private void ShakeCamera()
	{
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
			return;
		}
		CameraController.Instance.Shake(this._cinematicCurrentEvent.TimeAction, CinematicEventController.kOffsetShake, false);
		this.EndAction();
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x0010FAB4 File Offset: 0x0010DCB4
	private void EnableObject()
	{
		if (this._cinematicCurrentEvent == null || !this._cinematicCurrentEvent.Target)
		{
			this.EndAction();
			return;
		}
		this._cinematicCurrentEvent.Target.SetActive(true);
		this.EndAction();
	}

	// Token: 0x06003F66 RID: 16230 RVA: 0x0010FB00 File Offset: 0x0010DD00
	private void DisableObject()
	{
		if (this._cinematicCurrentEvent == null || !this._cinematicCurrentEvent.Target)
		{
			this.EndAction();
			return;
		}
		this._cinematicCurrentEvent.Target.SetActive(false);
		this.EndAction();
	}

	// Token: 0x06003F67 RID: 16231 RVA: 0x0010FB4C File Offset: 0x0010DD4C
	private void DestroyObject()
	{
		if (this._cinematicCurrentEvent == null || !this._cinematicCurrentEvent.Target)
		{
			this.EndAction();
			return;
		}
		UnityEngine.Object.Destroy(this._cinematicCurrentEvent.Target);
		this.EndAction();
	}

	// Token: 0x06003F68 RID: 16232 RVA: 0x0010FB8C File Offset: 0x0010DD8C
	private void InstantiateObject()
	{
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
			return;
		}
		bool flag = this._cinematicCurrentEvent.TypeSpawn == CinematicEventController.TYPE_SPAWN.INSTANTIATE && string.IsNullOrEmpty(this._cinematicCurrentEvent.NamePrefabToInstantiate);
		if ((this._cinematicCurrentEvent.TypeSpawn == CinematicEventController.TYPE_SPAWN.CLONE && this._cinematicCurrentEvent.Target == null) || flag)
		{
			this.EndAction();
			return;
		}
		if (this._cinematicCurrentEvent.TypeSpawn == CinematicEventController.TYPE_SPAWN.INSTANTIATE)
		{
			UnityEngine.Object.Instantiate(Resources.Load(this._cinematicCurrentEvent.NamePrefabToInstantiate), this._cinematicCurrentEvent.StartPoint.transform.position, this._cinematicCurrentEvent.StartPoint.transform.rotation);
		}
		else
		{
			UnityEngine.Object.Instantiate(this._cinematicCurrentEvent.Target, this._cinematicCurrentEvent.StartPoint.transform.position, this._cinematicCurrentEvent.StartPoint.transform.rotation);
		}
		this.EndAction();
	}

	// Token: 0x06003F69 RID: 16233 RVA: 0x0010FCA0 File Offset: 0x0010DEA0
	private void WaitTime()
	{
		this._delay += Time.deltaTime;
		if (this._cinematicCurrentEvent == null || this._delay >= this._cinematicCurrentEvent.DelayInit)
		{
			this._state = CinematicEventController.STATE.START_ACTION;
		}
	}

	// Token: 0x06003F6A RID: 16234 RVA: 0x0010FCE8 File Offset: 0x0010DEE8
	private void FinishAction()
	{
		this._eventId++;
		this._state = CinematicEventController.STATE.NEXT_EVENT;
	}

	// Token: 0x06003F6B RID: 16235 RVA: 0x0010FD00 File Offset: 0x0010DF00
	private void UpdateAction()
	{
		if (this._cinematicCurrentEvent == null)
		{
			this.EndAction();
			return;
		}
		CinematicEventController.TYPE_EVENT typeEvent = this._cinematicCurrentEvent.TypeEvent;
		if (typeEvent == CinematicEventController.TYPE_EVENT.MOVEMENT)
		{
			this.UpdateMovement();
		}
	}

	// Token: 0x06003F6C RID: 16236 RVA: 0x0010FD44 File Offset: 0x0010DF44
	private void Finish()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		this._finish = true;
		if (this._endCallback != null)
		{
			this._endCallback();
		}
		this.DisableCinematic();
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x06003F6D RID: 16237 RVA: 0x0010FD88 File Offset: 0x0010DF88
	private void OnDestroy()
	{
		this._saveStates.Clear();
	}

	// Token: 0x06003F6E RID: 16238 RVA: 0x0010FD98 File Offset: 0x0010DF98
	private void StartCinematic()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		this._state = CinematicEventController.STATE.NEXT_EVENT;
		this._enter = true;
		this.EnableCinematic();
	}

	// Token: 0x06003F6F RID: 16239 RVA: 0x0010FDBC File Offset: 0x0010DFBC
	private void EnableCinematic()
	{
		if (!this.IsMainCinematic)
		{
			return;
		}
		if (this.CinematicMode)
		{
			GameController.instance.GuiMain.EnableKinematic(false);
		}
		if (this.DisableInputs)
		{
			GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		}
		UIController.Instance.ShowTopBlockScreen();
	}

	// Token: 0x06003F70 RID: 16240 RVA: 0x0010FE30 File Offset: 0x0010E030
	private void DisableCinematic()
	{
		if (!this.IsMainCinematic)
		{
			return;
		}
		if (this.CinematicMode)
		{
			SharedDataDragon.Instance.CanOpenPopUpPause = true;
			GameController.instance.GuiMain.DisableKinematic(false);
		}
		if (this.DisableInputs)
		{
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x04003191 RID: 12689
	private static readonly Vector3 kOffsetShake = Vector3.one * 0.1f;

	// Token: 0x04003192 RID: 12690
	public List<CinematicEvent> CinematicEvents = new List<CinematicEvent>();

	// Token: 0x04003193 RID: 12691
	private CinematicEvent _cinematicCurrentEvent;

	// Token: 0x04003194 RID: 12692
	public CinematicEventController.TYPE_ACTIVATION TypeActivation;

	// Token: 0x04003195 RID: 12693
	public bool CinematicMode;

	// Token: 0x04003196 RID: 12694
	public bool DisableInputs;

	// Token: 0x04003197 RID: 12695
	public bool IsMainCinematic = true;

	// Token: 0x04003198 RID: 12696
	public CinematicEventController.TRIGGER Trigger;

	// Token: 0x04003199 RID: 12697
	public Transform parent;

	// Token: 0x0400319A RID: 12698
	private CinematicEventController.STATE _state;

	// Token: 0x0400319B RID: 12699
	private Dictionary<GameObject, CinematicEventController.PositionAndRotation> _saveStates = new Dictionary<GameObject, CinematicEventController.PositionAndRotation>();

	// Token: 0x0400319C RID: 12700
	private Rigidbody _rigidBodyObjectToMove;

	// Token: 0x0400319D RID: 12701
	private int _eventId;

	// Token: 0x0400319E RID: 12702
	private bool _finish;

	// Token: 0x0400319F RID: 12703
	private bool _enter;

	// Token: 0x040031A0 RID: 12704
	private float _delay;

	// Token: 0x040031A1 RID: 12705
	private float _deltaTime;

	// Token: 0x040031A2 RID: 12706
	private Action _endCallback;

	// Token: 0x040031A3 RID: 12707
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x040031A4 RID: 12708
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x020008B9 RID: 2233
	public enum EASE
	{
		// Token: 0x040031A7 RID: 12711
		LINEAL,
		// Token: 0x040031A8 RID: 12712
		EASE_OUT,
		// Token: 0x040031A9 RID: 12713
		EASE_IN,
		// Token: 0x040031AA RID: 12714
		EASE_IN_OUT,
		// Token: 0x040031AB RID: 12715
		EASE_IN_OUT_ELASTIC,
		// Token: 0x040031AC RID: 12716
		EASE_IN_OUT_SMOOTH,
		// Token: 0x040031AD RID: 12717
		EASE_EXPONENTIAL
	}

	// Token: 0x020008BA RID: 2234
	public enum TYPE_INIT_MOVEMENT
	{
		// Token: 0x040031AF RID: 12719
		START_AND_END,
		// Token: 0x040031B0 RID: 12720
		ONLY_END
	}

	// Token: 0x020008BB RID: 2235
	public enum TRIGGER
	{
		// Token: 0x040031B2 RID: 12722
		ACTIVATION,
		// Token: 0x040031B3 RID: 12723
		DESTRUCTION
	}

	// Token: 0x020008BC RID: 2236
	private enum STATE
	{
		// Token: 0x040031B5 RID: 12725
		NONE,
		// Token: 0x040031B6 RID: 12726
		CHECKING_CONDITIONS,
		// Token: 0x040031B7 RID: 12727
		NEXT_EVENT,
		// Token: 0x040031B8 RID: 12728
		DELAY,
		// Token: 0x040031B9 RID: 12729
		START_ACTION,
		// Token: 0x040031BA RID: 12730
		IN_ACTION,
		// Token: 0x040031BB RID: 12731
		END_ACTION
	}

	// Token: 0x020008BD RID: 2237
	public enum TYPE_EVENT
	{
		// Token: 0x040031BD RID: 12733
		MOVEMENT,
		// Token: 0x040031BE RID: 12734
		ANIMATION,
		// Token: 0x040031BF RID: 12735
		SHAKE_CAMERA,
		// Token: 0x040031C0 RID: 12736
		INSTANTIATE_OBJECT,
		// Token: 0x040031C1 RID: 12737
		ENABLE_OBJECT,
		// Token: 0x040031C2 RID: 12738
		DISABLE_OBJECT,
		// Token: 0x040031C3 RID: 12739
		DESTROY_OBJECT,
		// Token: 0x040031C4 RID: 12740
		FLASH_UI,
		// Token: 0x040031C5 RID: 12741
		DISABLE_SCRIPT,
		// Token: 0x040031C6 RID: 12742
		ENABLE_SCRIPT,
		// Token: 0x040031C7 RID: 12743
		SAVE_POINT,
		// Token: 0x040031C8 RID: 12744
		RESTORE_POINT,
		// Token: 0x040031C9 RID: 12745
		RESTORE_POINT_MOVEMENT,
		// Token: 0x040031CA RID: 12746
		SOUND,
		// Token: 0x040031CB RID: 12747
		WAIT,
		// Token: 0x040031CC RID: 12748
		SEND_FUNNEL,
		// Token: 0x040031CD RID: 12749
		MESH_TEXTURE_OFFSET
	}

	// Token: 0x020008BE RID: 2238
	public enum TYPE_ANIMATION
	{
		// Token: 0x040031CF RID: 12751
		BOOL,
		// Token: 0x040031D0 RID: 12752
		INT,
		// Token: 0x040031D1 RID: 12753
		FLOAT,
		// Token: 0x040031D2 RID: 12754
		TRIGGER
	}

	// Token: 0x020008BF RID: 2239
	public enum TYPE_ACTIVATION
	{
		// Token: 0x040031D4 RID: 12756
		PLAYER,
		// Token: 0x040031D5 RID: 12757
		ENEMY,
		// Token: 0x040031D6 RID: 12758
		BOTH
	}

	// Token: 0x020008C0 RID: 2240
	public enum TYPE_SPAWN
	{
		// Token: 0x040031D8 RID: 12760
		INSTANTIATE,
		// Token: 0x040031D9 RID: 12761
		CLONE
	}

	// Token: 0x020008C1 RID: 2241
	public enum TYPE_MOVEMENT
	{
		// Token: 0x040031DB RID: 12763
		POSITION_AND_ROTATION,
		// Token: 0x040031DC RID: 12764
		POSITION,
		// Token: 0x040031DD RID: 12765
		ROTATION
	}

	// Token: 0x020008C2 RID: 2242
	public class PositionAndRotation
	{
		// Token: 0x06003F72 RID: 16242 RVA: 0x0010FEC4 File Offset: 0x0010E0C4
		public PositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this.Position = position;
			this.Rotation = rotation;
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x0010FEE8 File Offset: 0x0010E0E8
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x0010FEDC File Offset: 0x0010E0DC
		public Vector3 Position { get; private set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x0010FEFC File Offset: 0x0010E0FC
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x0010FEF0 File Offset: 0x0010E0F0
		public Quaternion Rotation { get; private set; }
	}
}
