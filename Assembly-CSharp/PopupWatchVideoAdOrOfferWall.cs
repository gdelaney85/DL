using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D33 RID: 3379
public class PopupWatchVideoAdOrOfferWall : ViewController
{
	// Token: 0x17000B48 RID: 2888
	// (get) Token: 0x0600644E RID: 25678 RVA: 0x001D7E00 File Offset: 0x001D6000
	// (set) Token: 0x0600644F RID: 25679 RVA: 0x001D7E08 File Offset: 0x001D6008
	public string Source { get; set; }

	// Token: 0x06006450 RID: 25680 RVA: 0x001D7E14 File Offset: 0x001D6014
	public static PopupWatchVideoAdOrOfferWall Create()
	{
		GameObject original = Resources.Load("Popups/PopupWatchVideoAdOrOfferWall") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupWatchVideoAdOrOfferWall component = gameObject.GetComponent<PopupWatchVideoAdOrOfferWall>();
		component.Init();
		return component;
	}

	// Token: 0x06006451 RID: 25681 RVA: 0x001D7E48 File Offset: 0x001D6048
	public override void Init()
	{
		base.Init();
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			this._levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(new Action<bool>(this.UnlockElementVideoAd));
		ServiceLocator.Instance.VideoAdMgr.RegisterOnOfferWallFinished(new Action<bool>(this.UnlockElementOfferWall));
		this.ShowVideoAdButton();
		this.ShowVideoAdRewards();
	}

	// Token: 0x06006452 RID: 25682 RVA: 0x001D7EC8 File Offset: 0x001D60C8
	private void ShowVideoAdRewards()
	{
		List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
		int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
		for (int i = 0; i < rewardResources.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.GridVideoAds, this.GiftVideoAdsPrefab);
			gameObject.SetActive(true);
			gameObject.GetComponent<VideoAdsGiftItemController>().Init(rewardResources[i], indexRewardResource > i, indexRewardResource == i);
		}
		int num = Mathf.Max(1, rewardResources.Count - 1);
		int num2 = this._maxSizeGrid / num;
		UIGrid component = this.GridVideoAds.GetComponent<UIGrid>();
		component.cellWidth = (float)num2;
		component.Reposition();
	}

	// Token: 0x06006453 RID: 25683 RVA: 0x001D7F78 File Offset: 0x001D6178
	private void ShowVideoAdButton()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled() && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.ButtonVideoOn.SetActive(true);
				this.ButtonVideoOff.SetActive(false);
			}
			else
			{
				this.ButtonVideoOn.SetActive(false);
				this.ButtonVideoOff.SetActive(true);
				this.LabelVideoOff.SetKey("tid_gatcha_cooldown_free__gift", false, new string[]
				{
					PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft())
				});
			}
		}
		else
		{
			this.ButtonVideoOn.SetActive(false);
			this.ButtonVideoOff.SetActive(true);
			this.LabelVideoOff.SetKey("tid_popup_not_enought_complete", false, new string[]
			{
				this._levelCompleteVideos.lvlworld.ToString(),
				this._levelCompleteVideos.NodeId.ToString()
			});
		}
	}

	// Token: 0x06006454 RID: 25684 RVA: 0x001D8084 File Offset: 0x001D6284
	public void OnVideoAdPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x06006455 RID: 25685 RVA: 0x001D80B8 File Offset: 0x001D62B8
	public void OnWallOfferPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsOfferWallAvailable())
		{
			this.ShowOfferWall();
		}
		else
		{
			this.ShowPrepareOfferWall();
		}
	}

	// Token: 0x06006456 RID: 25686 RVA: 0x001D80EC File Offset: 0x001D62EC
	public void CloseButton()
	{
		EventTrackerHelper.FreeGemsPopupClose("Close_popup", this.Source);
		this.OnClose();
	}

	// Token: 0x06006457 RID: 25687 RVA: 0x001D8104 File Offset: 0x001D6304
	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnOfferWallAvailable(new Action(this.ShowOfferWall));
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(new Action<bool>(this.UnlockElementVideoAd));
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnOfferWallFinished(new Action<bool>(this.UnlockElementOfferWall));
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	// Token: 0x06006458 RID: 25688 RVA: 0x001D8194 File Offset: 0x001D6394
	public void ShowInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.OfferWall);
	}

	// Token: 0x06006459 RID: 25689 RVA: 0x001D81A8 File Offset: 0x001D63A8
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.FreeGemsPopupClose("VideoAds", this.Source);
		this.OnClose();
	}

	// Token: 0x0600645A RID: 25690 RVA: 0x001D81E0 File Offset: 0x001D63E0
	private void ShowPrepareVideoAd()
	{
		this.UnlockElementVideoAd(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x0600645B RID: 25691 RVA: 0x001D8220 File Offset: 0x001D6420
	private void ShowOfferWall()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowOfferWall("NodemapIcon");
		EventTrackerHelper.FreeGemsPopupClose("OfferWall", this.Source);
		this.OnClose();
	}

	// Token: 0x0600645C RID: 25692 RVA: 0x001D8258 File Offset: 0x001D6458
	private void ShowPrepareOfferWall()
	{
		this.UnlockElementOfferWall(false);
		ServiceLocator.Instance.VideoAdMgr.RequestOfferWall();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnOfferWallAvailable(new Action(this.ShowOfferWall));
	}

	// Token: 0x0600645D RID: 25693 RVA: 0x001D8298 File Offset: 0x001D6498
	private void UnlockElementVideoAd(bool enabled = true)
	{
		base.updateColliders(enabled, this.ButtonVideoOn.transform);
		this.VideoAdsLoadingObj.SetActive(!enabled);
	}

	// Token: 0x0600645E RID: 25694 RVA: 0x001D82BC File Offset: 0x001D64BC
	private void UnlockElementOfferWall(bool enabled = true)
	{
		base.updateColliders(enabled, this.ButtonOfferWall.transform);
		this.OfferWallLoadingObj.SetActive(!enabled);
	}

	// Token: 0x0600645F RID: 25695 RVA: 0x001D82E0 File Offset: 0x001D64E0
	private void LateUpdate()
	{
		this.ShowVideoAdButton();
	}

	// Token: 0x04005611 RID: 22033
	public GameObject ButtonVideoOn;

	// Token: 0x04005612 RID: 22034
	public GameObject ButtonVideoOff;

	// Token: 0x04005613 RID: 22035
	public GameObject ButtonOfferWall;

	// Token: 0x04005614 RID: 22036
	public GameObject GridVideoAds;

	// Token: 0x04005615 RID: 22037
	public GameObject GiftVideoAdsPrefab;

	// Token: 0x04005616 RID: 22038
	public GameObject VideoAdsLoadingObj;

	// Token: 0x04005617 RID: 22039
	public GameObject OfferWallLoadingObj;

	// Token: 0x04005618 RID: 22040
	public UILabel LabelVideoOff;

	// Token: 0x04005619 RID: 22041
	private int _maxSizeGrid = 200;

	// Token: 0x0400561A RID: 22042
	private LevelData _levelCompleteVideos;
}
