using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D32 RID: 3378
public class PopupVideoAdReward : ViewController
{
	// Token: 0x06006446 RID: 25670 RVA: 0x001D7A60 File Offset: 0x001D5C60
	public static PopupVideoAdReward Create()
	{
		GameObject original = Resources.Load("Popups/PopupVideoAdReward") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupVideoAdReward component = gameObject.GetComponent<PopupVideoAdReward>();
		component.Init();
		return component;
	}

	// Token: 0x06006447 RID: 25671 RVA: 0x001D7A94 File Offset: 0x001D5C94
	public void SetReward(DLVideoAdManager.VideoAdSource source, ResourceData reward)
	{
		this._reward = reward;
		this._source = source;
		if (source != DLVideoAdManager.VideoAdSource.RewardLive)
		{
			if (source == DLVideoAdManager.VideoAdSource.RewardResource)
			{
				if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
				{
					this.ClaimRewardAndWatch.SetActive(true);
				}
				else
				{
					this.ClaimReward.SetActive(true);
				}
			}
		}
		else if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives + 1))
		{
			this.ClaimRewardAndWatch.SetActive(true);
		}
		else
		{
			this.ClaimReward.SetActive(true);
		}
		switch (this._reward.TypeResource)
		{
		case GameResourcesManager.ResourceType.GOLD:
			this.GoldReward.SetActive(true);
			break;
		case GameResourcesManager.ResourceType.GEMS:
			this.GemsReward.SetActive(true);
			break;
		case GameResourcesManager.ResourceType.LIVES:
			this.LiveReward.SetActive(true);
			break;
		}
		if (this.AmountLabel != null)
		{
			this.AmountLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(this._reward.Value), false);
		}
		if (source == DLVideoAdManager.VideoAdSource.RewardResource)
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
		else
		{
			this.RewardResourcesRoot.SetActive(false);
		}
	}

	// Token: 0x06006448 RID: 25672 RVA: 0x001D7C90 File Offset: 0x001D5E90
	public override void OnClose()
	{
		this.DeliverReward();
		base.OnClose();
	}

	// Token: 0x06006449 RID: 25673 RVA: 0x001D7CA0 File Offset: 0x001D5EA0
	private void DeliverReward()
	{
		EventTrackerHelper.VideoAdRewardEarning(this._reward.TypeResource, this._reward.Value);
		UserState.Instance.AddResource(this._reward, "VideoAds", string.Empty, true, true);
	}

	// Token: 0x0600644A RID: 25674 RVA: 0x001D7CE4 File Offset: 0x001D5EE4
	public void ClaimAndWatchNext()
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

	// Token: 0x0600644B RID: 25675 RVA: 0x001D7D18 File Offset: 0x001D5F18
	private void ShowVideoAd()
	{
		DLVideoAdManager.VideoAdSource source = this._source;
		if (source != DLVideoAdManager.VideoAdSource.RewardLive)
		{
			if (source == DLVideoAdManager.VideoAdSource.RewardResource)
			{
				ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("ClaimAndWatchResources");
			}
		}
		else
		{
			ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("ClaimAndWatchLive");
		}
		this.OnClose();
	}

	// Token: 0x0600644C RID: 25676 RVA: 0x001D7D78 File Offset: 0x001D5F78
	private void ShowPrepareVideoAd()
	{
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(true);
		}
		if (this.WatchNextVideo != null)
		{
			this.WatchNextVideo.isEnabled = false;
		}
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x04005603 RID: 22019
	public UILabel AmountLabel;

	// Token: 0x04005604 RID: 22020
	public GameObject LiveReward;

	// Token: 0x04005605 RID: 22021
	public GameObject GemsReward;

	// Token: 0x04005606 RID: 22022
	public GameObject GoldReward;

	// Token: 0x04005607 RID: 22023
	public GameObject ClaimReward;

	// Token: 0x04005608 RID: 22024
	public GameObject ClaimRewardAndWatch;

	// Token: 0x04005609 RID: 22025
	public GameObject LoadingSprite;

	// Token: 0x0400560A RID: 22026
	public UIButton WatchNextVideo;

	// Token: 0x0400560B RID: 22027
	public GameObject RewardResourcesRoot;

	// Token: 0x0400560C RID: 22028
	public GameObject GridVideoAds;

	// Token: 0x0400560D RID: 22029
	public GameObject GiftVideoAdsPrefab;

	// Token: 0x0400560E RID: 22030
	private int _maxSizeGrid = 200;

	// Token: 0x0400560F RID: 22031
	private ResourceData _reward;

	// Token: 0x04005610 RID: 22032
	private DLVideoAdManager.VideoAdSource _source;
}
