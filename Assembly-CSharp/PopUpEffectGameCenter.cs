using System;
using SocialPoint.Login;
using UnityEngine;

// Token: 0x02000D10 RID: 3344
public class PopUpEffectGameCenter : ViewController
{
	// Token: 0x060062FB RID: 25339 RVA: 0x001CEC2C File Offset: 0x001CCE2C
	public override bool CanBeClosed()
	{
		return this.CloseButton.activeSelf;
	}

	// Token: 0x060062FC RID: 25340 RVA: 0x001CEC3C File Offset: 0x001CCE3C
	public static PopUpEffectGameCenter Create()
	{
		GameObject original = Resources.Load("Popups/PopupGameCenterAccount") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectGameCenter component = gameObject.GetComponent<PopUpEffectGameCenter>();
		component.Init();
		return component;
	}

	// Token: 0x060062FD RID: 25341 RVA: 0x001CEC70 File Offset: 0x001CCE70
	public override void Init()
	{
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpGameCenter, true);
		if (this.AndroidContainer != null)
		{
			this.AndroidContainer.SetActive(true);
		}
		base.Init();
	}

	// Token: 0x060062FE RID: 25342 RVA: 0x001CECB8 File Offset: 0x001CCEB8
	public void SetExternalPlatformMessage(string key, bool enableButtons = true)
	{
		if (this.GooglePlayLabel != null)
		{
			this.GooglePlayLabel.SetKey(key, false, new string[]
			{
				PlayerPrefs.GetString(HttpConnectionManager.CreateLinkNameKey(GooglePlayLink.LinkName))
			});
		}
		if (this.CloseButton != null)
		{
			this.CloseButton.SetActive(enableButtons);
		}
		if (this.AcceptButton != null)
		{
			this.AcceptButton.SetActive(enableButtons);
		}
		if (this.DeclineButton != null)
		{
			this.DeclineButton.SetActive(enableButtons);
		}
	}

	// Token: 0x060062FF RID: 25343 RVA: 0x001CED54 File Offset: 0x001CCF54
	public void OnUseGameCenter()
	{
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			TutorialManager.Instance.DestroyTutorial();
		}
		this._useExternalPlatforn = true;
		ExternalPlatformPopupManager.Instance.UseExternalPlatform(this._useExternalPlatforn);
		this.SetExternalPlatformMessage("tid_google_play_loading", false);
		ServiceLocator.Instance.AppEvents.RegisterGameWasLoaded(50000, new Action(this.OnGameWasLoaded));
		Time.timeScale = 1f;
	}

	// Token: 0x06006300 RID: 25344 RVA: 0x001CEDC8 File Offset: 0x001CCFC8
	private void OnGameWasLoaded()
	{
		ServiceLocator.Instance.AppEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
		this.OnClose();
	}

	// Token: 0x06006301 RID: 25345 RVA: 0x001CEDEC File Offset: 0x001CCFEC
	public void OnClosePopupButton()
	{
		this.OnClose();
	}

	// Token: 0x06006302 RID: 25346 RVA: 0x001CEDF4 File Offset: 0x001CCFF4
	public override void OnClose()
	{
		if (!this._useExternalPlatforn)
		{
			ExternalPlatformPopupManager.Instance.UseExternalPlatform(this._useExternalPlatforn);
		}
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x0400548A RID: 21642
	public UILabel GameCenterLabel;

	// Token: 0x0400548B RID: 21643
	public UILabel GooglePlayLabel;

	// Token: 0x0400548C RID: 21644
	public GameObject CloseButton;

	// Token: 0x0400548D RID: 21645
	public GameObject AcceptButton;

	// Token: 0x0400548E RID: 21646
	public GameObject DeclineButton;

	// Token: 0x0400548F RID: 21647
	public GameObject IOSContainer;

	// Token: 0x04005490 RID: 21648
	public GameObject AndroidContainer;

	// Token: 0x04005491 RID: 21649
	private bool _useExternalPlatforn;
}
