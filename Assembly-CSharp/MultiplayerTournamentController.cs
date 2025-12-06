using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

// Token: 0x02000AB1 RID: 2737
public class MultiplayerTournamentController : ScreenController
{
	// Token: 0x060050E8 RID: 20712 RVA: 0x00173D18 File Offset: 0x00171F18
	public override void ReloadData()
	{
		this.ReloadDragon();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenMultiplayer);
	}

	// Token: 0x060050E9 RID: 20713 RVA: 0x00173D34 File Offset: 0x00171F34
	private void EnableSpinner(bool enable)
	{
		this.GeneralSpinner.SetActive(enable);
	}

	// Token: 0x060050EA RID: 20714 RVA: 0x00173D44 File Offset: 0x00171F44
	private void ShowTournamentInfo()
	{
		if (this != null)
		{
			this.EnableButtons(true);
			RankingType rankingType;
			if (this._tournamentActive)
			{
				rankingType = PopupMPTournamentInfoController.GetRankingType(UserState.Instance.CurrentTournamentCategoryType, MPTournamentStates.TOURNAMENT);
			}
			else
			{
				rankingType = PopupMPTournamentInfoController.GetRankingType(UserState.Instance.PreviousTournamentCategoryType, MPTournamentStates.LAST);
			}
			string text = "-";
			string text2 = "-";
			if (rankingType != RankingType.NONE)
			{
				RankingData rankingData = GameData.Instance.GetRankingData();
				if (rankingData != null)
				{
					RankingCellData userRankingData = rankingData.GetUserRankingData(rankingType);
					if (userRankingData != null)
					{
						if (userRankingData.position != -1)
						{
							text = PrototypeHelper.FormatValueWithPoints(userRankingData.position);
						}
						if (userRankingData.points != -1)
						{
							text2 = PrototypeHelper.FormatValueWithPoints(userRankingData.points);
						}
					}
				}
			}
			this.positionSpinner.gameObject.SetActive(false);
			this.positionLabel.SetText(text, false);
			this.ShowPromotionDemotion(this._tournamentActive);
			this.pointsSpinner.gameObject.SetActive(false);
			this.pointsLabel.SetText(text2, false);
		}
	}

	// Token: 0x060050EB RID: 20715 RVA: 0x00173E48 File Offset: 0x00172048
	private void ShowPromotionDemotion(bool show)
	{
		RankingCellData rankingCellData = null;
		if (show)
		{
			rankingCellData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(UserState.Instance.CurrentTournamentCategoryType, MPTournamentStates.TOURNAMENT));
		}
		else if (UserState.Instance.PreviousTournamentCategory != -1)
		{
			rankingCellData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(UserState.Instance.PreviousTournamentCategoryType, MPTournamentStates.LAST));
		}
		if (rankingCellData != null)
		{
			MPPromotion promotion = (MPPromotion)rankingCellData.promotion;
			this.triangleUpSprite.gameObject.SetActive(promotion == MPPromotion.PROMOTION && UserState.Instance.CurrentTournamentCategoryType != MPCategory.GOLD);
			this.triangleDownSprite.gameObject.SetActive(promotion == MPPromotion.DEMOTION && UserState.Instance.CurrentTournamentCategoryType != MPCategory.BRONZE);
			this.equalSprite.gameObject.SetActive(promotion == MPPromotion.EQUAL);
		}
		else
		{
			this.triangleUpSprite.gameObject.SetActive(false);
			this.triangleDownSprite.gameObject.SetActive(false);
			this.equalSprite.gameObject.SetActive(false);
		}
	}

	// Token: 0x060050EC RID: 20716 RVA: 0x00173F60 File Offset: 0x00172160
	private string GetCategoryTexture(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return "ic-bronze";
		case 1:
			return "ic-silver";
		case 2:
			return "ic-gold";
		default:
			return null;
		}
	}

	// Token: 0x060050ED RID: 20717 RVA: 0x00173F9C File Offset: 0x0017219C
	private string GetCategoryName(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return "tid_tournament_category_name_bronze";
		case 1:
			return "tid_tournament_category_name_silver";
		case 2:
			return "tid_tournament_category_name_gold";
		default:
			return string.Empty;
		}
	}

	// Token: 0x060050EE RID: 20718 RVA: 0x00173FDC File Offset: 0x001721DC
	private Color GetCategoryColor(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return new Color(0.5764706f, 0.15686275f, 0.05490196f);
		case 1:
			return new Color(0.34509805f, 0.42745098f, 0.46666667f);
		case 2:
			return new Color(0.59607846f, 0.45882353f, 0.011764706f);
		default:
			return new Color(0f, 0f, 0f);
		}
	}

	// Token: 0x060050EF RID: 20719 RVA: 0x00174058 File Offset: 0x00172258
	private void FinishedLoadingData()
	{
		if (this != null)
		{
			this.EnableSpinner(false);
			this._tournamentActive = GameData.Instance.IsAnyTournamentActive();
			bool flag = true;
			HttpConnectionManager.Instance.SendGetAllTournaments(new Action(this.ShowTournamentInfo));
			if (!flag)
			{
				this.positionSpinner.gameObject.SetActive(false);
				this.positionLabel.SetText("-", false);
				this.ShowPromotionDemotion(this._tournamentActive);
				this.pointsSpinner.gameObject.SetActive(false);
				this.pointsLabel.SetText("-", false);
			}
			this.ShowTournamentTime(this._tournamentActive);
			this.EnableTournamentPlayButton(this._tournamentActive);
			if (this._tournamentActive)
			{
				this.category.gameObject.SetActive(true);
				this.category.spriteName = this.GetCategoryTexture(UserState.Instance.CurrentTournamentCategory);
				this.categoryLabel.SetKey(this.GetCategoryName(UserState.Instance.CurrentTournamentCategory), true);
				this.categoryLabel.color = this.GetCategoryColor(UserState.Instance.CurrentTournamentCategory);
			}
			else
			{
				this.category.gameObject.SetActive(true);
				this.category.spriteName = this.GetCategoryTexture(UserState.Instance.PreviousTournamentCategory);
				this.categoryLabel.SetKey(this.GetCategoryName(UserState.Instance.PreviousTournamentCategory), true);
				this.categoryLabel.color = this.GetCategoryColor(UserState.Instance.PreviousTournamentCategory);
			}
			if (!this.positionLabelLabel.gameObject.activeSelf)
			{
				this.positionLabelLabel.gameObject.SetActive(true);
				this.positionSpinner.gameObject.SetActive(true);
			}
			if (!this.pointsLabelLabel.gameObject.activeSelf)
			{
				this.pointsLabelLabel.gameObject.SetActive(true);
				this.pointsSpinner.gameObject.SetActive(true);
			}
			this.streakLabelLabel.gameObject.SetActive(true);
			this.streakLabel.SetText(UserState.Instance.MultiplayerWinsInARow.ToString(), false);
			this._isAllDataLoaded = true;
		}
	}

	// Token: 0x060050F0 RID: 20720 RVA: 0x0017428C File Offset: 0x0017248C
	public void FinishedLoadingDataWithError()
	{
		if (this != null)
		{
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
			this.OnClose();
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
		}
	}

	// Token: 0x060050F1 RID: 20721 RVA: 0x001742C8 File Offset: 0x001724C8
	private void LoadTournament()
	{
		this._isAllDataLoaded = false;
		this.UpdateLabelWithUserName();
		this.EnableTournamentPlayButton(false);
		this.EnableButtons(false);
		this.triangleUpSprite.gameObject.SetActive(false);
		this.triangleDownSprite.gameObject.SetActive(false);
		this.equalSprite.gameObject.SetActive(false);
		this.positionSpinner.SetActive(false);
		this.pointsSpinner.SetActive(false);
		this.category.gameObject.SetActive(false);
		this.TimeBackSprite.SetActive(false);
		this.positionLabelLabel.gameObject.SetActive(false);
		this.positionLabel.Clear();
		this.pointsLabelLabel.gameObject.SetActive(false);
		this.pointsLabel.Clear();
		this.streakLabelLabel.gameObject.SetActive(false);
		this.streakLabel.Clear();
		this.EnableSpinner(true);
		NodemapScenesController.Instance.SendTournamentFinishedCommand(true, true, new Action<Error, AttrDic>(this.GetTournamentInfo), new Action(this.FinishedLoadingDataWithError));
	}

	// Token: 0x060050F2 RID: 20722 RVA: 0x001743D8 File Offset: 0x001725D8
	private void OnEnable()
	{
		this.ValidateMultiplayerLevels();
		this.LoadTournament();
	}

	// Token: 0x060050F3 RID: 20723 RVA: 0x001743E8 File Offset: 0x001725E8
	private void GetTournamentInfo(Error err, AttrDic dic)
	{
		if (this != null)
		{
			HttpConnectionManager.Instance.SendGetTournamentInfo(new Action(this.FinishedLoadingData), new Action(this.FinishedLoadingDataWithError), 15f);
		}
	}

	// Token: 0x060050F4 RID: 20724 RVA: 0x00174420 File Offset: 0x00172620
	private void EnableTournamentPlayButton(bool enable)
	{
		UIButton component = this.playButton.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
		}
	}

	// Token: 0x060050F5 RID: 20725 RVA: 0x0017444C File Offset: 0x0017264C
	private void EnableButtons(bool enable)
	{
		this.infoButton.isEnabled = enable;
		this.rewardButton.isEnabled = enable;
	}

	// Token: 0x060050F6 RID: 20726 RVA: 0x00174468 File Offset: 0x00172668
	private void EnableChangeButton(bool enable)
	{
		UIButton component = this.playButton.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
		}
	}

	// Token: 0x060050F7 RID: 20727 RVA: 0x00174494 File Offset: 0x00172694
	private void ShowTournamentTime(bool show)
	{
		if (this._tournamentActive)
		{
			this.TimeBackSprite.SetActive(true);
			this.remainingTimeLabelText.SetKey("tid_tournament_hud_remaning_time_label", false);
			this._remainingTime = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
		}
		else
		{
			this._remainingTime = GameData.Instance.GetNextTournamentTimeRemaining();
			if (this._remainingTime >= 0f)
			{
				this.TimeBackSprite.SetActive(true);
				this.remainingTimeLabelText.SetKey("tid_tournament_hud_next_tournament_time_label", false);
			}
			else
			{
				this.TimeBackSprite.SetActive(false);
				if (!this.finished)
				{
					this.finished = true;
					this.LoadTournament();
				}
			}
		}
		this.remainingTimeLabel.SetText(PrototypeHelper.FormatTournamentTime(this._remainingTime), false);
	}

	// Token: 0x060050F8 RID: 20728 RVA: 0x0017455C File Offset: 0x0017275C
	private void ShowFinishedTournamentMessage(bool show)
	{
		if (show)
		{
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
			this.OnClose();
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.TournamentFinished);
		}
	}

	// Token: 0x060050F9 RID: 20729 RVA: 0x00174594 File Offset: 0x00172794
	private void ValidateMultiplayerLevels()
	{
		base.StopAllCoroutines();
		List<string> list = new List<string>();
		List<LevelMpData> levelsMultiplayer = GameData.Instance.GetLevelsMultiplayer();
		for (int i = 0; i < levelsMultiplayer.Count; i++)
		{
			LevelMpData levelMpData = levelsMultiplayer[i];
			if (levelMpData != null)
			{
				if (levelMpData.AlwaysDownload || UserState.Instance.CanPlayLevelMultiplayerByCategory(levelMpData))
				{
					if (ServiceLocator.Instance.LoadingManager.IsDownloadLevelRequired(levelMpData.SceneName))
					{
						list.Add(levelMpData.SceneName);
					}
				}
			}
		}
		this._levelsRequiredSucceed = list.Count.Equals(0);
		base.StartCoroutine(this.StartDownload(list));
	}

	// Token: 0x060050FA RID: 20730 RVA: 0x00174654 File Offset: 0x00172854
	private IEnumerator StartDownload(List<string> levelsToDownload)
	{
		for (int i = 0; i < levelsToDownload.Count; i++)
		{
			UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL, true);
			ServiceLocator.Instance.LoadingManager.StartDownload(levelsToDownload[i], false, false);
			while (ServiceLocator.Instance.LoadingManager.IsDownloading(levelsToDownload[i]))
			{
				yield return null;
			}
			if (!ServiceLocator.Instance.LoadingManager.HasCurrentDownloadSucceed())
			{
				this._levelsRequiredSucceed = false;
				yield break;
			}
		}
		DownloadScenesInBackgroundManager.Instance.Stop();
		this._levelsRequiredSucceed = true;
		yield break;
	}

	// Token: 0x060050FB RID: 20731 RVA: 0x00174680 File Offset: 0x00172880
	private void Update()
	{
		if (this._isAllDataLoaded)
		{
			if (this._tournamentActive)
			{
				if (this.finished)
				{
					this.finished = false;
				}
				this._updateTime += Time.deltaTime;
				if (this._updateTime >= 1f)
				{
					this.ShowTournamentTime(this._tournamentActive);
					this.EnableTournamentPlayButton(this._tournamentActive);
					this._tournamentActive = GameData.Instance.IsAnyTournamentActive();
					this.ShowFinishedTournamentMessage(!this._tournamentActive);
					this._updateTime = 0f;
				}
			}
			else
			{
				this._updateTime += Time.deltaTime;
				if (this._updateTime >= 1f)
				{
					this.ShowTournamentTime(this._tournamentActive);
					this.EnableTournamentPlayButton(this._tournamentActive);
					this._tournamentActive = GameData.Instance.IsAnyTournamentActive();
					this._updateTime = 0f;
				}
			}
		}
	}

	// Token: 0x060050FC RID: 20732 RVA: 0x00174774 File Offset: 0x00172974
	public override void OnBack()
	{
		NodemapScenesController.Instance.SendTournamentFinishedCommand(false, false, null, null);
		NodemapScenesController.Instance.OnBack(null);
	}

	// Token: 0x060050FD RID: 20733 RVA: 0x00174790 File Offset: 0x00172990
	public override void OnClose()
	{
		UIController.Instance.HideSpin();
		GameData.Instance.GameMode = GAMEMODE.MULTIPLAYER;
		this.OnBack();
	}

	// Token: 0x060050FE RID: 20734 RVA: 0x001747B0 File Offset: 0x001729B0
	public void OnInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerInfo);
	}

	// Token: 0x060050FF RID: 20735 RVA: 0x001747C4 File Offset: 0x001729C4
	public void OnChange()
	{
		NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.Open(this.zoomRotate);
	}

	// Token: 0x06005100 RID: 20736 RVA: 0x001747E0 File Offset: 0x001729E0
	public void OnInfoTournament()
	{
		PopupMPTournamentInfoController popupMPTournamentInfoController = (PopupMPTournamentInfoController)UIController.Instance.Push(POPUP_TYPE.TOURNAMENT_INFO, true);
		popupMPTournamentInfoController.Initialize(false);
	}

	// Token: 0x06005101 RID: 20737 RVA: 0x00174808 File Offset: 0x00172A08
	public void OnRewardTournament()
	{
		PopupMPTournamentInfoController popupMPTournamentInfoController = (PopupMPTournamentInfoController)UIController.Instance.Push(POPUP_TYPE.TOURNAMENT_INFO, true);
		popupMPTournamentInfoController.Initialize(true);
	}

	// Token: 0x06005102 RID: 20738 RVA: 0x00174830 File Offset: 0x00172A30
	private void ShowTopBlockScreen(bool show)
	{
		if (UIController.Instance != null)
		{
			if (show)
			{
				UIController.Instance.ShowTopBlockScreen();
			}
			else
			{
				UIController.Instance.HideTopBlockScreen();
			}
		}
	}

	// Token: 0x06005103 RID: 20739 RVA: 0x00174864 File Offset: 0x00172A64
	public void OnPlay()
	{
		UIController.Instance.LockBackButton();
		this.ShowTopBlockScreen(true);
		if (!this._levelsRequiredSucceed)
		{
			this.ValidateMultiplayerLevels();
			this.ShowTopBlockScreen(false);
			return;
		}
		if (!UserState.Instance.IsDragonPlayerLoaded())
		{
			if (UserState.Instance.PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON, true);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED, true);
			}
			this.ShowTopBlockScreen(false);
			return;
		}
		if (UserState.Instance.HasNoLives)
		{
			this.ShowTopBlockScreen(false);
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(null);
		}
		else if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			NodemapScenesController.Instance.commonElementsObj.StartLoseHeartAnimation(this.playButton.transform, delegate
			{
				ServiceLocator.Instance.LoadingManager.LoadLevel("MultiplayerLobbyMatchmaking4Players");
			});
			ProxyPadController.Instance.PadNavigation.DisableFocus();
		}
	}

	// Token: 0x06005104 RID: 20740 RVA: 0x00174968 File Offset: 0x00172B68
	public void OnInviteFriends()
	{
		if (!this._levelsRequiredSucceed)
		{
			this.ValidateMultiplayerLevels();
			return;
		}
		if (!UserState.Instance.IsDragonPlayerLoaded())
		{
			if (UserState.Instance.PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON, true);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED, true);
			}
			return;
		}
	}

	// Token: 0x06005105 RID: 20741 RVA: 0x001749C8 File Offset: 0x00172BC8
	public void OnChangeNamePressed()
	{
		PopUpChangeName popUpChangeName = UIController.Instance.Push(POPUP_TYPE.CHANGE_NAME, true) as PopUpChangeName;
		if (popUpChangeName)
		{
			popUpChangeName.ChangeNameEvent += this.OnChangeName;
		}
	}

	// Token: 0x06005106 RID: 20742 RVA: 0x00174A08 File Offset: 0x00172C08
	private void OnChangeName()
	{
		if (this != null)
		{
			this.UpdateLabelWithUserName();
		}
	}

	// Token: 0x06005107 RID: 20743 RVA: 0x00174A1C File Offset: 0x00172C1C
	private void UpdateLabelWithUserName()
	{
		this.dragonNameLabel.SetText(HttpConnectionManager.Instance.GetUserName(), false);
	}

	// Token: 0x06005108 RID: 20744 RVA: 0x00174A34 File Offset: 0x00172C34
	public void ShowDragon()
	{
		this.InitLoading();
		if (this._dragon3D != null)
		{
			UnityEngine.Object.DestroyImmediate(this._dragon3D);
		}
		this._dragon3D = (UnityEngine.Object.Instantiate(ResourcesEx.Load(this._dragonData.PrefabGUIName)) as GameObject);
		this._dragon3D.transform.parent = this.containerDragon.transform;
		this._dragon3D.transform.localPosition = Vector3.zero;
		this._dragon3D.transform.localScale = Vector3.one * 130f;
		this._dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		this._dragon3D.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2);
		this.zoomRotate = this._dragon3D.AddComponent<ZoomRotateObject>();
		this.SetupLoadingDragon();
		this.levelLabel.SetText(GameData.Instance.GetDragonLevel(this._dragonId).ToString(), false);
	}

	// Token: 0x06005109 RID: 20745 RVA: 0x00174B48 File Offset: 0x00172D48
	public void ReloadDragon()
	{
		bool flag = this._dragonId != UserState.Instance.CurrentDragonID;
		bool flag2 = this._dragonSkin != UserState.Instance.GetSelectedSkin(UserState.Instance.CurrentDragonID);
		this._dragonId = UserState.Instance.CurrentDragonID;
		this._dragonSkin = UserState.Instance.GetSelectedSkin(UserState.Instance.CurrentDragonID);
		this._dragonData = GameData.Instance.GetDragonById(this._dragonId);
		if (flag || this._dragon3D == null || flag2)
		{
			this.ShowDragon();
		}
	}

	// Token: 0x0600510A RID: 20746 RVA: 0x00174BF0 File Offset: 0x00172DF0
	private void InitLoading()
	{
		this._isPrefabLoaded = false;
		this._isSkinLoaded = false;
		this.EnableLoading(true);
	}

	// Token: 0x0600510B RID: 20747 RVA: 0x00174C08 File Offset: 0x00172E08
	private void PrefabLoaded()
	{
		this._isPrefabLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x0600510C RID: 20748 RVA: 0x00174C18 File Offset: 0x00172E18
	private void SkinLoaded()
	{
		this._isSkinLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x0600510D RID: 20749 RVA: 0x00174C28 File Offset: 0x00172E28
	private void EvaluateLoading()
	{
		if (this._isPrefabLoaded && this._isSkinLoaded)
		{
			this.EnableLoading(false);
		}
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x00174C48 File Offset: 0x00172E48
	private void EnableLoading(bool enable)
	{
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(enable);
		}
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x00174C68 File Offset: 0x00172E68
	private void SetupLoadingDragon()
	{
		if (this._dragon3D != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._dragon3D.transform);
			if (componentInChildrenRecursive != null)
			{
				if (componentInChildrenRecursive.IsAssetLoaded)
				{
					this._isPrefabLoaded = true;
					this.EvaluateLoading();
				}
				else
				{
					componentInChildrenRecursive.AssetLoadedEvent += this.PrefabLoaded;
				}
			}
			SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				if (component.IsAssetLoaded)
				{
					this._isSkinLoaded = true;
					this.EvaluateLoading();
				}
				else
				{
					component.AssetLoadedEvent += this.SkinLoaded;
				}
			}
		}
	}

	// Token: 0x06005110 RID: 20752 RVA: 0x00174D20 File Offset: 0x00172F20
	public void OpenShopHearths()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(null);
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ClickMoreLives();
			}
		}
	}

	// Token: 0x0400412B RID: 16683
	public HeartLivesTime HeartLivesTime;

	// Token: 0x0400412C RID: 16684
	public UILabel remainingTimeLabelText;

	// Token: 0x0400412D RID: 16685
	public UILabel remainingTimeLabel;

	// Token: 0x0400412E RID: 16686
	public UILabel positionLabel;

	// Token: 0x0400412F RID: 16687
	public UILabel pointsLabel;

	// Token: 0x04004130 RID: 16688
	public UILabel streakLabel;

	// Token: 0x04004131 RID: 16689
	public UILabel positionLabelLabel;

	// Token: 0x04004132 RID: 16690
	public UILabel pointsLabelLabel;

	// Token: 0x04004133 RID: 16691
	public UILabel streakLabelLabel;

	// Token: 0x04004134 RID: 16692
	public UISprite category;

	// Token: 0x04004135 RID: 16693
	public UILabel categoryLabel;

	// Token: 0x04004136 RID: 16694
	public UISprite triangleUpSprite;

	// Token: 0x04004137 RID: 16695
	public UISprite triangleDownSprite;

	// Token: 0x04004138 RID: 16696
	public UISprite equalSprite;

	// Token: 0x04004139 RID: 16697
	public GameObject TimeBackSprite;

	// Token: 0x0400413A RID: 16698
	private ZoomRotateObject zoomRotate;

	// Token: 0x0400413B RID: 16699
	public GameObject containerDragon;

	// Token: 0x0400413C RID: 16700
	public UILabel levelLabel;

	// Token: 0x0400413D RID: 16701
	public UILabel dragonNameLabel;

	// Token: 0x0400413E RID: 16702
	public GameObject LoadingSprite;

	// Token: 0x0400413F RID: 16703
	public GameObject GeneralSpinner;

	// Token: 0x04004140 RID: 16704
	public GameObject positionSpinner;

	// Token: 0x04004141 RID: 16705
	public GameObject pointsSpinner;

	// Token: 0x04004142 RID: 16706
	private GameObject _dragon3D;

	// Token: 0x04004143 RID: 16707
	private bool _isPrefabLoaded;

	// Token: 0x04004144 RID: 16708
	private bool _isSkinLoaded;

	// Token: 0x04004145 RID: 16709
	public GameObject playButton;

	// Token: 0x04004146 RID: 16710
	public UIButton infoButton;

	// Token: 0x04004147 RID: 16711
	public UIButton rewardButton;

	// Token: 0x04004148 RID: 16712
	public UIButton ChangeDragonButton;

	// Token: 0x04004149 RID: 16713
	public UIButton QuestionButton;

	// Token: 0x0400414A RID: 16714
	public UIButton ChangeNameButton;

	// Token: 0x0400414B RID: 16715
	private bool _levelsRequiredSucceed;

	// Token: 0x0400414C RID: 16716
	private float _updateTime = 60f;

	// Token: 0x0400414D RID: 16717
	private float _remainingTime;

	// Token: 0x0400414E RID: 16718
	private bool _tournamentActive;

	// Token: 0x0400414F RID: 16719
	private bool _isAllDataLoaded;

	// Token: 0x04004150 RID: 16720
	private int _dragonId = -1;

	// Token: 0x04004151 RID: 16721
	private int _dragonSkin = -1;

	// Token: 0x04004152 RID: 16722
	private DragonData _dragonData;

	// Token: 0x04004153 RID: 16723
	private bool finished;
}
