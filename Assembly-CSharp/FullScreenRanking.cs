using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CEC RID: 3308
public class FullScreenRanking : ScreenController
{
	// Token: 0x060061BC RID: 25020 RVA: 0x001C74DC File Offset: 0x001C56DC
	private void OnEnable()
	{
		this._updateTime = GameData.Instance.GetGlobalSettingsByKey("time_refresh_ranking", 60f);
		this.LoadingSprite.SetActive(GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN) == null);
		HttpConnectionManager.Instance.SendGetSocialRanking(new Action(this.UpdateIfNeeded));
		this.pressedCategory = RankingMode.GLOBAL;
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("minimum_open_ranking_friends", "0");
		int num = (globalByKey == null) ? 3 : globalByKey.Value.ToInt(0);
		if (GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN_FRIENDS) != null && GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN_FRIENDS).Count >= num)
		{
			this.pressedCategory = RankingMode.FRIENDS;
		}
		this.state = FSRankings.CAMPAIGN;
		this.spscvCampaign.popDel = new SPScrollView.PopulateDelegate(this.UpdateScroll);
		this.spscvCampaign.itemPrefab = this.prefabRankingCell;
		this.spscvFastTrack.popDel = new SPScrollView.PopulateDelegate(this.UpdateScroll);
		this.spscvFastTrack.itemPrefab = this.prefabRankingCell;
		this.spscvMultiplayer.popDel = new SPScrollView.PopulateDelegate(this.UpdateScroll);
		this.spscvMultiplayer.itemPrefab = this.prefabRankingCell;
		this.spscvCampaign.SetExtraBuffer(16);
		this.spscvFastTrack.SetExtraBuffer(16);
		this.spscvMultiplayer.SetExtraBuffer(16);
		this.SetPlayerTexture();
		this.SetCategoryButtons();
		this.SelectedTab(this.state);
		this.ShowFriendsButton.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	// Token: 0x060061BD RID: 25021 RVA: 0x001C7688 File Offset: 0x001C5888
	private void SetPlayerTexture()
	{
		if (this._playerPortrait == null)
		{
			GameObject gameObject = NGUITools.AddChild(base.gameObject, Resources.Load("FriendPortrait") as GameObject);
			this._playerPortrait = gameObject.GetComponent<FriendPortrait>();
			gameObject.transform.localPosition = new Vector3(0f, -800f, 0f);
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(RankingType.CAMPAIGN);
		this._playerPortrait.enabled = true;
		if (userRankingData != null && !string.IsNullOrEmpty(userRankingData.provider))
		{
			this._playerPortrait.SetFriend(userRankingData.provider, userRankingData.externalID.ToString(), null);
		}
		else
		{
			TextureDownloader textureDownloader = this._playerPortrait.gameObject.GetComponent<TextureDownloader>();
			if (textureDownloader == null)
			{
				textureDownloader = this._playerPortrait.gameObject.AddComponent<TextureDownloader>();
			}
			this._playerPortrait.enabled = false;
			textureDownloader.LoadingSprite = this._playerPortrait.LoadingObj;
			textureDownloader.TextureObject = this._playerPortrait.PortraitTexture;
			textureDownloader.SetTexture("dragon_no_thumbnail");
		}
	}

	// Token: 0x060061BE RID: 25022 RVA: 0x001C77A8 File Offset: 0x001C59A8
	public string GetCategoryTexture(MPCategory categ)
	{
		switch (categ)
		{
		case MPCategory.BRONZE:
			return "ic-bronze";
		case MPCategory.SILVER:
			return "ic-silver";
		case MPCategory.GOLD:
			return "ic-gold";
		default:
			return null;
		}
	}

	// Token: 0x060061BF RID: 25023 RVA: 0x001C77E4 File Offset: 0x001C59E4
	public void OpenInfoPopup()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.RankingCampaign);
	}

	// Token: 0x060061C0 RID: 25024 RVA: 0x001C77F8 File Offset: 0x001C59F8
	private void UpdateScroll(Transform item, int dataIndex)
	{
		if (dataIndex >= this.rcdList.Count)
		{
			item.gameObject.GetComponent<UIWidget>().alpha = 0.001f;
			return;
		}
		RankingCellData rankingCellData = this.rcdList[dataIndex];
		item.gameObject.GetComponent<UIWidget>().alpha = 1f;
		RankingCellController component = item.GetComponent<RankingCellController>();
		component.Init(dataIndex, rankingCellData, this, FullScreenRanking.GetRankingType(this.pressedCategory, this.state), false);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			this.shownCell = item.gameObject;
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(FullScreenRanking.GetRankingType(this.pressedCategory, this.state));
		if (this.inited && this.shownCell == null)
		{
			if (userRankingData == null)
			{
				this._topPlayerCurrentContent.SetActive(false);
				this._botPlayerCurrentContent.SetActive(false);
				return;
			}
			int position = userRankingData.position;
			if (dataIndex < position - 10)
			{
				this._topPlayerCurrentContent.SetActive(false);
				this._botPlayerCurrentContent.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				this._topPlayerCurrentContent.SetActive(true);
				this._botPlayerCurrentContent.SetActive(false);
			}
		}
	}

	// Token: 0x060061C1 RID: 25025 RVA: 0x001C7940 File Offset: 0x001C5B40
	public void ShownCellHidden(GameObject obj)
	{
		this.shownCell = obj;
	}

	// Token: 0x060061C2 RID: 25026 RVA: 0x001C794C File Offset: 0x001C5B4C
	private bool IsInCategory(RankingType type)
	{
		return GameData.Instance.GetRankingData().GetUserRankingData(type) != null;
	}

	// Token: 0x060061C3 RID: 25027 RVA: 0x001C7964 File Offset: 0x001C5B64
	public void UpdateIfNeeded()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		this.LoadingSprite.SetActive(false);
		if (base.gameObject.activeSelf)
		{
			this.SelectedTab(this.state);
		}
	}

	// Token: 0x060061C4 RID: 25028 RVA: 0x001C79B8 File Offset: 0x001C5BB8
	private void ForceReload()
	{
		UIController.Instance.HideSpin();
		this.SelectedTab(this.state);
	}

	// Token: 0x060061C5 RID: 25029 RVA: 0x001C79D0 File Offset: 0x001C5BD0
	public static RankingType GetRankingType(RankingMode categ, FSRankings state)
	{
		if (state == FSRankings.CAMPAIGN)
		{
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.CAMPAIGN_FRIENDS;
			}
			return RankingType.CAMPAIGN;
		}
		else if (state == FSRankings.MULTIPLAYER)
		{
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.MP_GLOBAL_FRIENDS;
			}
			return RankingType.MP_GLOBAL;
		}
		else
		{
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.FAST_TRACK_FRIENDS;
			}
			return RankingType.FAST_TRACK;
		}
	}

	// Token: 0x060061C6 RID: 25030 RVA: 0x001C7A10 File Offset: 0x001C5C10
	private void SetTab(FSRankings astate)
	{
		this.tabCampaignButton.SetActive(astate == FSRankings.CAMPAIGN);
		this.tabFastTrackButton.SetActive(astate == FSRankings.FAST_TRACK);
		this.tabMultiplayerButton.SetActive(astate == FSRankings.MULTIPLAYER);
		this.tabNoCampaignButton.SetActive(astate != FSRankings.CAMPAIGN);
		this.tabNoFastTrackButton.SetActive(astate != FSRankings.FAST_TRACK);
		this.tabNoMultiplayerButton.SetActive(astate != FSRankings.MULTIPLAYER);
	}

	// Token: 0x060061C7 RID: 25031 RVA: 0x001C7A80 File Offset: 0x001C5C80
	private void SelectedTab(FSRankings astate)
	{
		if (this == null)
		{
			return;
		}
		this.SetTab(astate);
		this.shownCell = null;
		this.state = astate;
		this.rankInsideScroll = false;
		if (this.ShowLogOnSocial())
		{
			return;
		}
		this.contentCampaign.SetActive(this.state == FSRankings.CAMPAIGN);
		this.contentFastTrack.SetActive(this.state == FSRankings.FAST_TRACK);
		this.contentMultiplayer.SetActive(this.state == FSRankings.MULTIPLAYER);
		this.contentWithoutFriends.SetActive(false);
		this.topPlayerCampaign.SetActive(false);
		this.botPlayerCampaign.SetActive(false);
		this.topPlayerFastTrack.SetActive(false);
		this.botPlayerFastTrack.SetActive(false);
		this.topPlayerMultiplayer.SetActive(false);
		this.botPlayerMultiplayer.SetActive(false);
		if (this.LoadingSprite.activeInHierarchy || GameData.Instance.GetRankingData().GetRanking(FullScreenRanking.GetRankingType(this.pressedCategory, this.state)) == null)
		{
			return;
		}
		if (this.state == FSRankings.CAMPAIGN)
		{
			this.SetTScrollView(this.spscvCampaign, this.topPlayerCampaign, this.botPlayerCampaign);
		}
		else if (this.state == FSRankings.FAST_TRACK)
		{
			this.SetTScrollView(this.spscvFastTrack, this.topPlayerFastTrack, this.botPlayerFastTrack);
		}
		else if (this.state == FSRankings.MULTIPLAYER)
		{
			this.SetTScrollView(this.spscvMultiplayer, this.topPlayerMultiplayer, this.botPlayerMultiplayer);
		}
	}

	// Token: 0x060061C8 RID: 25032 RVA: 0x001C7C00 File Offset: 0x001C5E00
	private static bool IsFake(RankingCellData rcd)
	{
		return rcd.fake;
	}

	// Token: 0x060061C9 RID: 25033 RVA: 0x001C7C08 File Offset: 0x001C5E08
	private void SetTScrollView(SPScrollView spscv, GameObject topUObj, GameObject botUObj)
	{
		this._spscvCurrent = spscv;
		this._topPlayerCurrentContent = topUObj;
		this._botPlayerCurrentContent = botUObj;
		spscv.itemPrefab = this.prefabRankingCell;
		spscv.ClearTable();
		this._topPlayerCurrentContent.SetActive(false);
		this._botPlayerCurrentContent.SetActive(false);
		if (this.prefabRankingCell == null)
		{
			return;
		}
		RankingType rankingType = FullScreenRanking.GetRankingType(this.pressedCategory, this.state);
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData != null)
		{
			this._topPlayerCurrentContent.GetComponent<RankingCellController>().Init(userRankingData.position, userRankingData, this, rankingType, true);
			this._botPlayerCurrentContent.GetComponent<RankingCellController>().Init(userRankingData.position, userRankingData, this, rankingType, true);
			if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
			{
				this.rankInsideScroll = true;
			}
		}
		ArrayList arrayList = new ArrayList();
		this.rcdList = new List<RankingCellData>(GameData.Instance.GetRankingData().GetRanking(FullScreenRanking.GetRankingType(this.pressedCategory, this.state)));
		if (this.state == FSRankings.FAST_TRACK && this.pressedCategory == RankingMode.FRIENDS)
		{
			this.rcdList.RemoveAll(new Predicate<RankingCellData>(FullScreenRanking.IsFake));
			for (int i = 0; i < this.rcdList.Count; i++)
			{
				this.rcdList[i].position = i + 1;
			}
		}
		for (int j = 0; j < this.rcdList.Count; j++)
		{
			arrayList.Add(0);
		}
		RankingCellData userRankingData2 = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData2 != null && userRankingData2.position > 100)
		{
			arrayList.Add(0);
		}
		spscv.InitTableView(arrayList, true);
		spscv.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		if (GameData.Instance.GetRankingData().GetUserRankingData(FullScreenRanking.GetRankingType(this.pressedCategory, this.state)) != null)
		{
			bool active = GameData.Instance.GetRankingData().GetUserRanking(FullScreenRanking.GetRankingType(this.pressedCategory, this.state)) > 6;
			this._botPlayerCurrentContent.SetActive(active);
			this._topPlayerCurrentContent.SetActive(false);
			this._topPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(this._playerPortrait.PortraitTexture.mainTexture);
			this._botPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(this._playerPortrait.PortraitTexture.mainTexture);
		}
	}

	// Token: 0x060061CA RID: 25034 RVA: 0x001C7E94 File Offset: 0x001C6094
	public void OnFriendsClicked()
	{
		if (this.pressedCategory != RankingMode.FRIENDS)
		{
			this.pressedCategory = RankingMode.FRIENDS;
			this.SetCategoryButtons();
			this.SelectedTab(this.state);
		}
	}

	// Token: 0x060061CB RID: 25035 RVA: 0x001C7EBC File Offset: 0x001C60BC
	private void SetCategoryButtons()
	{
		this.globalButtonSelected.SetActive(this.pressedCategory == RankingMode.GLOBAL);
		this.globalButtonUnselected.SetActive(this.pressedCategory != RankingMode.GLOBAL);
		this.friendButtonSelected.SetActive(this.pressedCategory == RankingMode.FRIENDS);
		this.friendButtonUnselected.SetActive(this.pressedCategory != RankingMode.FRIENDS);
	}

	// Token: 0x060061CC RID: 25036 RVA: 0x001C7F20 File Offset: 0x001C6120
	public void OnGlobalClicked()
	{
		if (this.pressedCategory != RankingMode.GLOBAL)
		{
			this.pressedCategory = RankingMode.GLOBAL;
			this.SetCategoryButtons();
			this.SelectedTab(this.state);
		}
	}

	// Token: 0x060061CD RID: 25037 RVA: 0x001C7F54 File Offset: 0x001C6154
	private bool ShowLogOnSocial()
	{
		if (ServiceLocator.Instance.HttpManager.IsSocialLogged() || this.pressedCategory == RankingMode.GLOBAL)
		{
			return false;
		}
		this.contentCampaign.SetActive(false);
		this.contentMultiplayer.SetActive(false);
		this.contentFastTrack.SetActive(false);
		this.contentWithoutFriends.SetActive(true);
		this.GPLogin.SetActive(true);
		this.GCLogin.SetActive(true);
		this.GCLogin.SetActive(false);
		return true;
	}

	// Token: 0x060061CE RID: 25038 RVA: 0x001C7FD8 File Offset: 0x001C61D8
	public void OnPressFacebook()
	{
		EventTrackerHelper.LinkExternalPlatform("ranking_screen", "facebook");
		ServiceLocator.Instance.HttpManager.FacebookLogin(delegate
		{
			if (ServiceLocator.Instance.HttpManager.IsSocialLogged())
			{
				HttpConnectionManager.Instance.SendGetSocialRanking(new Action(this.ForceReload));
			}
			else
			{
				UIController.Instance.HideSpin();
			}
		}, true, null, null);
	}

	// Token: 0x060061CF RID: 25039 RVA: 0x001C8014 File Offset: 0x001C6214
	public void OnPressGooglePlay()
	{
		EventTrackerHelper.LinkExternalPlatform("ranking_screen", "google_play");
		if (ServiceLocator.Instance.HttpManager.LoginGooglePlay())
		{
			if (ServiceLocator.Instance.HttpManager.IsSocialLogged())
			{
				HttpConnectionManager.Instance.SendGetSocialRanking(new Action(this.ForceReload));
			}
			else
			{
				UIController.Instance.HideSpin();
			}
		}
	}

	// Token: 0x060061D0 RID: 25040 RVA: 0x001C8080 File Offset: 0x001C6280
	public void OnCampaignClicked()
	{
		if (this.state != FSRankings.CAMPAIGN)
		{
			this.SelectedTab(FSRankings.CAMPAIGN);
		}
	}

	// Token: 0x060061D1 RID: 25041 RVA: 0x001C8094 File Offset: 0x001C6294
	public void OnFastTrackClicked()
	{
		if (this.state != FSRankings.FAST_TRACK)
		{
			this.SelectedTab(FSRankings.FAST_TRACK);
		}
	}

	// Token: 0x060061D2 RID: 25042 RVA: 0x001C80AC File Offset: 0x001C62AC
	public void OnMultiplayerClicked()
	{
		if (this.state != FSRankings.MULTIPLAYER)
		{
			this.SelectedTab(FSRankings.MULTIPLAYER);
		}
	}

	// Token: 0x060061D3 RID: 25043 RVA: 0x001C80C4 File Offset: 0x001C62C4
	private void UpdateRankingTournament(Transform parentTransform)
	{
		foreach (object obj in parentTransform)
		{
			Transform transform = (Transform)obj;
			RankingCellController component = transform.GetComponent<RankingCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	// Token: 0x060061D4 RID: 25044 RVA: 0x001C8144 File Offset: 0x001C6344
	private void FixedUpdate()
	{
		if (this.state == FSRankings.MULTIPLAYER)
		{
			this._updateTime += Time.deltaTime;
			if (this._updateTime >= 1f)
			{
				float num = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
				this.globalTournamentLabel.SetKey("tid_tournament_hud_leaderboard_global_resets_in_label", false, new string[]
				{
					(num <= 0f) ? "-" : PrototypeHelper.FormatTournamentTime(num)
				});
				this._updateTime = 0f;
			}
		}
		if (!this.rankInsideScroll)
		{
			return;
		}
		this.UpdateRankingTournament(this._spscvCurrent.transform.parent);
		if (this.shownCell != null)
		{
			if (this.shownCell.transform.position.y <= this._topPlayerCurrentContent.transform.position.y && this.shownCell.transform.position.y >= this._botPlayerCurrentContent.transform.position.y)
			{
				this._topPlayerCurrentContent.SetActive(false);
				this._botPlayerCurrentContent.SetActive(false);
			}
			else if (this.shownCell.transform.position.y > this._botPlayerCurrentContent.transform.position.y)
			{
				this._topPlayerCurrentContent.SetActive(true);
				this._botPlayerCurrentContent.SetActive(false);
			}
			else if (this.shownCell.transform.position.y < this._botPlayerCurrentContent.transform.position.y)
			{
				this._topPlayerCurrentContent.SetActive(false);
				this._botPlayerCurrentContent.SetActive(true);
			}
			if (this._playerPortrait.PortraitTexture.mainTexture != null)
			{
				this._topPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(this._playerPortrait.PortraitTexture.mainTexture);
				this._botPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(this._playerPortrait.PortraitTexture.mainTexture);
			}
		}
		else if (!this.inited)
		{
			this.inited = true;
		}
	}

	// Token: 0x060061D5 RID: 25045 RVA: 0x001C839C File Offset: 0x001C659C
	public override void OnBack()
	{
		this.OnClose();
	}

	// Token: 0x060061D6 RID: 25046 RVA: 0x001C83A4 File Offset: 0x001C65A4
	public override void OnClose()
	{
		NodemapScenesController.Instance.OnBack(null);
	}

	// Token: 0x0400537E RID: 21374
	public GameObject prefabRankingCell;

	// Token: 0x0400537F RID: 21375
	public GameObject tabCampaignButton;

	// Token: 0x04005380 RID: 21376
	public GameObject tabMultiplayerButton;

	// Token: 0x04005381 RID: 21377
	public GameObject tabFastTrackButton;

	// Token: 0x04005382 RID: 21378
	public GameObject tabNoCampaignButton;

	// Token: 0x04005383 RID: 21379
	public GameObject tabNoMultiplayerButton;

	// Token: 0x04005384 RID: 21380
	public GameObject tabNoFastTrackButton;

	// Token: 0x04005385 RID: 21381
	public GameObject contentCampaign;

	// Token: 0x04005386 RID: 21382
	public GameObject contentMultiplayer;

	// Token: 0x04005387 RID: 21383
	public GameObject contentFastTrack;

	// Token: 0x04005388 RID: 21384
	public GameObject contentWithoutFriends;

	// Token: 0x04005389 RID: 21385
	public GameObject GCLogin;

	// Token: 0x0400538A RID: 21386
	public GameObject GPLogin;

	// Token: 0x0400538B RID: 21387
	public GameObject ShowFriendsButton;

	// Token: 0x0400538C RID: 21388
	public GameObject globalButtonSelected;

	// Token: 0x0400538D RID: 21389
	public GameObject globalButtonUnselected;

	// Token: 0x0400538E RID: 21390
	public GameObject friendButtonSelected;

	// Token: 0x0400538F RID: 21391
	public GameObject friendButtonUnselected;

	// Token: 0x04005390 RID: 21392
	public GameObject shownCell;

	// Token: 0x04005391 RID: 21393
	private GameObject _topPlayerCurrentContent;

	// Token: 0x04005392 RID: 21394
	private GameObject _botPlayerCurrentContent;

	// Token: 0x04005393 RID: 21395
	private SPScrollView _spscvCurrent;

	// Token: 0x04005394 RID: 21396
	public SPScrollView spscvCampaign;

	// Token: 0x04005395 RID: 21397
	public GameObject topPlayerCampaign;

	// Token: 0x04005396 RID: 21398
	public GameObject botPlayerCampaign;

	// Token: 0x04005397 RID: 21399
	public SPScrollView spscvFastTrack;

	// Token: 0x04005398 RID: 21400
	public GameObject topPlayerFastTrack;

	// Token: 0x04005399 RID: 21401
	public GameObject botPlayerFastTrack;

	// Token: 0x0400539A RID: 21402
	public SPScrollView spscvMultiplayer;

	// Token: 0x0400539B RID: 21403
	public UILabel globalTournamentLabel;

	// Token: 0x0400539C RID: 21404
	public GameObject topPlayerMultiplayer;

	// Token: 0x0400539D RID: 21405
	public GameObject botPlayerMultiplayer;

	// Token: 0x0400539E RID: 21406
	private RankingMode pressedCategory;

	// Token: 0x0400539F RID: 21407
	private FSRankings state;

	// Token: 0x040053A0 RID: 21408
	private float _updateTime = 60f;

	// Token: 0x040053A1 RID: 21409
	private bool rankInsideScroll;

	// Token: 0x040053A2 RID: 21410
	public GameObject LoadingSprite;

	// Token: 0x040053A3 RID: 21411
	private bool inited;

	// Token: 0x040053A4 RID: 21412
	private FriendPortrait _playerPortrait;

	// Token: 0x040053A5 RID: 21413
	private List<RankingCellData> rcdList;
}
