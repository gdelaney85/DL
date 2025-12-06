using System;
using UnityEngine;

// Token: 0x02000D1D RID: 3357
public class PopUpEffectSettings : ViewController
{
	// Token: 0x060063A7 RID: 25511 RVA: 0x001D35BC File Offset: 0x001D17BC
	public static PopUpEffectSettings Create()
	{
		GameObject original = Resources.Load("Popups/PopUpSettings") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectSettings component = gameObject.GetComponent<PopUpEffectSettings>();
		component.Init();
		return component;
	}

	// Token: 0x060063A8 RID: 25512 RVA: 0x001D35F0 File Offset: 0x001D17F0
	public override void Init()
	{
		base.Init();
		this.ContainerGameCenter.gameObject.SetActive(false);
		this.ContainerGooglePlay.gameObject.SetActive(true);
	}

	// Token: 0x060063A9 RID: 25513 RVA: 0x001D3628 File Offset: 0x001D1828
	private void OnDestroy()
	{
		ServiceLocator.Instance.LocalizationManager.LanguageFinishedChangingEvent -= this.ChangeLanguageFinished;
	}

	// Token: 0x060063AA RID: 25514 RVA: 0x001D3648 File Offset: 0x001D1848
	private void ChangeLanguageFinished()
	{
		this.languagePopupLabel.SetKey(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized(), false);
	}

	// Token: 0x060063AB RID: 25515 RVA: 0x001D3670 File Offset: 0x001D1870
	private void Start()
	{
		ServiceLocator.Instance.LocalizationManager.LanguageFinishedChangingEvent += this.ChangeLanguageFinished;
		this.ChangeLanguageFinished();
		this._userIDLabel.SetKey("tid_app_user_id", false, new string[]
		{
			HttpConnectionManager.Instance.UserId.ToString()
		});
		if (GlobalAppData.DeviceInfo != null && GlobalAppData.DeviceInfo.AppInfo != null)
		{
			this._versionLabel.SetKey("tid_app_version_id", false, new string[]
			{
				GlobalAppData.DeviceInfo.AppInfo.ShortVersion
			});
		}
		this._connectedGooglePlay = HttpConnectionManager.Instance.GooglePlayIsConnected();
		this.CheckButtonAchievement();
	}

	// Token: 0x060063AC RID: 25516 RVA: 0x001D3724 File Offset: 0x001D1924
	public void ChangeLanguage(ContainerDropDown container)
	{
		if (container != null)
		{
			ServiceLocator.Instance.LocalizationManager.ChangeLanguage(container.Key);
		}
		this.CloseLanguagesPopup();
	}

	// Token: 0x060063AD RID: 25517 RVA: 0x001D3758 File Offset: 0x001D1958
	public void relinkToGameCenter()
	{
	}

	// Token: 0x060063AE RID: 25518 RVA: 0x001D375C File Offset: 0x001D195C
	private void ShowLanguages()
	{
		if (this.DropDown != null)
		{
			this.DropDown.CreateChilds();
		}
		this.languagePopupLabel.SetKey(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized(), false);
	}

	// Token: 0x060063AF RID: 25519 RVA: 0x001D37A0 File Offset: 0x001D19A0
	public void ShowLanguagesPopup()
	{
		this.DropDown.gameObject.SetActive(true);
		this.ShowLanguages();
	}

	// Token: 0x060063B0 RID: 25520 RVA: 0x001D37BC File Offset: 0x001D19BC
	public void CloseLanguagesPopup()
	{
		this.DropDown.DestroyDropDownObjects();
		this.DropDown.gameObject.SetActive(false);
	}

	// Token: 0x060063B1 RID: 25521 RVA: 0x001D37DC File Offset: 0x001D19DC
	public void OnVisitUs()
	{
		Application.OpenURL(GameData.Instance.GetViralityGlobalByKey("facebook_site", string.Empty).AsString);
	}

	// Token: 0x060063B2 RID: 25522 RVA: 0x001D37FC File Offset: 0x001D19FC
	public void OnFollowUs()
	{
		Application.OpenURL(GameData.Instance.GetViralityGlobalByKey("twitter_site", string.Empty).AsString);
	}

	// Token: 0x060063B3 RID: 25523 RVA: 0x001D381C File Offset: 0x001D1A1C
	public void Login()
	{
		EventTrackerHelper.LinkExternalPlatform("settings_popup", "google_play");
		HttpConnectionManager.Instance.LoginGooglePlay();
	}

