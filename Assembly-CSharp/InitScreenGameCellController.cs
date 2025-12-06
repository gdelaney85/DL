using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AA1 RID: 2721
public class InitScreenGameCellController : CardAssetReferenceComponent
{
	// Token: 0x170008F5 RID: 2293
	// (get) Token: 0x0600505D RID: 20573 RVA: 0x0016EA6C File Offset: 0x0016CC6C
	// (set) Token: 0x0600505E RID: 20574 RVA: 0x0016EA74 File Offset: 0x0016CC74
	public int GameModeDataId { get; private set; }

	// Token: 0x0600505F RID: 20575 RVA: 0x0016EA80 File Offset: 0x0016CC80
	public void Init(GameModeUserState gameModeUserState, int gameModeDataId)
	{
		this.GameModeDataId = gameModeDataId;
		base.SetupCardTexture(GameData.Instance.GetGameMode(this.typeGame).Card, "card_coming_soon", true);
		if (gameModeUserState != null)
		{
			this.gameModeLocked = gameModeUserState.IsLocked;
			if (!gameModeUserState.StatusChanged)
			{
				this.gameModeLocked = gameModeUserState.IsLocked;
				this.facebookBlock = this.IsFacebookBlocked(this.gameModeLocked);
				if (this.gameModeLocked && !this.facebookBlock)
				{
					this.Card.color = Color.grey;
					this.title.color = this.Card.color;
					base.gameObject.GetComponent<UIButton>().onClick.Clear();
					base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
				}
			}
		}
		this._showFastTrack = (this.typeGame == GAMEMODE.MICRO_SERIES && GameData.Instance.GetGlobalMicroSeriesByKey("show_reset_time_in_card").AsBool && !this.gameModeLocked);
		if (this._showFastTrack)
		{
			this.SetFastTrackLabelsInfo(false);
		}
		this.FastTrackObject.SetActive(this._showFastTrack);
		this.FastTrackTimeObject.SetActive(this._showFastTrack);
		this.title.SetKey("tid_initScreen_title_" + this.typeGame, true);
		this.SetLabels();
	}

	// Token: 0x06005060 RID: 20576 RVA: 0x0016EBEC File Offset: 0x0016CDEC
	private bool IsFacebookBlocked(bool lockedMode)
	{
		GameData instance = GameData.Instance;
		bool flag = (this.typeGame == GAMEMODE.MULTIPLAYER && instance.GetViralityGlobalByKey("lock_multiplayer_by_facebook", "false").AsBool) || (this.typeGame == GAMEMODE.RANKING && instance.GetViralityGlobalByKey("lock_ranking_by_facebook", "false").AsBool);
		bool flag2 = flag && !ServiceLocator.Instance.HttpManager.FacebookIsConnected();
		this.unlocked.SetActive(!lockedMode && !flag2 && this.typeGame != GAMEMODE.FLASH_OFFER);
		this.locked.SetActive(lockedMode || flag2);
		this.locker.SetActive(lockedMode || flag2);
		if (!flag)
		{
			return false;
		}
		UIButton component = base.gameObject.GetComponent<UIButton>();
		if (!lockedMode)
		{
			this.Card.color = ((!flag2) ? Color.white : Color.grey);
			this.title.color = this.Card.color;
			component.onClick.Clear();
			component.onWaitClick.Clear();
			component.onClick.Add(new EventDelegate(new EventDelegate.Callback(base.gameObject.GetComponent<ScaleButton>().scaleButton)));
			component.onWaitClick.Add(new EventDelegate(new EventDelegate.Callback(this.Action)));
		}
		else
		{
			this.Card.color = Color.grey;
			this.title.color = this.Card.color;
			if (!flag2)
			{
				component.onClick.Clear();
				component.onWaitClick.Clear();
			}
		}
		return flag2;
	}

	// Token: 0x06005061 RID: 20577 RVA: 0x0016EDAC File Offset: 0x0016CFAC
	public void SetUnlock(GameModeUserState gameModeUserState)
	{
		bool flag = gameModeUserState != null && gameModeUserState.StatusChanged;
		this.gameModeLocked = (gameModeUserState != null && gameModeUserState.IsLocked);
		this.facebookBlock = this.IsFacebookBlocked(this.gameModeLocked);
		if ((!flag && this.facebookBlock) || this.gameModeLocked)
		{
			this.Card.color = new Color(0.5f, 0.5f, 0.5f);
			this.title.color = this.Card.color;
			this.SetLabels();
		}
		else if (flag)
		{
			this.Card.color = new Color(0.5f, 0.5f, 0.5f);
			this.title.color = this.Card.color;
			this.facebookBlock = this.IsFacebookBlocked(false);
			UIController.Instance.CheckPopupPriorities(new Action(this.UnlockAnimation));
		}
		else
		{
			this.SetLabels();
		}
	}

