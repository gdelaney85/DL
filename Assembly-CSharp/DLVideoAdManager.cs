using System;
using DarkTonic.MasterAudio;
using FyberPlugin;

// Token: 0x02000DC6 RID: 3526
public class DLVideoAdManager : VideoAdManager
{
	// Token: 0x06006BA8 RID: 27560 RVA: 0x001FA5E4 File Offset: 0x001F87E4
	public override void Init(bool notifyUser, bool userVirtualCurrency, bool enable, string appId, string userId, string securityToken)
	{
		base.Init(notifyUser, userVirtualCurrency, enable, appId, userId, securityToken);
		this._rewardedVideoTS = 0.0;
	}

	// Token: 0x06006BA9 RID: 27561 RVA: 0x001FA604 File Offset: 0x001F8804
	public void RegisterOnAdStarted(Action action)
	{
		this._videoAdStarted = (Action)Delegate.Combine(this._videoAdStarted, action);
	}

	// Token: 0x06006BAA RID: 27562 RVA: 0x001FA620 File Offset: 0x001F8820
	public void UnRegisterOnAdStarted(Action action)
	{
		this._videoAdStarted = (Action)Delegate.Remove(this._videoAdStarted, action);
	}

	// Token: 0x06006BAB RID: 27563 RVA: 0x001FA63C File Offset: 0x001F883C
	public void RegisterOnOfferWallStarted(Action action)
	{
		this._offerWallStarted = (Action)Delegate.Combine(this._offerWallStarted, action);
	}

	// Token: 0x06006BAC RID: 27564 RVA: 0x001FA658 File Offset: 0x001F8858
	public void UnRegisterOnOfferWallStarted(Action action)
	{
		this._offerWallStarted = (Action)Delegate.Remove(this._offerWallStarted, action);
	}

	// Token: 0x06006BAD RID: 27565 RVA: 0x001FA674 File Offset: 0x001F8874
	public void RegisterOnAdFinished(Action<bool> action)
	{
		this._videoAdFinished = (Action<bool>)Delegate.Combine(this._videoAdFinished, action);
	}

	// Token: 0x06006BAE RID: 27566 RVA: 0x001FA690 File Offset: 0x001F8890
	public void UnRegisterOnAdFinished(Action<bool> action)
	{
		this._videoAdFinished = (Action<bool>)Delegate.Remove(this._videoAdFinished, action);
	}

	// Token: 0x06006BAF RID: 27567 RVA: 0x001FA6AC File Offset: 0x001F88AC
	public void RegisterOnOfferWallFinished(Action<bool> action)
	{
		this._offerWallFinished = (Action<bool>)Delegate.Combine(this._offerWallFinished, action);
	}

	// Token: 0x06006BB0 RID: 27568 RVA: 0x001FA6C8 File Offset: 0x001F88C8
	public void UnRegisterOnOfferWallFinished(Action<bool> action)
	{
		this._offerWallFinished = (Action<bool>)Delegate.Remove(this._offerWallFinished, action);
	}

	// Token: 0x06006BB1 RID: 27569 RVA: 0x001FA6E4 File Offset: 0x001F88E4
	public void UpdateLiveReward()
	{
		UserState.Instance.GetVideoAdsUserState().UpdateLiveReward(TimeEx.GetTimeStampMidNightD());
	}