	// Token: 0x060063B4 RID: 25524 RVA: 0x001D3838 File Offset: 0x001D1A38
	private void CheckButtonAchievement()
	{
		if (HttpConnectionManager.Instance.GooglePlayIsConnected())
		{
			this.AchievementButton.defaultColor = Color.white;
			this.AchievementButton.disabledColor = Color.white;
			this.AchievementButton.pressed = Color.white;
			this.AchievementButton.GetComponent<Collider>().enabled = true;
			UIButton componentInParent = this.LoginLabel.GetComponentInParent<UIButton>();
			componentInParent.defaultColor = Color.red;
			componentInParent.pressed = componentInParent.defaultColor;
			componentInParent.hover = componentInParent.pressed;
		}
		else
		{
			this.LoginLabel.SetKey("tid_google_play_log_in", false);
			this.AchievementButton.defaultColor = Color.gray;
			this.AchievementButton.disabledColor = Color.gray;
			this.AchievementButton.pressed = Color.gray;
			this.AchievementButton.GetComponent<Collider>().enabled = false;
			UIButton componentInParent2 = this.LoginLabel.GetComponentInParent<UIButton>();
			componentInParent2.defaultColor = new Color(0.69803923f, 0.8862745f, 0.2509804f);
			componentInParent2.pressed = componentInParent2.defaultColor;
			componentInParent2.hover = componentInParent2.pressed;
		}
	}

	// Token: 0x060063B5 RID: 25525 RVA: 0x001D395C File Offset: 0x001D1B5C
	private void Update()
	{
		if (HttpConnectionManager.Instance.GooglePlayIsConnected() && !this._connectedGooglePlay)
		{
			this.LoginLabel.SetKey("tid_google_play_log_out", false);
			this.AchievementButton.defaultColor = Color.white;
			this.AchievementButton.disabledColor = Color.white;
			this.AchievementButton.pressed = Color.white;
			this.AchievementButton.GetComponent<Collider>().enabled = true;
			UIButton componentInParent = this.LoginLabel.GetComponentInParent<UIButton>();
			componentInParent.defaultColor = Color.red;
			componentInParent.pressed = componentInParent.defaultColor;
			componentInParent.hover = componentInParent.pressed;
			this._connectedGooglePlay = true;
		}
		else if (!HttpConnectionManager.Instance.GooglePlayIsConnected() && this._connectedGooglePlay)
		{
			this._connectedGooglePlay = false;
			this.LoginLabel.SetKey("tid_google_play_log_in", false);
			this.AchievementButton.defaultColor = Color.gray;
			this.AchievementButton.disabledColor = Color.gray;
			this.AchievementButton.pressed = Color.gray;
			this.AchievementButton.GetComponent<Collider>().enabled = false;
			UIButton componentInParent2 = this.LoginLabel.GetComponentInParent<UIButton>();
			componentInParent2.defaultColor = new Color(0.69803923f, 0.8862745f, 0.2509804f);
			componentInParent2.pressed = componentInParent2.defaultColor;
			componentInParent2.hover = componentInParent2.pressed;
		}
	}

	// Token: 0x060063B6 RID: 25526 RVA: 0x001D3AC4 File Offset: 0x001D1CC4
	public void ShowAchievements()
	{
		HttpConnectionManager.Instance.ShowAchievements();
	}

	// Token: 0x060063B7 RID: 25527 RVA: 0x001D3AD0 File Offset: 0x001D1CD0
	public void OpenFaq()
	{
	}

	// Token: 0x060063B8 RID: 25528 RVA: 0x001D3AD4 File Offset: 0x001D1CD4
	public void OnPrivacyPolicy()
	{
		string asString = GameData.Instance.GetGlobalByKey("privacy_policy_url", "https://www.take2games.com/privacy/").AsString;
		Application.OpenURL(asString);
	}

	// Token: 0x060063B9 RID: 25529 RVA: 0x001D3B04 File Offset: 0x001D1D04
	public void OnTermsOfService()
	{
		string asString = GameData.Instance.GetGlobalByKey("terms_of_service_url", "https://www.take2games.com/legal/").AsString;
		Application.OpenURL(asString);
	}

	// Token: 0x04005546 RID: 21830
	public UILabel _userIDLabel;

	// Token: 0x04005547 RID: 21831
	public UILabel _versionLabel;

	// Token: 0x04005548 RID: 21832
	public UILabel languagePopupLabel;

	// Token: 0x04005549 RID: 21833
	public DropDownScroll DropDown;

	// Token: 0x0400554A RID: 21834
	public UIWidget ContainerGameCenter;

	// Token: 0x0400554B RID: 21835
	public UIWidget ContainerGooglePlay;

	// Token: 0x0400554C RID: 21836
	public UILabel LoginLabel;

	// Token: 0x0400554D RID: 21837
	public UIButton AchievementButton;

	// Token: 0x0400554E RID: 21838
	public UISprite spriteGoogle;

	// Token: 0x0400554F RID: 21839
	private bool _connectedGooglePlay = true;
}
