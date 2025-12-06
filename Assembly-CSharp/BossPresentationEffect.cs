using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A22 RID: 2594
public class BossPresentationEffect : MonoBehaviour
{
	// Token: 0x06004CE8 RID: 19688 RVA: 0x001595F8 File Offset: 0x001577F8
	private void Start()
	{
		this.Boss._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this.Boss._behaviorController.BlockAllStates = true;
	}

	// Token: 0x06004CE9 RID: 19689 RVA: 0x00159628 File Offset: 0x00157828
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

	// Token: 0x06004CEA RID: 19690 RVA: 0x00159680 File Offset: 0x00157880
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

	// Token: 0x06004CEB RID: 19691 RVA: 0x001596DC File Offset: 0x001578DC
	private void SendFunnelStartCinematic()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossCinematic);
	}

	// Token: 0x06004CEC RID: 19692 RVA: 0x001596F0 File Offset: 0x001578F0
	private void SendFunnelDoorOpened()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossDefeat);
	}

	// Token: 0x06004CED RID: 19693 RVA: 0x00159704 File Offset: 0x00157904
	private void StartPresentationEffect()
	{
		if (!this._presentationEffectDone)
		{
			if (!CameraController.Instance)
			{
				this.CameraTrigger.gameObject.SetActive(false);
			}
			this._presentationEffectDone = true;
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			GameController.instance.GuiMain.EnableKinematic(false);
			CameraTravelSpawner cameraTravelSpawner = Camera.main.gameObject.AddComponent<CameraTravelSpawner>();
			if (PrototypeHelper.CanSendFunnelBossLevel())
			{
				this.SendFunnelStartCinematic();
			}
			cameraTravelSpawner.EndPoint = this.CameraBossPivot.transform.position;
			cameraTravelSpawner.EndRotation = this.CameraBossPivot.transform.rotation;
			cameraTravelSpawner.CanApplyShake = false;
			this._cinematicActive = true;
			MasterAudio.PlaySoundAndForget("EFBossAppear", 1f, null, 0f, null);
			cameraTravelSpawner.OnWaitCallback = delegate()
			{
				EventDelegate.Execute(this.OnBossFocus);
			};
			cameraTravelSpawner.OnEndCallback = delegate()
			{
				GameController.instance.GuiMain.DisableKinematic(false);
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
				this.Boss._behaviorController.BlockAllStates = false;
				if (this.Boss._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active)
				{
					this.Boss.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
				}
				if (!CameraController.Instance)
				{
					this.CameraTrigger.gameObject.SetActive(true);
				}
				if (this.CameraTrigger.GetComponent<BoxCollider>())
				{
					this.CameraTrigger.GetComponent<BoxCollider>().enabled = true;
				}
				this._cinematicActive = false;
				EventDelegate.Execute(this.OnEndCinematic);
			};
		}
	}

	// Token: 0x06004CEE RID: 19694 RVA: 0x0015980C File Offset: 0x00157A0C
	private void StartGateEffect()
	{
		if (!this._gateEffectDone)
		{
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && UserState.Instance.CurrentLevel == 10)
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
				};
			}
			base.StartCoroutine(this.StopMusic());
		}
	}

	// Token: 0x06004CEF RID: 19695 RVA: 0x00159904 File Offset: 0x00157B04
	private IEnumerator StopMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		yield break;
	}

	// Token: 0x04003C3F RID: 15423
	public IEnemy Boss;

	// Token: 0x04003C40 RID: 15424
	public GameObject Gate;

	// Token: 0x04003C41 RID: 15425
	public GameObject CameraBossPivot;

	// Token: 0x04003C42 RID: 15426
	public GameObject CameraDoorPivot;

	// Token: 0x04003C43 RID: 15427
	public GameObject CameraTrigger;

	// Token: 0x04003C44 RID: 15428
	public List<EventDelegate> OnBossFocus;

	// Token: 0x04003C45 RID: 15429
	public List<EventDelegate> OnEndCinematic;

	// Token: 0x04003C46 RID: 15430
	private bool _presentationEffectDone;

	// Token: 0x04003C47 RID: 15431
	private bool _gateEffectDone;

	// Token: 0x04003C48 RID: 15432
	private DragonCharacterController _dcc;

	// Token: 0x04003C49 RID: 15433
	private bool _cinematicActive;
}
