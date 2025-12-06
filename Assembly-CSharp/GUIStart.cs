using System;
using System.Collections;
using DarkTonic.MasterAudio;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000A88 RID: 2696
public class GUIStart : MonoBehaviour
{
	// Token: 0x06004FAC RID: 20396 RVA: 0x0016A2CC File Offset: 0x001684CC
	private void Awake()
	{
		HttpConnectionManager.Instance.LoginErrorResponseEvent += this.OnLoginErrorResponse;
		ServiceLocator.Instance.AppEvents.RegisterGameWasLoaded(-10000, new Action(this.OnGameWasLoaded));
	}

	// Token: 0x06004FAD RID: 20397 RVA: 0x0016A310 File Offset: 0x00168510
	private void Start()
	{
		if (this.Loading != null)
		{
			this.Loading.SetActive(true);
		}
		if (HttpConnectionManager.Instance != null && HttpConnectionManager.Instance.TroubleLogin)
		{
			this.ShowUnableToStartPopup();
		}
		else
		{
			base.StartCoroutine(this.ShowNoConnectionAfter(HttpConnectionManager.Instance.SPLogin.Timeout));
		}
		MasterAudio.PlaySoundAndForget("GameStart", 1f, null, 0f, null);
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(false);
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x0016A3A8 File Offset: 0x001685A8
	private void Update()
	{
		if (this._canStart && HttpConnectionManager.Instance.ShouldNotShowPopup())
		{
			if (this._noConnectionPopupShown)
			{
				this.HideUnableToStartPopup();
			}
			else
			{
				this.FirstClick();
			}
		}
	}

	// Token: 0x06004FAF RID: 20399 RVA: 0x0016A3EC File Offset: 0x001685EC
	private void UpdateToNewVersion()
	{
		Caching.CleanCache();
		PersistentAudioSettings.MixerVolume = new float?(1f);
		PersistentAudioSettings.MusicVolume = new float?(1f);
		PlayerPrefs.SetString(ServiceLocator.PlayerPrefVersionKey, GlobalAppData.Version);
		PlayerPrefs.Save();
	}

	// Token: 0x06004FB0 RID: 20400 RVA: 0x0016A434 File Offset: 0x00168634
	public void FirstClick()
	{
		if (this._enableTouches)
		{
			this._enableTouches = false;
			EventTrackerHelper.LoginStep("1004");
			base.StopAllCoroutines();
			if (GameData.Instance.GetGlobalByKey("start_directly_to_episodes", "0") != null && GameData.Instance.GetGlobalByKey("start_directly_to_episodes", "0").AsBool && UserState.Instance.MaxLevelReachedAnyEpisode > 1)
			{
				string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
				GameData.Instance.GameMode = GAMEMODE.EPISODE;
				GameData.Instance.CurrentEpisodeId = maxPlayableCampaignIdForMode;
			}
			UserState.Instance.CampaignScoreCalculator();
			HttpConnectionManager.Instance.SendGetSocialRanking(null);
			TransitionScreenController.GoToInitScreen(true, false);
		}
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x0016A4E8 File Offset: 0x001686E8
	private IEnumerator ShowNoConnectionAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (!HttpConnectionManager.Instance.IsLoggedIn && !HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			this.ShowUnableToStartPopup();
		}
		yield break;
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x0016A514 File Offset: 0x00168714
	public void ShowUnableToStartPopup()
	{
		if (!this._noConnectionPopupShown)
		{
			NodeMapPopUpController nodeMapPopUpController = UnityEngine.Object.FindObjectOfType<NodeMapPopUpController>();
			if (nodeMapPopUpController)
			{
				nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnection);
				this._noConnectionPopupShown = true;
			}
		}
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x0016A54C File Offset: 0x0016874C
	private void HideUnableToStartPopup()
	{
		if (this._noConnectionPopupShown)
		{
			PopUpEffectInformation popUpEffectInformation = UnityEngine.Object.FindObjectOfType<PopUpEffectInformation>();
			if (popUpEffectInformation)
			{
				popUpEffectInformation.OnClose();
				this._noConnectionPopupShown = false;
			}
		}
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x0016A584 File Offset: 0x00168784
	private void OnGameWasLoaded()
	{
		this._canStart = HttpConnectionManager.Instance.IsLoggedIn;
		ProxyPadController.Instance.PadControlManager.CheckPads();
		if (this._canStart && UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value) == GUIStart.kFirstLevel)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventFirstFunnel);
		}
		if (PlayerPrefs.HasKey(ServiceLocator.PlayerPrefVersionKey))
		{
			string @string = PlayerPrefs.GetString(ServiceLocator.PlayerPrefVersionKey);
			string version = GlobalAppData.Version;
			if (double.Parse(@string) < double.Parse(version))
			{
				Caching.CleanCache();
				PlayerPrefs.SetString(ServiceLocator.PlayerPrefVersionKey, GlobalAppData.Version);
			}
		}
		else
		{
			this.UpdateToNewVersion();
		}
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x0016A64C File Offset: 0x0016884C
	private void OnLoginErrorResponse(Attr data)
	{
		if (HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			this._noConnectionPopupShown = true;
			if (UIController.Instance != null)
			{
				PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE, true);
				if (popupForceUpgrade != null)
				{
					popupForceUpgrade.SetUpgrade(true, HttpConnectionManager.Instance.UserId.ToString(), data);
				}
			}
			Caching.CleanCache();
		}
		else if (HttpConnectionManager.Instance.CustomerSupportNeeded)
		{
			this._noConnectionPopupShown = true;
			if (UIController.Instance != null)
			{
				PopUpEffectCustomerSupport popUpEffectCustomerSupport = (PopUpEffectCustomerSupport)UIController.Instance.Push(POPUP_TYPE.FORCE_CUSTOMER_SUPPORT, true);
				if (popUpEffectCustomerSupport != null)
				{
					popUpEffectCustomerSupport.SetInfo(HttpConnectionManager.Instance.UserId.ToString(), false);
				}
			}
		}
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x0016A724 File Offset: 0x00168924
	private void OnDestroy()
	{
		HttpConnectionManager.Instance.LoginErrorResponseEvent -= this.OnLoginErrorResponse;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.AppEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
		}
	}

	// Token: 0x04003F6C RID: 16236
	private const string GoToEpisodesDirectlyGlobal = "start_directly_to_episodes";

	// Token: 0x04003F6D RID: 16237
	private static readonly int kFirstLevel = 1;

	// Token: 0x04003F6E RID: 16238
	public GameObject Loading;

	// Token: 0x04003F6F RID: 16239
	public UILabel loadingLabel;

	// Token: 0x04003F70 RID: 16240
	private bool _canStart;

	// Token: 0x04003F71 RID: 16241
	private bool _enableTouches = true;

	// Token: 0x04003F72 RID: 16242
	private bool _noConnectionPopupShown;
}
