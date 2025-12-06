using System;
using UnityEngine;

// Token: 0x02000ACB RID: 2763
public class ShowSettingsController : MonoBehaviour
{
	// Token: 0x060051A5 RID: 20901 RVA: 0x0017826C File Offset: 0x0017646C
	private void Start()
	{
		this.connectedToFacebook(HttpConnectionManager.Instance.FacebookIsConnected());
		this.checkFacebookConexion();
		base.InvokeRepeating("checkFacebookConexion", 1f, 1f);
		this.facebookButtonsContainer.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	// Token: 0x060051A6 RID: 20902 RVA: 0x001782C8 File Offset: 0x001764C8
	public void CheckIfToggle()
	{
		if (this.isActive)
		{
			UIController.Instance.LockCamera(false, false);
		}
	}

	// Token: 0x060051A7 RID: 20903 RVA: 0x001782E4 File Offset: 0x001764E4
	public void Toogle(bool forceDeactivate = false, Action callback = null)
	{
		UIController.Instance.LockBackButton();
		this.ToggleAction = callback;
		this.animationMoveNodeMap.SetOnFinished(new EventDelegate.Callback(this.AnimationDelegate));
		if (forceDeactivate)
		{
			if (!this.isActive)
			{
				UIController.Instance.UnLockBackButton();
				return;
			}
			this.isActive = false;
		}
		else
		{
			this.isActive = !this.isActive;
		}
		if (this.isActive)
		{
			UIController.Instance.LockCamera(false, false);
			NodemapScenesController.Instance.commonElementsObj.EnableDragonSettings();
		}
		else
		{
			UIController.Instance.UnlockCamera(false);
			this.ToggleAction = (Action)Delegate.Combine(this.ToggleAction, new Action(NodemapScenesController.Instance.commonElementsObj.DisableDragonSettings));
		}
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && this.isActive)
		{
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.1f;
			waitForSecondsUpdate.Callback = delegate()
			{
				this.background.SetActive(this.isActive);
				this.animationMoveUI.enabled = true;
				this.animationMoveUI.Play(this.isActive);
			};
		}
		else
		{
			this.background.SetActive(this.isActive);
			this.animationMoveUI.enabled = true;
			this.animationMoveUI.Play(this.isActive);
		}
		ProxyPadController.Instance.PadControlManager.UnlockPressed();
		if (this.isActive)
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		}
		float x = this.cameraToDisplace.orthographicSize * this.animationMoveUI.to.x;
		this.animationMoveNodeMap.enabled = true;
		this.animationMoveNodeMap.to.x = x;
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && this.isActive)
		{
			WaitForSecondsUpdate waitForSecondsUpdate2 = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate2.MaxTime = 0.1f;
			waitForSecondsUpdate2.Callback = delegate()
			{
				this.animationMoveNodeMap.Play(this.isActive);
			};
		}
		else
		{
			this.animationMoveNodeMap.Play(this.isActive);
		}
	}

	// Token: 0x060051A8 RID: 20904 RVA: 0x001784E4 File Offset: 0x001766E4
	public void AnimationDelegate()
	{
		if (this.ToggleAction != null)
		{
			UIController.Instance.UnLockBackButton();
			this.ToggleAction();
		}
		this.ToggleAction = null;
	}

	// Token: 0x060051A9 RID: 20905 RVA: 0x00178510 File Offset: 0x00176710
	public void OpenRateApp()
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP, true);
		popupRateController.SetMode(PopupRateController.Mode.Normal);
	}

	// Token: 0x060051AA RID: 20906 RVA: 0x00178538 File Offset: 0x00176738
	public void OpenSettings()
	{
		UIController.Instance.Push(POPUP_TYPE.SETTINGS, true);
	}

	// Token: 0x060051AB RID: 20907 RVA: 0x00178548 File Offset: 0x00176748
	public void OpenFaq()
	{
	}

	// Token: 0x060051AC RID: 20908 RVA: 0x0017854C File Offset: 0x0017674C
	public void ToggleMusic()
	{
	}

	// Token: 0x060051AD RID: 20909 RVA: 0x00178550 File Offset: 0x00176750
	public void ToggleSound()
	{
	}

	// Token: 0x060051AE RID: 20910 RVA: 0x00178554 File Offset: 0x00176754
	public void GOInbox()
	{
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter = (PopUpEffectInboxMessageCenter)UIController.Instance.Push(POPUP_TYPE.INBOX_MESSAGE_CENTER, true);
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter2 = popUpEffectInboxMessageCenter;
		popUpEffectInboxMessageCenter2.CloseResultCallback = (Action<PopUpEffectInboxMessageCenter.CloseResult>)Delegate.Combine(popUpEffectInboxMessageCenter2.CloseResultCallback, new Action<PopUpEffectInboxMessageCenter.CloseResult>(this.OnClosedInboxPopup));
	}

	// Token: 0x060051AF RID: 20911 RVA: 0x00178598 File Offset: 0x00176798
	private void OnClosedInboxPopup(PopUpEffectInboxMessageCenter.CloseResult r)
	{
		if (r == PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite)
		{
			this.Toogle(true, new Action(NodemapScenesController.GoBackAndClaimProgressiveInvite));
		}
	}

	// Token: 0x060051B0 RID: 20912 RVA: 0x001785B4 File Offset: 0x001767B4
	public void GOInboxFromOutsideSidePanel()
	{
		if (this.isActive)
		{
			if (!UIController.Instance.IsTopViewController(POPUP_TYPE.INBOX_MESSAGE_CENTER))
			{
				this.GOInbox();
			}
		}
		else
		{
			this.Toogle(false, new Action(this.GOInbox));
		}
	}

	// Token: 0x060051B1 RID: 20913 RVA: 0x001785FC File Offset: 0x001767FC
	public void ShowSettings()
	{
		UIController.Instance.Push(POPUP_TYPE.SETTINGS, true);
	}

	// Token: 0x060051B2 RID: 20914 RVA: 0x0017860C File Offset: 0x0017680C
	private void connectedToFacebook(bool isConnected)
	{
		this.containerNoConnectedToFacebook.SetActive(!isConnected);
		this.containerConnectedToFacebook.SetActive(isConnected);
	}

	// Token: 0x060051B3 RID: 20915 RVA: 0x0017862C File Offset: 0x0017682C
	public void connectToFacebook(Action callback)
	{
		if (UIController.Instance.ShowSpin("tid_fb_facebook_login", GameData.Instance.GetGlobalByKey("facebook_block_timeout", "0").AsInt, delegate
		{
			this.OnErrorConnect();
		}))
		{
			EventTrackerHelper.LinkExternalPlatform("side_panel", "facebook");
			HttpConnectionManager.Instance.FacebookLogin(delegate
			{
				this.UpdateResponseUpdateInboxMessages();
				if (callback != null)
				{
					callback();
				}
			}, true, null, null);
		}
	}

	// Token: 0x060051B4 RID: 20916 RVA: 0x001786B0 File Offset: 0x001768B0
	private void UpdateResponseUpdateInboxMessages()
	{
		if (this == null)
		{
			return;
		}
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			this.OnSuccessConnect();
			UIController.Instance.HideSpin();
		}
		else
		{
			this.OnErrorConnect();
		}
	}

	// Token: 0x060051B5 RID: 20917 RVA: 0x001786F4 File Offset: 0x001768F4
	public void diconnectFacebook()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected() && UIController.Instance.ShowSpin("tid_fb_facebook_logout", 0, null))
		{
			HttpConnectionManager.Instance.FacebookLogout();
			NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
			this.OnSuccessDisconnect();
			UIController.Instance.HideSpin();
		}
	}

	// Token: 0x060051B6 RID: 20918 RVA: 0x00178750 File Offset: 0x00176950
	public void OnPressedInviteFriends()
	{
		this.InviteFriends("SidePanel", null);
	}

	// Token: 0x060051B7 RID: 20919 RVA: 0x00178760 File Offset: 0x00176960
	private void CreateParticleInfo(string text)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text, false);
	}

	// Token: 0x060051B8 RID: 20920 RVA: 0x001787AC File Offset: 0x001769AC
	private void OpenGachaAfterToggle()
	{
		NodemapScenesController.Instance.OpenGachaScene(this._fbInviteSource);
	}

	// Token: 0x060051B9 RID: 20921 RVA: 0x001787C0 File Offset: 0x001769C0
	private void OnSuccessConnect()
	{
		this.CreateParticleInfo("tid_login_fb_success");
		UIController.Instance.UnLockBackButton();
	}

	// Token: 0x060051BA RID: 20922 RVA: 0x001787D8 File Offset: 0x001769D8
	private void OnErrorConnect()
	{
		UIController.Instance.HideSpin();
		this.CreateParticleInfo("tid_login_fb_canceled");
		UIController.Instance.UnLockBackButton();
	}

	// Token: 0x060051BB RID: 20923 RVA: 0x001787FC File Offset: 0x001769FC
	private void OnSuccessDisconnect()
	{
		this.CreateParticleInfo("tid_logout_fb_success");
		UIController.Instance.UnLockBackButton();
	}

	// Token: 0x060051BC RID: 20924 RVA: 0x00178814 File Offset: 0x00176A14
	private void checkFacebookConexion()
	{
		this.connectedToFacebook(HttpConnectionManager.Instance.FacebookIsConnected());
	}

	// Token: 0x060051BD RID: 20925 RVA: 0x00178828 File Offset: 0x00176A28
	public void InviteFriends(string source, Action callback)
	{
		this._fbInviteSource = source;
		this.SuccessCallback = callback;
		FacebookInviteHelper.Instance.Invite(source, new FacebookInviteHelper.ResultDelegate(this.OnFacebookInviteResult), base.transform.position);
	}

	// Token: 0x060051BE RID: 20926 RVA: 0x00178868 File Offset: 0x00176A68
	private void OnFacebookInviteResult(bool success, int amount)
	{
		if (success)
		{
			if (UserState.Instance.ViralGachaAvailableTimeLeft <= 0f && UserState.Instance.ViralGachaAvailable)
			{
				if (this.isActive)
				{
					this.Toogle(true, new Action(this.OpenGachaAfterToggle));
				}
				else
				{
					this.OpenGachaAfterToggle();
				}
			}
			if (this.SuccessCallback != null)
			{
				this.SuccessCallback();
			}
		}
		UIController.Instance.UnLockBackButton();
	}

	// Token: 0x04004225 RID: 16933
	public GameObject background;

	// Token: 0x04004226 RID: 16934
	public TweenPosition animationMoveUI;

	// Token: 0x04004227 RID: 16935
	public TweenPosition animationMoveNodeMap;

	// Token: 0x04004228 RID: 16936
	public GameObject containerNoConnectedToFacebook;

	// Token: 0x04004229 RID: 16937
	public GameObject containerConnectedToFacebook;

	// Token: 0x0400422A RID: 16938
	public GameObject facebookButtonsContainer;

	// Token: 0x0400422B RID: 16939
	public Camera cameraToDisplace;

	// Token: 0x0400422C RID: 16940
	public bool isActive;

	// Token: 0x0400422D RID: 16941
	private string _fbInviteSource;

	// Token: 0x0400422E RID: 16942
	public Action ToggleAction;

	// Token: 0x0400422F RID: 16943
	private Action SuccessCallback;
}