	// Token: 0x06005062 RID: 20578 RVA: 0x0016EEB8 File Offset: 0x0016D0B8
	private void UnlockAnimation()
	{
		base.StartCoroutine(this.UnlockGameModeAnimation());
	}

	// Token: 0x06005063 RID: 20579 RVA: 0x0016EEC8 File Offset: 0x0016D0C8
	private void SetFastTrackLabelsInfo(bool change = false)
	{
		this.actualScoreFastTrackLabel.SetKey("tid_high_score_score_card", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(UserState.Instance.MicroSeriesMaxCoinsPerSession)
		});
		if (change)
		{
			this.cardFlipper.Flip();
		}
		if (this._fastTrackLabelState == InitScreenGameCellController.fastTrackLabelState.INFO && !this._allWaypointsCleared)
		{
			this.getResourceAtFastTrackSprite.spriteName = UserState.Instance.GetNextWayPointSprite();
			this.getGemsAtFastTrackLabel.SetKey("tid_at_points", false, new string[]
			{
				PrototypeHelper.FormatValueWithPoints(UserState.Instance.GetCoinsToNextWaypoint())
			});
		}
		else
		{
			this.timeFastTrackLabel.SetKey("tid_time_left", false, new string[]
			{
				PrototypeHelper.FormatTimeHourMinSec((float)UserState.Instance.GetTimeToResetMicroSerie())
			});
		}
	}

	// Token: 0x06005064 RID: 20580 RVA: 0x0016EF94 File Offset: 0x0016D194
	private void ChangeFastTrackState()
	{
		this._fastTrackLabelState = ((this._fastTrackLabelState != InitScreenGameCellController.fastTrackLabelState.INFO) ? InitScreenGameCellController.fastTrackLabelState.INFO : InitScreenGameCellController.fastTrackLabelState.TIME);
		this.SetFastTrackLabelsInfo(true);
		this._timer = 0f;
	}

	// Token: 0x06005065 RID: 20581 RVA: 0x0016EFCC File Offset: 0x0016D1CC
	private void ChangeFastTrackToStateTo(InitScreenGameCellController.fastTrackLabelState newState)
	{
		this._fastTrackLabelState = newState;
	}

	// Token: 0x06005066 RID: 20582 RVA: 0x0016EFD8 File Offset: 0x0016D1D8
	private void Update()
	{
		if (this._showFastTrack)
		{
			if (UserState.Instance.GetTimeToResetMicroSerie() <= 0 && UserState.Instance.MicroSeriesMaxCoinsPerSession > 0)
			{
				UserState.Instance.RefreshMicroSerieData(false);
			}
			this._allWaypointsCleared = UserState.Instance.AllMicroLevelWaypointsAreCleared();
			if (!this._allWaypointsCleared)
			{
				if (UserState.Instance.GetTimeToResetMicroSerie() > 0)
				{
					this._timer += Time.deltaTime;
					if (this._timer >= this._timeChangeFastTrackInfo)
					{
						this.ChangeFastTrackState();
					}
					else
					{
						this.SetFastTrackLabelsInfo(false);
					}
				}
				else
				{
					this.cardFlipper.ForceShow(ShownObj.A);
					this.ChangeFastTrackToStateTo(InitScreenGameCellController.fastTrackLabelState.INFO);
					this.SetFastTrackLabelsInfo(false);
				}
			}
			else
			{
				this.cardFlipper.ForceShow(ShownObj.B);
				this.ChangeFastTrackToStateTo(InitScreenGameCellController.fastTrackLabelState.TIME);
				this.SetFastTrackLabelsInfo(false);
			}
		}
		else if (this.typeGame == GAMEMODE.FLASH_OFFER)
		{
			int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
			if (remainingTime != this.remOfferTime)
			{
				this.remOfferTime = remainingTime;
				if (remainingTime <= 0)
				{
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
				this.TimeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec((float)remainingTime), false);
			}
		}
		else if (this.typeGame == GAMEMODE.SHOP_OFFER_GEMS || this.typeGame == GAMEMODE.SHOP_OFFER_GOLD)
		{
			int remainingTime2 = GameData.Instance.ShopIAPManager.GetRemainingTime();
			if (remainingTime2 != this.remShopOfferTime)
			{
				this.remShopOfferTime = remainingTime2;
				if (remainingTime2 <= 0)
				{
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
				this.ShopOfferTime.SetText(PrototypeHelper.FormatTimeHourMinSec((float)remainingTime2), false);
			}
		}
	}

	// Token: 0x06005067 RID: 20583 RVA: 0x0016F184 File Offset: 0x0016D384
	private void UpdateFastTrackTimeLabel()
	{
		this.timeFastTrackLabel.SetKey("tid_time_left", false, new string[]
		{
			PrototypeHelper.FormatTimeHourMinSec((float)UserState.Instance.GetTimeToResetMicroSerie())
		});
	}

	// Token: 0x06005068 RID: 20584 RVA: 0x0016F1BC File Offset: 0x0016D3BC
	public void InitCommonCard(bool isComingSoon, GAMEMODE gameMode, int gameModeDataId)
	{
		this.typeGame = gameMode;
		this.GameModeDataId = gameModeDataId;
		base.SetupCardTexture(GameData.Instance.GetGameMode(gameMode).Card, "card_coming_soon", true);
		if (isComingSoon)
		{
			this.InitCommingSoon(gameMode);
		}
		else
		{
			this.InitCommonCard(gameMode);
		}
	}

	// Token: 0x06005069 RID: 20585 RVA: 0x0016F20C File Offset: 0x0016D40C
	private void InitCommingSoon(GAMEMODE gameMode)
	{
		this.FastTrackTimeObject.SetActive(false);
		this.FastTrackObject.SetActive(false);
		this.Card.color = Color.grey;
		this.title.color = this.Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		this.unlocked.SetActive(false);
		this.locked.SetActive(false);
		this.locker.SetActive(false);
		this.desc.gameObject.SetActive(false);
		this.comingSoonText.gameObject.SetActive(true);
		this.title.SetKey("tid_coming_soon", true);
		this.comingSoon.SetKey("tid_coming_soon", false);
		if (gameMode != GAMEMODE.NONE)
		{
			this.title.SetKey("tid_initScreen_title_" + this.typeGame, true);
		}
	}

	// Token: 0x0600506A RID: 20586 RVA: 0x0016F314 File Offset: 0x0016D514
	private void InitCommonCard(GAMEMODE gameMode)
	{
		this.FastTrackTimeObject.SetActive(false);
		this.FastTrackObject.SetActive(false);
		this.desc.gameObject.SetActive(false);
		this.SetupGenericCard(gameMode);
		this.title.SetKey("tid_initScreen_title_" + this.typeGame, true);
		this.comingSoonText.gameObject.SetActive(false);
		this.facebookBlock = this.IsFacebookBlocked(false);
		if (this.facebookBlock)
		{
			this.Card.color = Color.grey;
			this.title.color = this.Card.color;
			base.gameObject.GetComponent<UIButton>().onClick.Clear();
			base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		}
		this.SetLabels();
	}

	// Token: 0x0600506B RID: 20587 RVA: 0x0016F3F4 File Offset: 0x0016D5F4
	private void OnEnable()
	{
		this._isOfferWallActivated = GameData.Instance.IsOfferWallEnabled();
		if (this.typeGame == GAMEMODE.FLASH_OFFER || this.typeGame == GAMEMODE.SHOP_OFFER_GEMS || this.typeGame == GAMEMODE.SHOP_OFFER_GOLD)
		{
			this.InitCommonCard(this.typeGame);
		}
	}

	// Token: 0x0600506C RID: 20588 RVA: 0x0016F444 File Offset: 0x0016D644
	private void SetupGenericCard(GAMEMODE gameMode)
	{
		this.title.gameObject.SetActive(gameMode != GAMEMODE.FACEBOOK);
		this.FacebookCardText.gameObject.SetActive(gameMode == GAMEMODE.FACEBOOK);
		this.InviteObject.gameObject.SetActive(gameMode == GAMEMODE.INVITE);
		if (gameMode == GAMEMODE.FACEBOOK)
		{
			FacebookGift facebookGift = GameData.Instance.GetFacebookGift();
			if (facebookGift.isValid())
			{
				if (facebookGift.r1Name != null && facebookGift.r2Name != null)
				{
					this.FacebookRewardText.SetKey("tid_facebook_card_bottom_2", false, new string[]
					{
						facebookGift.skinName,
						facebookGift.r1Name,
						facebookGift.r2Name
					});
				}
				else
				{
					this.FacebookRewardText.SetKey("tid_facebook_card_bottom", false, new string[]
					{
						facebookGift.skinName,
						facebookGift.r1Name
					});
				}
			}
			else
			{
				this.FacebookRewardText.Clear();
			}
			this.LabelButton.SetKey("tid_popup_connect_facebook", true);
		}
		else if (gameMode == GAMEMODE.RANKING)
		{
			this.LabelButton.SetKey("tid_init_screen_card_open", true);
		}
		else if (gameMode == GAMEMODE.INVITE)
		{
			this.LabelButton.SetKey("tid_invite_card_button", true);
		}
		else if (gameMode == GAMEMODE.FLASH_OFFER)
		{
			this.OfferObject.SetActive(true);
			this.unlocked.SetActive(false);
			OfferData offer = GameData.Instance.OfferManager.Offer;
			IAPData iapdataByInternalId = GameData.Instance.GetIAPDataByInternalId(offer.IDPackOffered);
			this.remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
			this.AmountGems.SetText(iapdataByInternalId.Gems.ToString(), false);
			this.PercentText.SetKey("tid_offer_percent", false, new string[]
			{
				offer.DiscountNumber.ToString()
			});
			if (InAppPurchaseHelper.IAPLoaded())
			{
				this.PriceOffer.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(offer.OfferID), false);
				this.PriceCross.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iapdataByInternalId.IapId), false);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
			this.TimeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec((float)this.remOfferTime), false);
			this.OfferTexture.mainTexture = (Resources.Load("IAP/" + offer.OfferImageName) as Texture);
		}
		else if (gameMode == GAMEMODE.SHOP_OFFER_GEMS || gameMode == GAMEMODE.SHOP_OFFER_GOLD)
		{
			this.ShopOfferObject.SetActive(true);
			this.remShopOfferTime = GameData.Instance.ShopIAPManager.GetRemainingTime();
			this.ShopOfferTime.SetText(PrototypeHelper.FormatTimeHourMinSec((float)this.remShopOfferTime), false);
			this.LabelButton.SetKey("tid_shop_offer_card_button_label", true);
		}
		else if (gameMode == GAMEMODE.VIDEO_ADS)
		{
			this.VideoAdsCountdownLabel = ((!this._isOfferWallActivated) ? this.VideoAdsCountdownDown : this.VideoAdsCountdownTop);
			this.NoVideoAdsCountdownLabel = (this._isOfferWallActivated ? this.VideoAdsCountdownDown : this.VideoAdsCountdownTop);
			this.VideoAdsObject.SetActive(true);
			ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
			List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
			int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
			this.CreatedGifts.Clear();
			int num = 0;
			while (this.GridVideoAds.transform.childCount > 1)
			{
				if (this.GridVideoAds.transform.GetChild(num).gameObject != this.GiftVideoAdsPrefab)
				{
					GameObject gameObject = this.GridVideoAds.transform.GetChild(num).gameObject;
					gameObject.transform.SetParent(null);
					UnityEngine.Object.Destroy(gameObject);
				}
				else
				{
					num++;
				}
			}
			for (int i = 0; i < rewardResources.Count; i++)
			{
				GameObject gameObject2 = NGUITools.AddChild(this.GridVideoAds, this.GiftVideoAdsPrefab);
				this.CreatedGifts.Add(gameObject2);
				gameObject2.SetActive(true);
				gameObject2.GetComponent<VideoAdsGiftItemController>().Init(rewardResources[i], indexRewardResource > i, indexRewardResource == i);
			}
			int num2 = Mathf.Max(1, rewardResources.Count - 1);
			int num3 = this._maxSizeGrid / num2;
			UIGrid component = this.GridVideoAds.GetComponent<UIGrid>();
			component.cellWidth = (float)num3;
			component.Reposition();
			this.ChangeVideoAdContent(true);
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(new Action<bool>(this.UpdateGivenGiftsCallback));
			ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(new Action<bool>(this.UpdateGivenGiftsCallback));
		}
		else if (gameMode == GAMEMODE.PROGRESSIVE_INVITE && this.progressiveInviteItemControllers == null)
		{
			this.LabelButton.SetKey("tid_invite_reward_card_button", false);
			this.ProgressiveInviteContainer.SetActive(true);
			this.ProgressiveInviteContainer.GetComponentInChildren<UILabel>().SetKey("tid_invite_reward_card_subtitle", false);
			ProgressiveInviteCardItemController previous = null;
			this.progressiveInviteItemControllers = new List<ProgressiveInviteCardItemController>();
			for (int j = 0; j < this.progressiveInviteItemPlaceholders.Length; j++)
			{
				GameObject gameObject3 = NGUITools.AddChild(this.ProgressiveInviteContainer, this.ProgressiveInviteItemPrefab);
				gameObject3.transform.localPosition = this.progressiveInviteItemPlaceholders[j].localPosition;
				ProgressiveInviteCardItemController component2 = gameObject3.GetComponent<ProgressiveInviteCardItemController>();
				this.progressiveInviteItemControllers.Add(component2);
				component2.Init(GameData.Instance.ProgressiveInviteManager.Nodes[j], previous, null);
				previous = component2;
			}
		}
	}

	// Token: 0x0600506D RID: 20589 RVA: 0x0016F9D4 File Offset: 0x0016DBD4
	public void PlayProgressiveInviteClaimAnimation(int claimedNodeIndex, DLUtils.VoidDelegate onAnimationFinishedCallback)
	{
		ProgressiveInviteCardItemController progressiveInviteCardItemController = this.progressiveInviteItemControllers[claimedNodeIndex];
		base.StartCoroutine(progressiveInviteCardItemController.PlayClaimAnimation(delegate
		{
			int num = claimedNodeIndex + 1;
			if (num < this.progressiveInviteItemControllers.Count)
			{
				this.progressiveInviteItemControllers[num].EnableScaleRewardAnimation();
			}
			if (onAnimationFinishedCallback != null)
			{
				onAnimationFinishedCallback();
			}
		}));
	}

	// Token: 0x0600506E RID: 20590 RVA: 0x0016FA28 File Offset: 0x0016DC28
	protected override void DestroyReference()
	{
		base.DestroyReference();
		if (ServiceLocator.IsValid && this.typeGame == GAMEMODE.VIDEO_ADS)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(new Action<bool>(this.UpdateGivenGiftsCallback));
		}
	}

	// Token: 0x0600506F RID: 20591 RVA: 0x0016FA88 File Offset: 0x0016DC88
	private void ChangeVideoAdContent(bool setTime)
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		this.NotAvailableVideoAdsObject.SetActive(!this._isOfferWallActivated && !flag);
		this.VideoAdsCountdownLabel.gameObject.SetActive(false);
		this.NoVideoAdsCountdownLabel.gameObject.SetActive(false);
		if (this._isOfferWallActivated)
		{
			this.LabelButton.SetKey("tid_videoadcard_offerwall_button", true);
		}
		else if (flag)
		{
			this.LabelButton.SetKey("tid_init_screen_card_watch", true);
		}
		if (setTime)
		{
			this.SetTimeVideoAds();
		}
	}

	// Token: 0x06005070 RID: 20592 RVA: 0x0016FB28 File Offset: 0x0016DD28
	private void SetTimeVideoAds()
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		bool show = flag && UserState.Instance.GetVideoAdsUserState().IndexRewardResource != 0;
		int num = (int)ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft();
		if (num != this._remTime && flag)
		{
			this._remTime = num;
			this.ShowVideoAdTimerCountDown(num, show);
		}
		else if (num == 0 && flag && this.NotAvailableVideoAdsObject.activeSelf)
		{
			this.UpdateGivenGifts(false);
			this.ShowVideoAdTimerCountDown(num, show);
		}
		else if (num != this._remTime)
		{
			this._remTime = num;
			if (this._isOfferWallActivated)
			{
				this.ShowVideoAdTimerCountDown(num, true);
			}
			else
			{
				this.ShowVideoAdTimerCountDown(0, false);
				this.LabelButton.SetText(PrototypeHelper.FormatTimeHourMinSec((float)num), false);
			}
		}
	}

	// Token: 0x06005071 RID: 20593 RVA: 0x0016FC14 File Offset: 0x0016DE14
	private void ShowVideoAdTimerCountDown(int time = 0, bool show = false)
	{
		this.VideoAdsCountdownLabel.gameObject.SetActive(show);
		if (show)
		{
			this.VideoAdsCountdownLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)time), false);
		}
	}

	// Token: 0x06005072 RID: 20594 RVA: 0x0016FC4C File Offset: 0x0016DE4C
	private void UpdateGivenGiftsCallback(bool result)
	{
		this.UpdateGivenGifts(true);
		this.videoState = InitScreenGameCellController.StepVideo.None;
	}

	// Token: 0x06005073 RID: 20595 RVA: 0x0016FC5C File Offset: 0x0016DE5C
	private void UpdateGivenGifts(bool setTime = true)
	{
		ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
		int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
		for (int i = 0; i < this.CreatedGifts.Count; i++)
		{
			this.CreatedGifts[i].GetComponent<VideoAdsGiftItemController>().Init(rewardResources[i], indexRewardResource > i, indexRewardResource == i);
		}
		this.ChangeVideoAdContent(setTime);
	}

	// Token: 0x06005074 RID: 20596 RVA: 0x0016FCE4 File Offset: 0x0016DEE4
	private IEnumerator UnlockGameModeAnimation()
	{
		if (this.typeGame == GAMEMODE.MICRO_SERIES)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		yield return new WaitForSeconds(0.5f);
		float time = 1f;
		base.StartCoroutine(this.ChangeColorFromTo(this.Card, time, Color.grey, Color.white));
		base.StartCoroutine(this.ChangeColorFromTo(this.title, time, Color.grey, Color.white));
		base.StartCoroutine(this.ChangeColorFromTo(this.locker.GetComponent<UIWidget>(), time, Color.white, Color.clear));
		yield return new WaitForSeconds(0.5f);
		if (this.WhiteFlare != null)
		{
			this.WhiteFlare.Show(0.16f);
			yield return new WaitForSeconds(0.16f);
		}
		GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		particle.transform.parent = base.transform;
		particle.transform.ChangeLayerAndChildrens(base.gameObject.layer);
		particle.transform.localPosition = Vector3.zero;
		particle.transform.localScale = Vector3.one;
		particle.transform.localRotation = Quaternion.identity;
		yield return new WaitForSeconds(0.25f);
		this.unlocked.SetActive(true);
		this.locker.SetActive(false);
		if (this.typeGame == GAMEMODE.MICRO_SERIES)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		bool b = TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK, null);
		if (b)
		{
			PopUpEffectGameCenter pEGC = UnityEngine.Object.FindObjectOfType<PopUpEffectGameCenter>();
			if (pEGC)
			{
				pEGC.OnClose();
			}
			DLPopupCrossPromoController dpCPC = UnityEngine.Object.FindObjectOfType<DLPopupCrossPromoController>();
			if (dpCPC)
			{
				dpCPC.OnClose();
			}
		}
		yield break;
	}

	// Token: 0x06005075 RID: 20597 RVA: 0x0016FD00 File Offset: 0x0016DF00
	private IEnumerator ChangeColorFromTo(UIWidget uiWidget, float fadeTime, Color colorFrom, Color colorTo)
	{
		float fTimer = 0f;
		fTimer += Time.deltaTime;
		while (fTimer < fadeTime)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / fadeTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06005076 RID: 20598 RVA: 0x0016FD50 File Offset: 0x0016DF50
	public void Action()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		if (this.facebookBlock)
		{
			HttpConnectionManager.Instance.FacebookLogin(null, true, null, null);
		}
		else if (this.typeGame == GAMEMODE.VIDEO_ADS && this.videoState == InitScreenGameCellController.StepVideo.None)
		{
			if (this._isOfferWallActivated)
			{
				PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL, true);
				popupWatchVideoAdOrOfferWall.Source = "LobbyCard";
			}
			else if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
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
		}
		else if (this.typeGame == GAMEMODE.INVITE)
		{
			if (!ServiceLocator.Instance.HttpManager.FacebookIsConnected())
			{
				NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(new Action(this.OnSuccesInvite));
			}
			else
			{
				NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("LobbyCard", null);
			}
		}
		else if (this.typeGame == GAMEMODE.PROGRESSIVE_INVITE)
		{
			UIController.Instance.Push(POPUP_TYPE.PROGRESSIVE_INVITE, true);
		}
		else if (this.typeGame != GAMEMODE.VIDEO_ADS)
		{
			Transform finalHeartPosition = null;
			if (this.typeGame == GAMEMODE.MICRO_SERIES)
			{
				finalHeartPosition = NodemapScenesController.Instance.InitScreenUI.fastTrackWidget.transform;
			}
			NodemapScenesController.Instance.OpenMode(this.typeGame, finalHeartPosition);
		}
	}

	// Token: 0x06005077 RID: 20599 RVA: 0x0016FED4 File Offset: 0x0016E0D4
	private void OnSuccesInvite()
	{
		if (NodemapScenesController.Instance != null)
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("LobbyCard", null);
		}
	}

	// Token: 0x06005078 RID: 20600 RVA: 0x0016FF0C File Offset: 0x0016E10C
	private void SetLabels()
	{
		if (this.gameModeLocked)
		{
			CampaignPhaseData requiredEpisode = GameData.Instance.GetRequiredEpisode(this.typeGame);
			if (requiredEpisode != null)
			{
				this.desc.SetKey("tid_lobby_pass_episode", false, new string[]
				{
					requiredEpisode.Name
				});
			}
		}
		if (this.facebookBlock)
		{
			this.desc.gameObject.SetActive(true);
			this.desc.SetKey("tid_lock_facebook_card_button", false);
		}
	}

	// Token: 0x06005079 RID: 20601 RVA: 0x0016FF88 File Offset: 0x0016E188
	private void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		if (t.gameObject.GetComponent<BoxCollider>())
		{
			t.gameObject.GetComponent<BoxCollider>().enabled = enable;
		}
		foreach (object obj in t)
		{
			Transform t2 = (Transform)obj;
			this.updateColliders(enable, t2);
		}
	}

	// Token: 0x0600507A RID: 20602 RVA: 0x00170030 File Offset: 0x0016E230
	private void UnlockElement(bool enable)
	{
		this.loadingSprite.SetActive(!enable);
	}

	// Token: 0x0600507B RID: 20603 RVA: 0x00170044 File Offset: 0x0016E244
	private void ShowVideoAd()
	{
		this.videoState = InitScreenGameCellController.StepVideo.Playing;
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("LobbyCard");
		this.UnlockElement(true);
	}

	// Token: 0x0600507C RID: 20604 RVA: 0x00170074 File Offset: 0x0016E274
	private void ShowPrepareVideoAd()
	{
		this.videoState = InitScreenGameCellController.StepVideo.Loading;
		this.UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x0600507D RID: 20605 RVA: 0x001700BC File Offset: 0x0016E2BC
	private void LateUpdate()
	{
		if (this.typeGame == GAMEMODE.VIDEO_ADS)
		{
			this.SetTimeVideoAds();
		}
	}

	// Token: 0x0600507E RID: 20606 RVA: 0x001700D4 File Offset: 0x0016E2D4
	private void OnDrawGizmos()
	{
		for (int i = 0; i < this.progressiveInviteItemPlaceholders.Length; i++)
		{
			Transform transform = this.progressiveInviteItemPlaceholders[i];
			for (int j = 0; j < InitScreenGameCellController._gizmoPoints.Length; j++)
			{
				Debug.DrawLine(transform.TransformPoint(InitScreenGameCellController._gizmoPoints[j % InitScreenGameCellController._gizmoPoints.Length]), transform.TransformPoint(InitScreenGameCellController._gizmoPoints[(j + 1) % InitScreenGameCellController._gizmoPoints.Length]));
			}
		}
	}

	// Token: 0x04004046 RID: 16454
	public GAMEMODE typeGame;

	// Token: 0x04004047 RID: 16455
	public UILabel title;

	// Token: 0x04004048 RID: 16456
	public UILabel desc;

	// Token: 0x04004049 RID: 16457
	public UITexture comingSoonText;

	// Token: 0x0400404A RID: 16458
	public UILabel comingSoon;

	// Token: 0x0400404B RID: 16459
	public GameObject unlocked;

	// Token: 0x0400404C RID: 16460
	public GameObject locked;

	// Token: 0x0400404D RID: 16461
	public GameObject locker;

	// Token: 0x0400404E RID: 16462
	public UIFlare WhiteFlare;

	// Token: 0x0400404F RID: 16463
	public GameObject FacebookCardText;

	// Token: 0x04004050 RID: 16464
	public UILabel FacebookRewardText;

	// Token: 0x04004051 RID: 16465
	public UILabel LabelButton;

	// Token: 0x04004052 RID: 16466
	public GameObject FastTrackObject;

	// Token: 0x04004053 RID: 16467
	public GameObject FastTrackTimeObject;

	// Token: 0x04004054 RID: 16468
	public UISprite getResourceAtFastTrackSprite;

	// Token: 0x04004055 RID: 16469
	public CardFlipperController cardFlipper;

	// Token: 0x04004056 RID: 16470
	public UILabel getGemsAtFastTrackLabel;

	// Token: 0x04004057 RID: 16471
	public UILabel timeFastTrackLabel;

	// Token: 0x04004058 RID: 16472
	public UILabel actualScoreFastTrackLabel;

	// Token: 0x04004059 RID: 16473
	private bool gameModeLocked;

	// Token: 0x0400405A RID: 16474
	public GameObject OfferObject;

	// Token: 0x0400405B RID: 16475
	public UILabel AmountGems;

	// Token: 0x0400405C RID: 16476
	public UILabel PercentText;

	// Token: 0x0400405D RID: 16477
	public UILabel PriceOffer;

	// Token: 0x0400405E RID: 16478
	public UILabel PriceCross;

	// Token: 0x0400405F RID: 16479
	public UILabel TimeOffer;

	// Token: 0x04004060 RID: 16480
	public UITexture OfferTexture;

	// Token: 0x04004061 RID: 16481
	private int remOfferTime;

	// Token: 0x04004062 RID: 16482
	public GameObject ShopOfferObject;

	// Token: 0x04004063 RID: 16483
	public UILabel ShopOfferTime;

	// Token: 0x04004064 RID: 16484
	private int remShopOfferTime;

	// Token: 0x04004065 RID: 16485
	public GameObject VideoAdsObject;

	// Token: 0x04004066 RID: 16486
	public GameObject GridVideoAds;

	// Token: 0x04004067 RID: 16487
	public GameObject GiftVideoAdsPrefab;

	// Token: 0x04004068 RID: 16488
	public GameObject NotAvailableVideoAdsObject;

	// Token: 0x04004069 RID: 16489
	public UILabel VideoAdsCountdownTop;

	// Token: 0x0400406A RID: 16490
	public UILabel VideoAdsCountdownDown;

	// Token: 0x0400406B RID: 16491
	private List<GameObject> CreatedGifts = new List<GameObject>();

	// Token: 0x0400406C RID: 16492
	private int _maxSizeGrid = 200;

	// Token: 0x0400406D RID: 16493
	private UILabel VideoAdsCountdownLabel;

	// Token: 0x0400406E RID: 16494
	private UILabel NoVideoAdsCountdownLabel;

	// Token: 0x0400406F RID: 16495
	private bool _isOfferWallActivated;

	// Token: 0x04004070 RID: 16496
	public GameObject InviteObject;

	// Token: 0x04004071 RID: 16497
	public GameObject ProgressiveInviteContainer;

	// Token: 0x04004072 RID: 16498
	public GameObject ProgressiveInviteItemPrefab;

	// Token: 0x04004073 RID: 16499
	public Transform[] progressiveInviteItemPlaceholders;

	// Token: 0x04004074 RID: 16500
	private List<ProgressiveInviteCardItemController> progressiveInviteItemControllers;

	// Token: 0x04004075 RID: 16501
	private bool _showFastTrack;

	// Token: 0x04004076 RID: 16502
	private float _timeChangeFastTrackInfo = 5f;

	// Token: 0x04004077 RID: 16503
	private float _timer;

	// Token: 0x04004078 RID: 16504
	private bool _allWaypointsCleared;

	// Token: 0x04004079 RID: 16505
	private InitScreenGameCellController.fastTrackLabelState _fastTrackLabelState;

	// Token: 0x0400407A RID: 16506
	private bool facebookBlock;

	// Token: 0x0400407B RID: 16507
	private int _remTime = 1;

	// Token: 0x0400407C RID: 16508
	private InitScreenGameCellController.StepVideo videoState;

	// Token: 0x0400407D RID: 16509
	private static Vector3[] _gizmoPoints = new Vector3[]
	{
		new Vector3(-5f, -5f, 0f),
		new Vector3(5f, -5f, 0f),
		new Vector3(5f, 5f, 0f),
		new Vector3(-5f, 5f, 0f)
	};

	// Token: 0x02000AA2 RID: 2722
	private enum fastTrackLabelState
	{
		// Token: 0x04004080 RID: 16512
		INFO,
		// Token: 0x04004081 RID: 16513
		TIME
	}

	// Token: 0x02000AA3 RID: 2723
	private enum StepVideo
	{
		// Token: 0x04004083 RID: 16515
		None,
		// Token: 0x04004084 RID: 16516
		Loading,
		// Token: 0x04004085 RID: 16517
		Playing
	}
}
