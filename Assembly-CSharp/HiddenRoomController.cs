using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BE7 RID: 3047
public class HiddenRoomController : RoomController
{
	// Token: 0x06005B78 RID: 23416 RVA: 0x0019FC24 File Offset: 0x0019DE24
	private void Start()
	{
		this._returnPoint = base.transform.FindChild("Exit Point").gameObject;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		this._haveAssignElementsToDestroy = (this.ElementsDestroy != null);
		if (this.RewardToExit && this._haveAssignElementsToDestroy)
		{
			this.RewardToExit.gameObject.SetActive(false);
		}
		this._existReward = (this.RewardToExit != null);
		if (this.ElementsDestroy != null)
		{
			base.TintElementsToDestroy();
		}
		base.gameObject.AddComponent<UnSafeZone>();
	}

	// Token: 0x06005B79 RID: 23417 RVA: 0x0019FCCC File Offset: 0x0019DECC
	private bool ExitReward()
	{
		return (this._endRoom || !this._haveAssignElementsToDestroy) && !this._existReward;
	}

	// Token: 0x06005B7A RID: 23418 RVA: 0x0019FCFC File Offset: 0x0019DEFC
	public override void ExitRoom()
	{
		if (this._srT && !this._timerStopped)
		{
			base.StopTimer();
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		this.Return();
		this._endRoom = true;
		this._existReward = false;
		this._finishRoom = true;
		IGameController.IGCInstance.RestartController.TeleportReturnRevive = null;
	}

	// Token: 0x06005B7B RID: 23419 RVA: 0x0019FD70 File Offset: 0x0019DF70
	public void Return()
	{
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
		CameraController.Instance.FadeOut(this.FadeOutTime, new EventDelegate.Callback(this.FadeActionAndOut));
	}

	// Token: 0x06005B7C RID: 23420 RVA: 0x0019FDAC File Offset: 0x0019DFAC
	private void FadeActionAndOut()
	{
		base.StartCoroutine(this.FadeAction());
	}

	// Token: 0x06005B7D RID: 23421 RVA: 0x0019FDBC File Offset: 0x0019DFBC
	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dcc.transform.position = this._returnPoint.transform.position + Vector3.up * 0.5f;
		dcc.transform.rotation = this._returnPoint.transform.rotation;
		yield return new WaitForSeconds(this.BlackTime);
		CameraController.Instance.FadeIn(this.FadeInTime, new EventDelegate.Callback(this.Finished));
		yield break;
	}

	// Token: 0x06005B7E RID: 23422 RVA: 0x0019FDD8 File Offset: 0x0019DFD8
	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation, -1);
		dragon.DragonInputsController.IgnoreInput = false;
		GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport", 1f, null, 0f, null);
	}

	// Token: 0x06005B7F RID: 23423 RVA: 0x0019FE54 File Offset: 0x0019E054
	private void ReloadChildren()
	{
		this._children = this.ElementsDestroy.childCount;
		if (this._children == 0)
		{
			this._endRoom = true;
			if (this.RewardToExit)
			{
				if (this._srT)
				{
					base.StopTimer();
				}
				this.RewardToExit.gameObject.SetActive(true);
				base.SpawnParticle(this.RewardToExit);
			}
			else
			{
				if (this._srT)
				{
					base.StopTimer();
				}
				this.ExitRoom();
			}
		}
	}

	// Token: 0x06005B80 RID: 23424 RVA: 0x0019FEE8 File Offset: 0x0019E0E8
	private void UpdateElementsToDestroy()
	{
		if (this._haveAssignElementsToDestroy && (this._children > this.ElementsDestroy.childCount || this.ElementsDestroy.childCount == 0))
		{
			this.ReloadChildren();
		}
	}

	// Token: 0x06005B81 RID: 23425 RVA: 0x0019FF24 File Offset: 0x0019E124
	private void Update()
	{
		if (this._finishRoom || !this._startRoom)
		{
			return;
		}
		if (this.RewardToExit == null)
		{
			this._existReward = false;
		}
		if (this.ExitReward())
		{
			this.ExitRoom();
		}
		if (this._endRoom)
		{
			return;
		}
		this.UpdateElementsToDestroy();
	}

	// Token: 0x06005B82 RID: 23426 RVA: 0x0019FF84 File Offset: 0x0019E184
	public override void ResetRoomByDead()
	{
		this.ExitRoom();
	}

	// Token: 0x06005B83 RID: 23427 RVA: 0x0019FF8C File Offset: 0x0019E18C
	protected void ActivateTimer()
	{
		if (this.TimeRoom > 0f)
		{
			this.ActivateTimerRoom();
		}
	}

	// Token: 0x06005B84 RID: 23428 RVA: 0x0019FFA4 File Offset: 0x0019E1A4
	protected override void ActivateTimerRoom()
	{
		this._srT = base.gameObject.AddComponent<SecretRoomTimer>();
		this._srT.hRC = this;
		this._srT.TimeRoom = this.TimeRoom;
	}

	// Token: 0x06005B85 RID: 23429 RVA: 0x0019FFE0 File Offset: 0x0019E1E0
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && this._isFirst)
		{
			this._isFirst = false;
			IRestartController restartController = IGameController.IGCInstance.RestartController;
			restartController.TeleportReturnRevive = this;
			CameraController.Instance.SaveState();
			restartController.ForceZoneUnsafeBySecretRoom = true;
			this._startRoom = true;
			this.ActivateTimer();
		}
	}

	// Token: 0x06005B86 RID: 23430 RVA: 0x001A0068 File Offset: 0x0019E268
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			CameraController.Instance.RestoreCamera();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
	}

	// Token: 0x04004C10 RID: 19472
	public float FadeOutTime = 0.2f;

	// Token: 0x04004C11 RID: 19473
	public float BlackTime = 0.5f;

	// Token: 0x04004C12 RID: 19474
	public float FadeInTime = 0.5f;

	// Token: 0x04004C13 RID: 19475
	private GameObject _returnPoint;

	// Token: 0x04004C14 RID: 19476
	private int _children;

	// Token: 0x04004C15 RID: 19477
	private bool _finishRoom;

	// Token: 0x04004C16 RID: 19478
	private bool _startRoom;
}
