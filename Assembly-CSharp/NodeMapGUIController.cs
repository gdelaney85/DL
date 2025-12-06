using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C32 RID: 3122
public class NodeMapGUIController : ScreenController
{
	// Token: 0x06005DA7 RID: 23975 RVA: 0x001ADD58 File Offset: 0x001ABF58
	public override void ReloadData()
	{
		if (!this.inited)
		{
			this.inited = true;
			this.OnEnable();
		}
		this.cameraObj = UnityEngine.Object.FindObjectOfType<NodeMapCameraEffects>();
		if (this.cameraObj != null)
		{
			this.cameraObj.enabled = true;
		}
		this.SetLabels();
	}

	// Token: 0x06005DA8 RID: 23976 RVA: 0x001ADDAC File Offset: 0x001ABFAC
	private void SetLabels()
	{
		this.nameNodemap.SetKey(GameData.Instance.GetCurrentCampaign().Name, false);
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode();
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		int num2 = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.KEY];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		int num3 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL], num);
		int num4 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.KEY], num2);
		this.KeyLabel.SetText(num4 + "/" + num2, false);
		this.CrystalLabel.SetText(num3 + "/" + num, false);
	}

	// Token: 0x06005DA9 RID: 23977 RVA: 0x001ADE64 File Offset: 0x001AC064
	public void ShowMostValuableResources()
	{
		if (this._showedResources)
		{
			this._timeDelta = 0f;
		}
		else
		{
			SharedDataDragon.Instance.nodeMapController.ShowMostValuableNotPickedResources();
			this._timeDelta = 0f;
			this._showedResources = true;
		}
	}

	// Token: 0x06005DAA RID: 23978 RVA: 0x001ADEB0 File Offset: 0x001AC0B0
	public void ShowTreasuresPanel(bool show, bool animate = false)
	{
		float alpha = (!show) ? 0f : 1f;
		float duration = (!animate) ? 0f : 0.2f;
		TweenAlpha.Begin(this.buttonRewardsBackground, duration, alpha);
	}

	// Token: 0x06005DAB RID: 23979 RVA: 0x001ADEF8 File Offset: 0x001AC0F8
	public void HideMostValuableResources()
	{
		this._showedResources = false;
		SharedDataDragon.Instance.nodeMapController.HideMostValuableNotPickedResources();
	}

	// Token: 0x06005DAC RID: 23980 RVA: 0x001ADF10 File Offset: 0x001AC110
	private void OnEnable()
	{
		if (!this.inited)
		{
			return;
		}
		if (!UIController.Instance.HasViewControllersOpeneded())
		{
			UIController.Instance.UnlockCamera(true);
		}
		this._isOfferWallActivated = GameData.Instance.GetOfferWallData().Enable;
		CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
		if (currentCampaign != null)
		{
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.Init(currentCampaign);
			}
		}
		ServiceLocator.Instance.CrossPromotion.CreateButtonCrossPromo();
		this.ShowVideoAdsButtonButton(true);
	}

	// Token: 0x06005DAD RID: 23981 RVA: 0x001ADFB0 File Offset: 0x001AC1B0
	private void Awake()
	{
		NodeMapGUIController.Instance = this;
		SharedDataDragon.Instance.nodeMapGUI = this;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(new Action<bool>(this.ShowVideoAdsButtonButton));
		}
	}

	// Token: 0x06005DAE RID: 23982 RVA: 0x001ADFF4 File Offset: 0x001AC1F4
	private void OnDisable()
	{
		this.HideMostValuableResources();
	}

	// Token: 0x06005DAF RID: 23983 RVA: 0x001ADFFC File Offset: 0x001AC1FC
	private void OnDestroy()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NodeMapGUIController.Instance = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(new Action<bool>(this.ShowVideoAdsButtonButton));
		}
	}

	// Token: 0x06005DB0 RID: 23984 RVA: 0x001AE060 File Offset: 0x001AC260
	public override void OnBack()
	{
		NodemapScenesController.Instance.commonElementsObj.OnBack();
	}

	// Token: 0x06005DB1 RID: 23985 RVA: 0x001AE074 File Offset: 0x001AC274
	public void Update()
	{
		if (this._showedResources)
		{
			this._timeDelta += Time.deltaTime;
			if (this._timeDelta >= this.timeToHideResources)
			{
				this.HideMostValuableResources();
			}
		}
	}

	// Token: 0x06005DB2 RID: 23986 RVA: 0x001AE0B8 File Offset: 0x001AC2B8
	public override void OnClose()
	{
		UIController.Instance.PushScreen(NodemapScenesController.Instance.InitScreenUI);
	}

	// Token: 0x06005DB3 RID: 23987 RVA: 0x001AE0D0 File Offset: 0x001AC2D0
	public void OnVideoAdPressed()
	{
		if (this._isOfferWallActivated)
		{
			PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL, true);
			popupWatchVideoAdOrOfferWall.Source = "NodemapIcon";
			return;
		}
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x06005DB4 RID: 23988 RVA: 0x001AE12C File Offset: 0x001AC32C
	private void UnlockElement(bool enabled)
	{
		base.updateColliders(enabled, this.VideoAdsLoadingObj.transform);
		this.VideoAdsLoadingObj.SetActive(!enabled);
	}

	// Token: 0x06005DB5 RID: 23989 RVA: 0x001AE150 File Offset: 0x001AC350
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		this.UnlockElement(true);
	}

	// Token: 0x06005DB6 RID: 23990 RVA: 0x001AE170 File Offset: 0x001AC370
	private void ShowPrepareVideoAd()
	{
		this.UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x06005DB7 RID: 23991 RVA: 0x001AE1B0 File Offset: 0x001AC3B0
	public void ShowVideoAdsButtonButton(bool result)
	{
		if (!ServiceLocator.IsValid)
		{
			return;
		}
		if (GameData.Instance.GetVideoAdsData().Enable && GameData.Instance.GetVideoAdsData().ShowAtNodemap && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (this._isOfferWallActivated || ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.VideoAdsButton.SetActive(true);
				this.VideoAdsLabel.SetKey("tid_popup_wall_offer_title", false);
			}
		}
		else
		{
			this.VideoAdsButton.SetActive(false);
		}
		Vector3 zero = Vector3.zero;
		zero.y = (ServiceLocator.Instance.CrossPromotion.ShowCrossPromo() ? (zero.y - (float)this.CrossPromoButtonContainer.height - 20f) : zero.y);
		this.VideoAdsButton.transform.localPosition = zero;
	}

	// Token: 0x04004E45 RID: 20037
	private const float kPunchScale = 0.1f;

	// Token: 0x04004E46 RID: 20038
	private const float kTimeScale = 1.5f;

	// Token: 0x04004E47 RID: 20039
	public static NodeMapGUIController Instance;

	// Token: 0x04004E48 RID: 20040
	public NodeMapController nodemapController;

	// Token: 0x04004E49 RID: 20041
	public GameObject closeInfoBackground;

	// Token: 0x04004E4A RID: 20042
	public GameObject buttonRewardsBackground;

	// Token: 0x04004E4B RID: 20043
	public UILabel nameNodemap;

	// Token: 0x04004E4C RID: 20044
	public UILabel KeyLabel;

	// Token: 0x04004E4D RID: 20045
	public UILabel CrystalLabel;

	// Token: 0x04004E4E RID: 20046
	public UILabel VideoAdsLabel;

	// Token: 0x04004E4F RID: 20047
	public float timeToHideResources = 5f;

	// Token: 0x04004E50 RID: 20048
	public NodeMapCameraEffects cameraObj;

	// Token: 0x04004E51 RID: 20049
	public UIWidget CrossPromoButtonContainer;

	// Token: 0x04004E52 RID: 20050
	public bool inited;

	// Token: 0x04004E53 RID: 20051
	public GameObject VideoAdsButton;

	// Token: 0x04004E54 RID: 20052
	public GameObject VideoAdsLoadingObj;

	// Token: 0x04004E55 RID: 20053
	private float _timeDelta;

	// Token: 0x04004E56 RID: 20054
	private bool _showedResources;

	// Token: 0x04004E57 RID: 20055
	private bool _isOfferWallActivated;
}