	// Token: 0x06006BB2 RID: 27570 RVA: 0x001FA6FC File Offset: 0x001F88FC
	public bool IsVideoAdRewardLivesAvaliable(int currentLives)
	{
		if (!base.IsEnabled())
		{
			return false;
		}
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (!UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdLivesRequired))
		{
			return false;
		}
		VideoAdsUserState videoAdsUserState = UserState.Instance.GetVideoAdsUserState();
		return videoAdsUserState.IsVideoAdRewardLivesAvaliable(currentLives, videoAdsData.MinLiveRequired, videoAdsData.DailyMaxLive, (double)videoAdsData.CooldownLive, TimeEx.GetTimeStampD());
	}

	// Token: 0x06006BB3 RID: 27571 RVA: 0x001FA76C File Offset: 0x001F896C
	public bool IsVideoGachaDoubleRewardAvaliable()
	{
		if (!base.IsEnabled())
		{
			return false;
		}
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		return UserState.Instance.MaxLevelCompleted >= videoAdsData.MinLevelIdLivesRequired;
	}

	// Token: 0x17000C30 RID: 3120
	// (get) Token: 0x06006BB4 RID: 27572 RVA: 0x001FA7A8 File Offset: 0x001F89A8
	public bool ShowVideoAdRewardAccesors
	{
		get
		{
			VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
			return UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdResourceRequired);
		}
	}

	// Token: 0x06006BB5 RID: 27573 RVA: 0x001FA7D8 File Offset: 0x001F89D8
	public bool IsVideoAdRewardResourceAvaliable()
	{
		return base.IsEnabled() && this.ShowVideoAdRewardAccesors && UserState.Instance.GetVideoAdsUserState().UpdateRewardResource(TimeEx.GetTimeStampD());
	}

	// Token: 0x06006BB6 RID: 27574 RVA: 0x001FA814 File Offset: 0x001F8A14
	public float VideoAdRewardResourceTimeLeft()
	{
		return UserState.Instance.GetVideoAdsUserState().VideoAdRewardResourceTimeLeft(TimeEx.GetTimeStampD());
	}

	// Token: 0x06006BB7 RID: 27575 RVA: 0x001FA82C File Offset: 0x001F8A2C
	protected override void AdStarted(Ad ad)
	{
		base.AdStarted(ad);
		AdFormat adFormat = ad.AdFormat;
		if (adFormat != AdFormat.OFFER_WALL)
		{
			if (adFormat == AdFormat.REWARDED_VIDEO)
			{
				this._rewardedVideoTS = TimeEx.GetTimeStampD();
				EventTrackerHelper.VideoAdShow(this._showSource);
				MasterAudio.PauseAllPlaylists();
				if (this._videoAdStarted != null)
				{
					this._videoAdStarted();
				}
			}
		}
		else if (this._offerWallStarted != null)
		{
			this._offerWallStarted();
		}
	}

	// Token: 0x06006BB8 RID: 27576 RVA: 0x001FA8AC File Offset: 0x001F8AAC
	protected override void AdFinished(AdResult result)
	{
		bool obj = false;
		base.AdFinished(result);
		AdFormat adFormat;
		if (result.Status == AdStatus.Error)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionVideoAd);
		}
		else
		{
			adFormat = result.AdFormat;
			if (adFormat != AdFormat.OFFER_WALL)
			{
				if (adFormat == AdFormat.REWARDED_VIDEO)
				{
					MasterAudio.ResumeAllPlaylists();
					if (base.RewardVideoFinished(result))
					{
						obj = true;
						ResourceData resourceData = null;
						switch (this._rewardSource)
						{
						case DLVideoAdManager.VideoAdSource.RewardLive:
							resourceData = UserState.Instance.GetVideoAdsUserState().WatchVideoForLiveReward(this._rewardedVideoTS);
							break;
						case DLVideoAdManager.VideoAdSource.RewardResource:
							resourceData = UserState.Instance.GetVideoAdsUserState().WatchVideoForRewardResource(this._rewardedVideoTS);
							break;
						}
						if (resourceData != null)
						{
							PopupVideoAdReward popupVideoAdReward = UIController.Instance.Push(POPUP_TYPE.VIDEO_AD_REWARD, true) as PopupVideoAdReward;
							if (popupVideoAdReward != null)
							{
								popupVideoAdReward.SetReward(this._rewardSource, resourceData);
							}
						}
					}
					this.ClearRewardSource();
				}
			}
		}
		adFormat = result.AdFormat;
		if (adFormat != AdFormat.OFFER_WALL)
		{
			if (adFormat == AdFormat.REWARDED_VIDEO)
			{
				if (this._videoAdFinished != null)
				{
					this._videoAdFinished(obj);
				}
			}
		}
		else if (this._offerWallFinished != null)
		{
			this._offerWallFinished(obj);
		}
	}

	// Token: 0x06006BB9 RID: 27577 RVA: 0x001FAA04 File Offset: 0x001F8C04
	public void ShowOfferWall(string source)
	{
		this._showSource = source;
		this.ShowWallOffer();
	}

	// Token: 0x06006BBA RID: 27578 RVA: 0x001FAA14 File Offset: 0x001F8C14
	public void ShowRewardedVideoResource(string source)
	{
		this._showSource = source;
		this.ShowRewardedVideo(DLVideoAdManager.VideoAdSource.RewardResource);
	}

	// Token: 0x06006BBB RID: 27579 RVA: 0x001FAA24 File Offset: 0x001F8C24
	public void ShowGachaDoubleRewardVideoResource(string source)
	{
		this._showSource = source;
		this.ShowRewardedVideo(DLVideoAdManager.VideoAdSource.GachaDoubleReward);
	}

	// Token: 0x06006BBC RID: 27580 RVA: 0x001FAA34 File Offset: 0x001F8C34
	public void ShowRewardedVideoLive(string source)
	{
		this._showSource = source;
		this.ShowRewardedVideo(DLVideoAdManager.VideoAdSource.RewardLive);
	}

	// Token: 0x06006BBD RID: 27581 RVA: 0x001FAA44 File Offset: 0x001F8C44
	private void ShowRewardedVideo(DLVideoAdManager.VideoAdSource videoAdSource)
	{
		this.SetVideoAdSource(videoAdSource);
		this.ShowRewardedVideo();
	}

	// Token: 0x06006BBE RID: 27582 RVA: 0x001FAA54 File Offset: 0x001F8C54
	public void UserStateLifeLost()
	{
		if (UserState.Instance.HasNoLives)
		{
			base.RequestRewardedVideo();
		}
	}

	// Token: 0x06006BBF RID: 27583 RVA: 0x001FAA6C File Offset: 0x001F8C6C
	private void SetVideoAdSource(DLVideoAdManager.VideoAdSource videoAdSource)
	{
		this._rewardSource = videoAdSource;
	}

	// Token: 0x06006BC0 RID: 27584 RVA: 0x001FAA78 File Offset: 0x001F8C78
	private void ClearRewardSource()
	{
		this.SetVideoAdSource(DLVideoAdManager.VideoAdSource.None);
	}

	// Token: 0x04005AC2 RID: 23234
	private double _rewardedVideoTS;

	// Token: 0x04005AC3 RID: 23235
	private DLVideoAdManager.VideoAdSource _rewardSource;

	// Token: 0x04005AC4 RID: 23236
	private string _showSource;

	// Token: 0x04005AC5 RID: 23237
	private Action _videoAdStarted;

	// Token: 0x04005AC6 RID: 23238
	private Action<bool> _videoAdFinished;

	// Token: 0x04005AC7 RID: 23239
	private Action _offerWallStarted;

	// Token: 0x04005AC8 RID: 23240
	private Action<bool> _offerWallFinished;

	// Token: 0x02000DC7 RID: 3527
	public enum VideoAdSource
	{
		// Token: 0x04005ACA RID: 23242
		None,
		// Token: 0x04005ACB RID: 23243
		RewardLive,
		// Token: 0x04005ACC RID: 23244
		RewardResource,
		// Token: 0x04005ACD RID: 23245
		GachaDoubleReward
	}
}
