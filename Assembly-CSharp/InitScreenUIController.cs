using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AA5 RID: 2725
public class InitScreenUIController : ScreenController
{
	// Token: 0x06005080 RID: 20608 RVA: 0x001701B4 File Offset: 0x0016E3B4
	private static bool IsCampaignPlayable(string id)
	{
		return GameData.Instance.GetCampaign(id).IsAvailable && !UserState.Instance.GetCampaignInCurrentGameMode(id).IsLocked;
	}

	// Token: 0x06005081 RID: 20609 RVA: 0x001701EC File Offset: 0x0016E3EC
	private void Awake()
	{
		this.cellTypePrefab = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.INITSCREEN_CELL_PREFAB, ResourcesFolderPathHelper.UI)) as GameObject);
		this.cellCampaignTypePrefab = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.INITSCREEN_CAMPAIGN_CELL_PREFAB, ResourcesFolderPathHelper.UI)) as GameObject);
		this.typeGameCellsParentGrid = this.typeGameCellsParent.GetComponent<UIGrid>();
		this.typeGameCellsParentPanel = this.typeGameCellsParent.parent.GetComponent<UIPanel>();
		this.typeGameCellsParentUICenterOnChild = this.typeGameCellsParent.GetComponent<UICenterOnChild>();
		this.typeGameCellsParentScrollView = this.typeGameCellsParent.parent.GetComponent<UIScrollView>();
		this.worldsCellsParentGrid = this.worldsCellsParent.GetComponent<UIGrid>();
		this.worldsCellsParentPanel = this.worldsCellsParent.parent.GetComponent<UIPanel>();
		this.worldsCellsParentUICenterOnChild = this.worldsCellsParent.GetComponent<UICenterOnChild>();
		this.worldsCellsParentScrollView = this.worldsCellsParent.parent.GetComponent<UIScrollView>();
	}

	// Token: 0x06005082 RID: 20610 RVA: 0x001702D4 File Offset: 0x0016E4D4
	private void OnEnable()
	{
		ServiceLocator.Instance.HttpManager.FacebookLinkAcceptedEvent += this.ReloadInitScreen;
		this.levelReached = UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
		this.firstLevelTutorial = GameData.Instance.GetGlobalByKey("first_level_tutorial", "0").AsInt;
	}

	// Token: 0x06005083 RID: 20611 RVA: 0x00170348 File Offset: 0x0016E548
	private void OnDisable()
	{
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.HttpManager.FacebookLinkAcceptedEvent -= this.ReloadInitScreen;
		}
	}

	// Token: 0x06005084 RID: 20612 RVA: 0x00170370 File Offset: 0x0016E570
	public void CancelDownload()
	{
		TextureReferenceController.Instance.RemoveCallbacks();
		NodemapScenesController.Instance.ShowLoading(false);
	}

	// Token: 0x06005085 RID: 20613 RVA: 0x00170388 File Offset: 0x0016E588
	private InitScreenGameCellController CreateCard(GAMEMODE mode, string cardName = "")
	{
		GameObject gameObject = NGUITools.AddChild(this.typeGameCellsParent.gameObject, this.cellTypePrefab);
		cardName = ((!string.IsNullOrEmpty(cardName)) ? cardName : mode.ToString());
		gameObject.name = "TypeGameCell_" + cardName;
		gameObject.SetActive(true);
		return gameObject.GetComponent<InitScreenGameCellController>();
	}

	// Token: 0x06005086 RID: 20614 RVA: 0x001703E8 File Offset: 0x0016E5E8
	private InitScreenCampaignCellController CreateCampaignCard()
	{
		GameObject gameObject = NGUITools.AddChild(this.typeGameCellsParent.gameObject, this.cellCampaignTypePrefab);
		gameObject.name = "TypeGameCell_1";
		gameObject.SetActive(true);
		return gameObject.GetComponent<InitScreenCampaignCellController>();
	}

	// Token: 0x06005087 RID: 20615 RVA: 0x00170424 File Offset: 0x0016E624
	private static void ThrowTutorialFirstSession()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FIRST_SESSION, null);
	}

	// Token: 0x06005088 RID: 20616 RVA: 0x00170434 File Offset: 0x0016E634
	private static void ThrowTutorialFastTrack()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK, null);
	}

	// Token: 0x06005089 RID: 20617 RVA: 0x00170448 File Offset: 0x0016E648
	private static void ThrowTutorialUnlockPremiumEpisode()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE, null);
	}

	// Token: 0x0600508A RID: 20618 RVA: 0x0017045C File Offset: 0x0016E65C
	private static bool IsFirstSessionTutorial()
	{
		return UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
	}

	// Token: 0x0600508B RID: 20619 RVA: 0x00170484 File Offset: 0x0016E684
	private static bool IsUnlockPremiumEpisodeTutorialAvailable()
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE);
		return UserState.Instance.IsAnyEpisodeReadyToBuy() && tutorialConfigData != null && UserState.Instance.ExistTutorial(tutorialConfigData.IdRootTutorial);
	}

	// Token: 0x0600508C RID: 20620 RVA: 0x001704C8 File Offset: 0x0016E6C8
	public void ReloadInitScreen()
	{
		base.StartCoroutine(this.WaitAndReload());
	}

	// Token: 0x0600508D RID: 20621 RVA: 0x001704D8 File Offset: 0x0016E6D8
	private IEnumerator WaitAndReload()
	{
		yield return null;
		bool throwFastTrackTutorial;
		bool throwFastTrackUnlockingCard;
		InitScreenUIController.CenterEffect centerEffect = this.CheckTypeGameCells(out throwFastTrackTutorial, out throwFastTrackUnlockingCard);
		if (!throwFastTrackTutorial && !throwFastTrackUnlockingCard)
		{
			this.PrepareCenterOnChildAnimation(centerEffect);
		}
		yield break;
	}

	// Token: 0x0600508E RID: 20622 RVA: 0x001704F4 File Offset: 0x0016E6F4
	private InitScreenUIController.CenterEffect CreateCellsGameType(out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		if (this.typecellList.Count != 0)
		{
			return null;
		}
		InitScreenUIController.CenterEffect result = null;
		base.transform.GetComponentInChildren<UIWidget>().ResetAndUpdateAnchors();
		this.typeGameCellsParentPanel.ResetAndUpdateAnchors();
		this.typeGameCellsParentScrollView.ResetPosition();
		List<GameModeData> gameModes = GameData.Instance.GetGameModes();
		gameModes.Sort((GameModeData c1, GameModeData c2) => c1.OrderInLobby.CompareTo(c2.OrderInLobby));
		for (int i = 0; i < gameModes.Count; i++)
		{
			if (gameModes[i].ShowInLobby)
			{
				GameModeUserState gameModeUserState = UserState.Instance.GetGameModeUserState(gameModes[i].Type);
				if (gameModes[i].ShowInLobby)
				{
					GameObject gameObject;
					if (gameModes[i].Type == GAMEMODE.EPISODE && !NodeMapHelper.IsFirstSessionEpisodes())
					{
						InitScreenCampaignCellController initScreenCampaignCellController = this.CreateCampaignCard();
						initScreenCampaignCellController.Init(gameModes[i].Id);
						gameObject = initScreenCampaignCellController.gameObject;
					}
					else
					{
						InitScreenGameCellController initScreenGameCellController = this.CreateCard(gameModes[i].Type, gameModes[i].Id.ToString());
						if (gameModeUserState == null || (gameModeUserState != null && gameModes[i].ComingSoon))
						{
							initScreenGameCellController.InitCommonCard(gameModes[i].ComingSoon, gameModes[i].Type, gameModes[i].Id);
						}
						else if (gameModes[i].Type != GAMEMODE.NONE)
						{
							initScreenGameCellController.typeGame = gameModes[i].Type;
							initScreenGameCellController.Init(gameModeUserState, gameModes[i].Id);
							UIButton componentInChildren = initScreenGameCellController.Card.transform.GetComponentInChildren<UIButton>();
							if (componentInChildren != null)
							{
								componentInChildren.name = "Button - Enter_" + gameModes[i].Id;
							}
						}
						initScreenGameCellController.SetUnlock(gameModeUserState);
						gameObject = initScreenGameCellController.gameObject;
					}
					this.typecellList.Add(gameObject);
					bool flag;
					bool flag2;
					this.CheckTypeGameCell(gameObject, gameModes[i].Type, gameModeUserState, ref result, out flag, out flag2);
					throwFastTrackTutorial = (throwFastTrackTutorial || flag);
					throwFastTrackUnlockingCard = (throwFastTrackUnlockingCard || flag2);
				}
			}
		}
		this.typeGameCellsParentGrid.hideInactive = true;
		this.typeGameCellsParentGrid.Reposition();
		this.typeGameCellsParentScrollView.ResetPosition();
		return result;
	}

	// Token: 0x0600508F RID: 20623 RVA: 0x00170768 File Offset: 0x0016E968
	private InitScreenUIController.CenterEffect CheckTypeGameCells(out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		InitScreenUIController.CenterEffect result = null;
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		this.typeGameCellsParentScrollView.ResetPosition();
		List<GameModeData> gameModes = GameData.Instance.GetGameModes();
		for (int i = 0; i < this.typecellList.Count; i++)
		{
			GameModeData gameModeData = null;
			InitScreenGameCellController component = this.typecellList[i].GetComponent<InitScreenGameCellController>();
			if (component != null)
			{
				GameObject gameObject = component.gameObject;
				GAMEMODE typeGame = component.typeGame;
				GameModeUserState gameModeUserState = UserState.Instance.GetGameModeUserState(component.typeGame);
				for (int j = 0; j < gameModes.Count; j++)
				{
					if (component.GameModeDataId == gameModes[j].Id)
					{
						gameModeData = gameModes[j];
						break;
					}
				}
				if (gameModeUserState == null || (gameModeUserState != null && gameModeData.ComingSoon))
				{
					component.InitCommonCard(gameModeData.ComingSoon, component.typeGame, gameModeData.Id);
				}
				else if (component.typeGame != GAMEMODE.NONE)
				{
					component.Init(gameModeUserState, gameModeData.Id);
				}
				component.SetUnlock(gameModeUserState);
				bool flag;
				bool flag2;
				this.CheckTypeGameCell(gameObject, typeGame, gameModeUserState, ref result, out flag, out flag2);
				throwFastTrackTutorial = (throwFastTrackTutorial || flag);
				throwFastTrackUnlockingCard = (throwFastTrackUnlockingCard || flag2);
			}
			else
			{
				InitScreenCampaignCellController component2 = this.typecellList[i].GetComponent<InitScreenCampaignCellController>();
				GameObject gameObject = component2.gameObject;
				for (int k = 0; k < gameModes.Count; k++)
				{
					if (component2.GameModeDataId == gameModes[k].Id)
					{
						gameModeData = gameModes[k];
						break;
					}
				}
				component2.Init(gameModeData.Id);
			}
		}
		this.typeGameCellsParentGrid.hideInactive = true;
		this.typeGameCellsParentGrid.Reposition();
		this.typeGameCellsParentScrollView.ResetPosition();
		return result;
	}

	// Token: 0x06005090 RID: 20624 RVA: 0x00170958 File Offset: 0x0016EB58
	private void CheckTypeGameCell(GameObject card, GAMEMODE mode, GameModeUserState gameModeUserState, ref InitScreenUIController.CenterEffect centerEffect, out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		card.SetActive(true);
		if (InitScreenUIController.IsFirstSessionTutorial() && this.levelReached == this.firstLevelTutorial && mode == GAMEMODE.MICRO_SERIES)
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.CROSS_PROMO && !ServiceLocator.Instance.CrossPromotion.ShowCrossPromo())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.FLASH_OFFER && (!GameData.Instance.OfferManager.CanBeBought || !GameData.Instance.OfferManager.Offer.ShowOfferLobby || GameData.Instance.IsShopOfferActive()))
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.SHOP_OFFER_GEMS && !GameData.Instance.IsGemsIAPOfferActive())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.SHOP_OFFER_GOLD && !GameData.Instance.IsGoldIAPOfferActive())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.VIDEO_ADS && (!GameData.Instance.GetVideoAdsData().Enable || !GameData.Instance.GetVideoAdsData().ShowAtLobby || !ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors))
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.FACEBOOK || mode == GAMEMODE.INVITE)
		{
			GlobalData globalByKey = GameData.Instance.GetGlobalByKey("show_facebook_gift", "0");
			if (globalByKey != null && (!globalByKey.AsBool || (globalByKey.AsBool && (UserState.Instance.GivenFacebookGift || HttpConnectionManager.Instance.FacebookIsConnected()))))
			{
				if (mode == GAMEMODE.FACEBOOK)
				{
					card.SetActive(false);
				}
				else if (!GameData.Instance.GetViralityGlobalByKey("enable_gift_for_invited_player", "false").AsBool)
				{
					card.SetActive(false);
				}
			}
			else if (mode == GAMEMODE.INVITE)
			{
				card.SetActive(false);
			}
		}
		else
		{
			card.SetActive(true);
		}
		if (!ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled && (mode == GAMEMODE.FACEBOOK || mode == GAMEMODE.INVITE || mode == GAMEMODE.PROGRESSIVE_INVITE))
		{
			card.SetActive(false);
		}
		if (mode == GAMEMODE.MICRO_SERIES && gameModeUserState.IsUnlocked)
		{
			UserState.Instance.RefreshMicroSerieData(false);
			this.fastTrackWidget = card.GetComponent<UIWidget>();
			if (UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial))
			{
				if (!gameModeUserState.StatusChanged)
				{
					throwFastTrackTutorial = true;
				}
				else
				{
					throwFastTrackUnlockingCard = true;
				}
			}
		}
		else if (mode == GAMEMODE.MULTIPLAYER)
		{
			mode = GAMEMODE.MULTIPLAYER;
		}
		if (centerEffect == null && gameModeUserState != null && gameModeUserState.StatusChanged && mode != GAMEMODE.MICRO_SERIES)
		{
			centerEffect = new InitScreenUIController.CenterEffect();
			centerEffect.target = card;
		}
		if (centerEffect == null && mode == GAMEMODE.PROGRESSIVE_INVITE && GameData.Instance.ProgressiveInviteManager.PendingToClaimCardNodes)
		{
			UIController.Instance.ShowTopBlockScreen();
			UIController.Instance.LockBackButton();
			centerEffect = new InitScreenUIController.CenterEffect();
			centerEffect.target = card;
			centerEffect.onFinishCallback = delegate()
			{
				this.AnimateProgressiveInviteCard(card.GetComponent<InitScreenGameCellController>());
			};
		}
	}

	// Token: 0x06005091 RID: 20625 RVA: 0x00170D08 File Offset: 0x0016EF08
	private void LoadTypeCells()
	{
		bool flag = false;
		bool flag2 = false;
		InitScreenUIController.CenterEffect centerEffect;
		if (this.typecellList.Count == 0)
		{
			centerEffect = this.CreateCellsGameType(out flag, out flag2);
		}
		else
		{
			centerEffect = this.CheckTypeGameCells(out flag, out flag2);
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectModeGame);
		this.typeGameCellsParentScrollView.ResetPosition();
		this.typeGameCellsParentGrid.Reposition();
		this.typeGameCellsParentScrollView.ResetPosition();
		if (InitScreenUIController.IsFirstSessionTutorial())
		{
			if (this.state != InitScreenUIController.AnimationState.END)
			{
				this.state = InitScreenUIController.AnimationState.END;
			}
			this.gameTypeContent.transform.localPosition = new Vector3(0f, this.gameTypeContent.transform.localPosition.y, 0f);
			InitScreenUIController.ThrowTutorialFirstSession();
		}
		else if (flag && UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial))
		{
			if (this.state != InitScreenUIController.AnimationState.END)
			{
				this.state = InitScreenUIController.AnimationState.END;
			}
			this.gameTypeContent.transform.localPosition = new Vector3(0f, this.gameTypeContent.transform.localPosition.y, 0f);
			UIController.Instance.CheckPopupPriorities(new Action(InitScreenUIController.ThrowTutorialFastTrack));
		}
		else if (!InitScreenUIController.IsFirstSessionTutorial() && !flag && !flag2)
		{
			this.PrepareCenterOnChildAnimation(centerEffect);
		}
		else
		{
			this.SetScrollMove(this.gameTypeContent);
		}
		UserState.Instance.ProcessGameModesStatus();
	}

	// Token: 0x06005092 RID: 20626 RVA: 0x00170EA0 File Offset: 0x0016F0A0
	private void PrepareCenterOnChildAnimation(InitScreenUIController.CenterEffect centerEffect)
	{
		if (centerEffect != null && centerEffect.target != null)
		{
			this.state = InitScreenUIController.AnimationState.END;
			this.gameTypeContent.transform.localPosition = new Vector3(0f, this.gameTypeContent.transform.localPosition.y, 0f);
			this.typeGameCellsParentUICenterOnChild.onFinished = centerEffect.onFinishCallback;
			this.typeGameCellsParentUICenterOnChild.CenterOnDragonLandMenu(centerEffect.target.transform, false);
		}
		else
		{
			this.SetScrollMove(this.gameTypeContent);
		}
	}

	// Token: 0x06005093 RID: 20627 RVA: 0x00170F3C File Offset: 0x0016F13C
	public void SetContentGivenType(TYPE_UI_SCREEN atype)
	{
		this.gameTypeContent.SetActive(atype == TYPE_UI_SCREEN.LOBBY);
		this.selectWorldContent.SetActive(atype == TYPE_UI_SCREEN.EPISODE);
		this.modeLabel.gameObject.SetActive(atype == TYPE_UI_SCREEN.EPISODE);
		if (atype == TYPE_UI_SCREEN.LOBBY)
		{
			this.LoadTypeCells();
		}
		else
		{
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			if (currentCampaign != null)
			{
				TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image), null, null);
			}
			if (atype == TYPE_UI_SCREEN.EPISODE)
			{
				this.modeLabel.SetKey("tid_initScreen_title_" + GameData.Instance.GameMode.ToString().ToUpper(), true);
				if (this.state != InitScreenUIController.AnimationState.END)
				{
					this.state = InitScreenUIController.AnimationState.END;
					this.worldsCellsParent.parent.parent.localPosition = new Vector3(0f, this.worldsCellsParent.parent.parent.localPosition.y, 0f);
				}
				this.CheckEpisodeCards();
			}
			this.worldsCellsParentScrollView.RestrictWithinBounds(false);
		}
	}

	// Token: 0x06005094 RID: 20628 RVA: 0x00171058 File Offset: 0x0016F258
	private void CheckEpisodeCards()
	{
		if (this.cellList.Count == 0)
		{
			this.CreateEpisodeCards();
		}
		this.worldsCellsParentScrollView.ResetPosition();
		GameObject gameObject = null;
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("center_last_episode", "0");
		bool flag = globalByKey.Value.ToBool();
		for (int i = 0; i < this.cellList.Count; i++)
		{
			InitScreenWorldCellController component = this.cellList[i].GetComponent<InitScreenWorldCellController>();
			CampaignPhaseUserState campaign = UserState.Instance.GetCampaign(GAMEMODE.EPISODE, component.IdCampaing);
			component.SetUnlock(campaign);
			bool flag2 = GameData.Instance.GetEpisodeLevelFromID(UserState.Instance.MaxLevelReached).Key > 2 && component.IdCampaing == UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE) && flag;
			if (gameObject == null && campaign != null && (campaign.StatusChanged || flag2))
			{
				gameObject = component.gameObject;
			}
		}
		this.worldsCellsParentGrid.Reposition();
		this.worldsCellsParentScrollView.ResetPosition();
		if (gameObject != null)
		{
			this.worldsCellsParentUICenterOnChild.CenterOnDragonLandMenu(gameObject.transform, false);
		}
		else
		{
			this.SetScrollMove(this.selectWorldContent);
		}
		if (InitScreenUIController.IsUnlockPremiumEpisodeTutorialAvailable())
		{
			InitScreenUIController.ThrowTutorialUnlockPremiumEpisode();
		}
		UserState.Instance.ProcessCampaignsStatus();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectEpisodeCampaign);
	}

	// Token: 0x06005095 RID: 20629 RVA: 0x001711DC File Offset: 0x0016F3DC
	private void ChangeCard(Transform newCard, Transform oldCard)
	{
		InitScreenWorldCellController card = oldCard.GetComponent<InitScreenWorldCellController>();
		card.Card.color = Color.grey;
		card.title.color = Color.grey;
		UIController.Instance.ShowTopBlockScreen();
		this.worldsCellsParentUICenterOnChild.onFinished = delegate()
		{
			this.StartCoroutine(this.UnlockPremiumCard(card, newCard));
		};
		this.worldsCellsParentUICenterOnChild.CenterOnDragonLandMenu(oldCard, false);
	}

	// Token: 0x06005096 RID: 20630 RVA: 0x00171264 File Offset: 0x0016F464
	private IEnumerator UnlockPremiumCard(InitScreenWorldCellController oldCard, Transform newCard)
	{
		UICenterOnChild worldsCellParent = this.worldsCellsParentUICenterOnChild;
		worldsCellParent.onFinished = null;
		float time = 1f;
		this._changeColorCard = base.StartCoroutine(oldCard.ChangeColorFromTo(oldCard.Card, time, Color.grey, Color.white));
		this._changeColorTitle = base.StartCoroutine(oldCard.ChangeColorFromTo(oldCard.title, time, Color.grey, Color.white));
		yield return new WaitForSeconds(0.25f);
		if (oldCard.WhiteFlare != null)
		{
			oldCard.WhiteFlare.Show(0.16f);
			yield return new WaitForSeconds(0.08f);
		}
		GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		particle.transform.parent = oldCard.transform;
		particle.transform.ChangeLayerAndChildrens(oldCard.gameObject.layer);
		particle.transform.localPosition = Vector3.zero;
		particle.transform.localScale = Vector3.one;
		particle.transform.localRotation = Quaternion.identity;
		particle.transform.parent = oldCard.transform.parent;
		if (this._changeColorCard != null)
		{
			base.StopCoroutine(this._changeColorCard);
		}
		this._changeColorCard = null;
		if (this._changeColorTitle != null)
		{
			base.StopCoroutine(this._changeColorTitle);
		}
		this._changeColorTitle = null;
		this.SwapCards(newCard, oldCard.transform);
		yield return new WaitForSeconds(0.16f);
		GameObject panel = new GameObject();
		panel.AddComponent<UIPanel>().depth = 100;
		panel.transform.SetParent(this.modeLabel.transform);
		panel.transform.localPosition = Vector3.zero;
		panel.transform.localScale = Vector3.one;
		panel.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		GameObject particleConfettiExp = UnityEngine.Object.Instantiate(Resources.Load("PFX_Confetti_Premium"), Vector3.zero, Quaternion.identity) as GameObject;
		particleConfettiExp.transform.ChangeLayerAndChildrens(panel.gameObject.layer);
		UnityEngine.Object.Destroy(particleConfettiExp, 3f);
		UnityEngine.Object.Destroy(panel, 3.1f);
		yield break;
	}

	// Token: 0x06005097 RID: 20631 RVA: 0x0017129C File Offset: 0x0016F49C
	private void SwapCards(Transform newCard, Transform oldCard)
	{
		int num = 0;
		for (int i = 0; i < this.worldsCellsParent.childCount; i++)
		{
			if (this.worldsCellsParent.GetChild(i) == oldCard)
			{
				break;
			}
			num++;
		}
		for (int j = 0; j < this.cellList.Count; j++)
		{
			if (this.cellList[j].gameObject == oldCard.gameObject)
			{
				this.cellList[j] = newCard.gameObject;
			}
		}
		newCard.gameObject.SetActive(true);
		newCard.SetParent(this.worldsCellsParent);
		newCard.SetSiblingIndex(num);
		newCard.transform.localPosition = oldCard.localPosition;
		newCard.transform.localScale = Vector3.one;
		oldCard.GetComponent<CardAssetReferenceComponent>().OverrideUnloadTexture(true);
		UnityEngine.Object.DestroyObject(oldCard.gameObject);
		iTween.PunchScale(newCard.gameObject, iTween.Hash(new object[]
		{
			"amount",
			new Vector3(-0.3f, -0.3f, 0f),
			"time",
			1f,
			"ignoretimescale",
			true
		}));
		iTween.ShakeRotation(newCard.gameObject, iTween.Hash(new object[]
		{
			"amount",
			Vector3.forward * 5f,
			"time",
			0.5f,
			"ignoretimescale",
			true,
			"delay",
			0.05f
		}));
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x06005098 RID: 20632 RVA: 0x00171468 File Offset: 0x0016F668
	private void CreateEpisodeCards()
	{
		if (this.cellList.Count != 0)
		{
			return;
		}
		List<string> list = new List<string>(GameData.Instance.Episodes.Keys);
		this.worldsCellsParentPanel.ResetAndUpdateAnchors();
		this.worldsCellsParentScrollView.ResetPosition();
		for (int i = 0; i < list.Count; i++)
		{
			CampaignPhaseUserState campaign = UserState.Instance.GetCampaign(GAMEMODE.EPISODE, list[i]);
			CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, list[i]);
			if (campaign2.IsVisbleEpisode)
			{
				GameObject prefab;
				if (NodeMapHelper.IsPremiumEpisodeLock(list[i], campaign))
				{
					prefab = this.cellWorldPrefabPremium;
				}
				else
				{
					prefab = this.cellWorldPrefab;
				}
				GameObject gameObject = NGUITools.AddChild(this.worldsCellsParent.gameObject, prefab);
				gameObject.name = "EpisodeCell_" + i;
				gameObject.SetActive(true);
				InitScreenWorldCellController component = gameObject.GetComponent<InitScreenWorldCellController>();
				component.Init(GAMEMODE.EPISODE, list[i], campaign, new InitScreenUIController.SwapCard(this.ChangeCard), this.cellWorldPrefab);
				GameObject unlocked = component.unlocked;
				if (unlocked != null)
				{
					unlocked.name = "Button - Enter_" + i;
				}
				this.cellList.Add(gameObject);
			}
		}
		this.worldsCellsParentGrid.hideInactive = true;
		this.worldsCellsParentGrid.Reposition();
		this.worldsCellsParentScrollView.ResetPosition();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectEpisodeCampaign);
	}

	// Token: 0x06005099 RID: 20633 RVA: 0x001715F8 File Offset: 0x0016F7F8
	private void AnimateProgressiveInviteCard(InitScreenGameCellController card)
	{
		InitScreenGameCellController component = card.gameObject.GetComponent<InitScreenGameCellController>();
		component.PlayProgressiveInviteClaimAnimation(GameData.Instance.ProgressiveInviteManager.ClaimedFriends, new DLUtils.VoidDelegate(this.OnAnimateProgressiveInivteCardFinished));
	}

	// Token: 0x0600509A RID: 20634 RVA: 0x00171634 File Offset: 0x0016F834
	private void OnAnimateProgressiveInivteCardFinished()
	{
		ProgressiveInviteManager progressiveInviteManager = GameData.Instance.ProgressiveInviteManager;
		ProgressiveInviteManager.Node currentNode = progressiveInviteManager.CurrentNode;
		progressiveInviteManager.PendingToClaimCardNodes = false;
		progressiveInviteManager.ClaimFriend();
		if (currentNode.isDragon || currentNode.isSkin)
		{
			NodemapScenesController.Instance.ShopFullScreenUI.SetDirty();
		}
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x0600509B RID: 20635 RVA: 0x0017169C File Offset: 0x0016F89C
	private void SetScrollMove(GameObject obj)
	{
		this._destPos = new Vector3(0f, obj.transform.localPosition.y, 0f);
		this.state = InitScreenUIController.AnimationState.WAIT;
		obj.transform.localPosition = this._destPos + new Vector3(this._amountMove, 0f, 0f);
		this._startTime = Time.time;
		this._startScrollTime = this._startTime + this._delayTime;
	}

	// Token: 0x0600509C RID: 20636 RVA: 0x00171724 File Offset: 0x0016F924
	private void Update()
	{
		if (this.state != InitScreenUIController.AnimationState.END)
		{
			GameObject gameObject = (NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY) ? this.worldsCellsParent.parent.parent.gameObject : this.typeGameCellsParent.parent.parent.gameObject;
			if (this.state == InitScreenUIController.AnimationState.INIT)
			{
				gameObject.transform.localPosition += new Vector3(this._amountMove, 0f, 0f);
				this.state = InitScreenUIController.AnimationState.END;
			}
			else if (this.state == InitScreenUIController.AnimationState.WAIT)
			{
				gameObject.transform.localPosition = this._destPos + new Vector3(this._amountMove, 0f, 0f);
				if (Time.time >= this._startTime + this._delayTime)
				{
					this.state = InitScreenUIController.AnimationState.DURING;
				}
			}
			else if (this.state == InitScreenUIController.AnimationState.DURING)
			{
				float x = Mathf.Lerp(this._amountMove, 0f, (Time.time - this._startScrollTime) / this._timeScroll);
				gameObject.transform.localPosition = new Vector3(x, this._destPos.y, 0f);
				if (Time.time >= this._startScrollTime + this._timeScroll)
				{
					gameObject.transform.localPosition = new Vector3(0f, this._destPos.y, 0f);
					this.state = InitScreenUIController.AnimationState.END;
				}
			}
		}
	}

	// Token: 0x0600509D RID: 20637 RVA: 0x001718A8 File Offset: 0x0016FAA8
	public override void OnBack()
	{
		NodemapScenesController.Instance.OnBack(null);
	}

	// Token: 0x04004093 RID: 16531
	private const float kPunchScale = -0.3f;

	// Token: 0x04004094 RID: 16532
	private const float kRotation = 5f;

	// Token: 0x04004095 RID: 16533
	private const string CARD_NAME_PREFIX = "TypeGameCell_";

	// Token: 0x04004096 RID: 16534
	private const string CAMPAIGN_CARD_NAME = "TypeGameCell_1";

	// Token: 0x04004097 RID: 16535
	private const string TUTORIAL_FIRST_SESSION = "first_session_tutorial";

	// Token: 0x04004098 RID: 16536
	private const string TUTORIAL_FIRST_LEVEL = "first_level_tutorial";

	// Token: 0x04004099 RID: 16537
	private const string BUTTON_ENTER_PREFIX = "Button - Enter_";

	// Token: 0x0400409A RID: 16538
	private const string FACEBOOK_GIFT_KEY = "show_facebook_gift";

	// Token: 0x0400409B RID: 16539
	private const string FACEBOOK_ENABLE_GIFT_KEY = "enable_gift_for_invited_player";

	// Token: 0x0400409C RID: 16540
	private const string FACEBOOK_ENABLE_GIFT_KEY_FALSE_PARAM = "false";

	// Token: 0x0400409D RID: 16541
	public Transform typeGameCellsParent;

	// Token: 0x0400409E RID: 16542
	public GameObject gameTypeContent;

	// Token: 0x0400409F RID: 16543
	public GameObject selectWorldContent;

	// Token: 0x040040A0 RID: 16544
	public Transform worldsCellsParent;

	// Token: 0x040040A1 RID: 16545
	public GameObject cellWorldPrefab;

	// Token: 0x040040A2 RID: 16546
	public GameObject cellWorldPrefabPremium;

	// Token: 0x040040A3 RID: 16547
	public UILabel NumGoalsLabel;

	// Token: 0x040040A4 RID: 16548
	public UILabel modeLabel;

	// Token: 0x040040A5 RID: 16549
	public UIWidget fastTrackWidget;

	// Token: 0x040040A6 RID: 16550
	private List<GameObject> typecellList = new List<GameObject>();

	// Token: 0x040040A7 RID: 16551
	private List<GameObject> cellList = new List<GameObject>();

	// Token: 0x040040A8 RID: 16552
	private GameObject cellTypePrefab;

	// Token: 0x040040A9 RID: 16553
	private GameObject cellCampaignTypePrefab;

	// Token: 0x040040AA RID: 16554
	private UIGrid typeGameCellsParentGrid;

	// Token: 0x040040AB RID: 16555
	private UIPanel typeGameCellsParentPanel;

	// Token: 0x040040AC RID: 16556
	private UICenterOnChild typeGameCellsParentUICenterOnChild;

	// Token: 0x040040AD RID: 16557
	private UIScrollView typeGameCellsParentScrollView;

	// Token: 0x040040AE RID: 16558
	private UIGrid worldsCellsParentGrid;

	// Token: 0x040040AF RID: 16559
	private UIPanel worldsCellsParentPanel;

	// Token: 0x040040B0 RID: 16560
	private UICenterOnChild worldsCellsParentUICenterOnChild;

	// Token: 0x040040B1 RID: 16561
	private UIScrollView worldsCellsParentScrollView;

	// Token: 0x040040B2 RID: 16562
	private int levelReached;

	// Token: 0x040040B3 RID: 16563
	private int firstLevelTutorial;

	// Token: 0x040040B4 RID: 16564
	private Coroutine _changeColorCard;

	// Token: 0x040040B5 RID: 16565
	private Coroutine _changeColorTitle;

	// Token: 0x040040B6 RID: 16566
	private InitScreenUIController.AnimationState state = InitScreenUIController.AnimationState.INIT;

	// Token: 0x040040B7 RID: 16567
	private float _startTime;

	// Token: 0x040040B8 RID: 16568
	private float _timeScroll = 0.2f;

	// Token: 0x040040B9 RID: 16569
	private float _amountMove = 1500f;

	// Token: 0x040040BA RID: 16570
	private float _delayTime = 0.1f;

	// Token: 0x040040BB RID: 16571
	private Vector3 _destPos;

	// Token: 0x040040BC RID: 16572
	private GameObject _obj;

	// Token: 0x040040BD RID: 16573
	private EventDelegate finishEventDelegate;

	// Token: 0x040040BE RID: 16574
	private float _startScrollTime;

	// Token: 0x02000AA6 RID: 2726
	private class CenterEffect
	{
		// Token: 0x040040C0 RID: 16576
		public GameObject target;

		// Token: 0x040040C1 RID: 16577
		public SpringPanel.OnFinished onFinishCallback;
	}

	// Token: 0x02000AA7 RID: 2727
	public enum AnimationState
	{
		// Token: 0x040040C3 RID: 16579
		WAIT,
		// Token: 0x040040C4 RID: 16580
		DURING,
		// Token: 0x040040C5 RID: 16581
		END,
		// Token: 0x040040C6 RID: 16582
		INIT
	}

	// Token: 0x02000E8F RID: 3727
	// (Invoke) Token: 0x06006FFA RID: 28666
	public delegate void SwapCard(Transform newCard, Transform oldCard);
}
