using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A21 RID: 2593
public class BossPresentationDialogEffect : MonoBehaviour
{
	// Token: 0x06004CDC RID: 19676 RVA: 0x001592B0 File Offset: 0x001574B0
	private void Start()
	{
		this.Boss._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this.Boss._behaviorController.BlockAllStates = true;
	}

	// Token: 0x06004CDD RID: 19677 RVA: 0x001592E0 File Offset: 0x001574E0
	private void Update()
	{
		if (this.Boss == null)
		{
			this.StartGateEffect();
		}
		if (this._cinematicActive && !this._dcc.DragonInputsController.IgnoreInput)
		{
			this._dcc.DragonInputsController.IgnoreInput = true;
		}
	}

	// Token: 0x06004CDE RID: 19678 RVA: 0x00159338 File Offset: 0x00157538
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._dcc = other.GetComponent<DragonCharacterController>();
			if (this._dcc.PowerUpDragonController.IsInvincible)
			{
				this._dcc.PowerUpDragonController.DisablePassivePowerUp(true);
			}
			this.StartPresentationEffect();
		}
	}

	// Token: 0x06004CDF RID: 19679 RVA: 0x00159394 File Offset: 0x00157594
	public void SetCallbackEndCinatic(Action callback)
	{
		this._endCinematicCallback = callback;
	}

	// Token: 0x06004CE0 RID: 19680 RVA: 0x001593A0 File Offset: 0x001575A0
	private void SendFunnelStartCinematic()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossCinematic);
	}

	// Token: 0x06004CE1 RID: 19681 RVA: 0x001593B4 File Offset: 0x001575B4
	private void SendFunnelDoorOpened()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossDefeat);
	}

	// Token: 0x06004CE2 RID: 19682 RVA: 0x001593C8 File Offset: 0x001575C8
	private IEnumerator OnShowDialog()
	{
		UIController.Instance.ShowTopBlockScreen();
		yield return new WaitForSeconds(0.1f);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().ChangeAnimationGrounded(true);
		yield return new WaitForSeconds(0.5f);
		UIController.Instance.HideTopBlockScreen();
		GameController.instance.ShowGUIDialogBoss();
		DialogBossController dbC = base.gameObject.AddComponent<DialogBossController>();
		dbC.ScaleBoss = this.Boss.transform.localScale;
		dbC.EndDialogCallback = delegate()
		{
			SharedDataDragon.Instance.CanOpenPopUpPause = true;
			GameController.instance.GuiMain.DisableKinematic(true);
			GameController.instance.HideGUIDialogBoss();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			this.Boss._behaviorController.BlockAllStates = false;
			bool flag = this.Boss._behaviorController.ActiveBehavior != null || this.Boss._behaviorController.PassiveBehavior != null;
			if (flag && this.Boss._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active)
			{
				this.Boss.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			}
			StartFSMBoss component = base.GetComponent<StartFSMBoss>();
			if (component)
			{
				component.InitFSMBoss();
			}
			this.CameraTrigger.gameObject.SetActive(true);
			if (CameraController.Instance)
			{
				CameraController.Instance.EnabledCamera();
			}
			if (this.CameraTrigger.GetComponent<BoxCollider>())
			{
				this.CameraTrigger.GetComponent<BoxCollider>().enabled = true;
			}
			this._cinematicActive = false;
			EventDelegate.Execute(this.OnEndCinematic);
			if (this._endCinematicCallback != null)
			{
				this._endCinematicCallback();
			}
		};
		yield break;
	}

	// Token: 0x06004CE3 RID: 19683 RVA: 0x001593E4 File Offset: 0x001575E4
	private void StartPresentationEffect()
	{
		if (!this._presentationEffectDone)
		{
			SharedDataDragon.Instance.CanOpenPopUpPause = false;
			this.CameraTrigger.gameObject.SetActive(false);
			if (CameraController.Instance)
			{
				CameraController.Instance.DisableCamera();
			}
			this._presentationEffectDone = true;
			MasterAudio.PlaySoundAndForget("EFBossAppear", 1f, null, 0f, null);
			GameController.instance.GuiMain.EnableKinematic(true);
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && PrototypeHelper.CanSendFunnelBossLevel())
			{
				this.SendFunnelStartCinematic();
			}
			base.StartCoroutine(this.OnShowDialog());
			MasterAudio.StopAllPlaylists();
		}
	}

	// Token: 0x06004CE4 RID: 19684 RVA: 0x00159498 File Offset: 0x00157698
	private void StartGateEffect()
	{
		if (!this._gateEffectDone)
		{
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && PrototypeHelper.CanSendFunnelBossLevel())
			{
				this.SendFunnelDoorOpened();
			}
			this._gateEffectDone = true;
			if (this.CameraDoorPivot != null)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				GameController.instance.GuiMain.EnableKinematic(false);
				CameraTravelSpawner cameraTravelSpawner = Camera.main.gameObject.AddComponent<CameraTravelSpawner>();
				cameraTravelSpawner.EndPoint = this.CameraDoorPivot.transform.position;
				cameraTravelSpawner.EndRotation = this.CameraDoorPivot.transform.rotation;
				cameraTravelSpawner.TimeWaiting = 2.5f;
				cameraTravelSpawner.CanApplyShake = false;
				this._cinematicActive = true;
				cameraTravelSpawner.OnEndCallback = delegate()
				{
					GameController.instance.GuiMain.DisableKinematic(false);
					IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
					this._cinematicActive = false;
					GUIMain.Instance.ContainerCoins.gameObject.SetActive(true);
				};
			}
			base.StartCoroutine(this.StopMusic());
		}
	}

	// Token: 0x06004CE5 RID: 19685 RVA: 0x00159588 File Offset: 0x00157788
	private IEnumerator StopMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		yield break;
	}

	// Token: 0x04003C33 RID: 15411
	public IEnemy Boss;

	// Token: 0x04003C34 RID: 15412
	public GameObject Gate;

	// Token: 0x04003C35 RID: 15413
	public GameObject CameraDoorPivot;

	// Token: 0x04003C36 RID: 15414
	public GameObject CameraTrigger;

	// Token: 0x04003C37 RID: 15415
	public List<EventDelegate> OnBossFocus;

	// Token: 0x04003C38 RID: 15416
	public List<EventDelegate> OnEndCinematic;

	// Token: 0x04003C39 RID: 15417
	public GameObject RespawnPlayer;

	// Token: 0x04003C3A RID: 15418
	private Action _endCinematicCallback;

	// Token: 0x04003C3B RID: 15419
	private bool _presentationEffectDone;

	// Token: 0x04003C3C RID: 15420
	private bool _gateEffectDone;

	// Token: 0x04003C3D RID: 15421
	private DragonCharacterController _dcc;

	// Token: 0x04003C3E RID: 15422
	private bool _cinematicActive;
}
