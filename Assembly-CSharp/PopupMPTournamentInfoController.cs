using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D2F RID: 3375
public class PopupMPTournamentInfoController : ViewController
{
	// Token: 0x0600640A RID: 25610 RVA: 0x001D56D4 File Offset: 0x001D38D4
	public static PopupMPTournamentInfoController Create()
	{
		GameObject original = Resources.Load("Popups/PopUpMPTournamentInfo") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupMPTournamentInfoController component = gameObject.GetComponent<PopupMPTournamentInfoController>();
		component.Init();
		return component;
	}

	// Token: 0x0600640B RID: 25611 RVA: 0x001D5708 File Offset: 0x001D3908
	private void ShowCategoryPromotionDemotion(MPCategory cat)
	{
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(cat);
		if (currentTournamentCategory == null)
		{
			return;
		}
		float promoAmount = currentTournamentCategory.PromoAmount;
		float demoAmount = currentTournamentCategory.DemoAmount;
		if (promoAmount > 1f || demoAmount > 1f)
		{
			this.promoLabel.SetKey("tid_tournament_hud_promo_label_fix", false, new string[]
			{
				promoAmount.ToString()
			});
			this.demoLabel.SetKey("tid_tournament_hud_demo_label_fix", false, new string[]
			{
				demoAmount.ToString()
			});
		}
		else
		{
			this.promoLabel.SetKey("tid_tournament_hud_promo_label_perc", false, new string[]
			{
				(promoAmount * 100f).ToString()
			});
			this.demoLabel.SetKey("tid_tournament_hud_demo_label_perc", false, new string[]
			{
				(demoAmount * 100f).ToString()
			});
		}
	}

	// Token: 0x0600640C RID: 25612 RVA: 0x001D57E8 File Offset: 0x001D39E8
	public void Initialize(bool showReward = false)
	{
		HttpConnectionManager.Instance.SendGetAllTournaments(new Action(this.UpdateIfNeeded));
		this.state = MPTournamentStates.TOURNAMENT;
		if (GameData.Instance.GetCurrentTournament() == null)
		{
			this.tabTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
			this.tabGlobalButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
			this.tabLastTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = true;
			this.state = MPTournamentStates.LAST;
		}
		this.ShowCategoryPromotionDemotion(UserState.Instance.CurrentTournamentCategoryType);
		this.spscvTournament.popDel = new SPScrollView.PopulateDelegate(this.UpdateTournamentCell);
		this.spscvTournament.itemPrefab = this.prefabRankingCell;
		this.spscvLast.popDel = new SPScrollView.PopulateDelegate(this.UpdateLastTournamentCell);
		this.spscvLast.itemPrefab = this.prefabRankingCell;
		this.spscvGlobal.popDel = new SPScrollView.PopulateDelegate(this.UpdateGlobalCell);
		this.spscvGlobal.itemPrefab = this.prefabGlobalRankingCell;
		this.spscvRewards.popDel = new SPScrollView.PopulateDelegate(this.UpdateRewardCell);
		this.spscvRewards.itemPrefab = this.prefabRewardCell;
		int num = 0;
		foreach (KeyValuePair<string, MPTournamentGoalData> keyValuePair in GameData.Instance.GetTournamentsGoals().GetGoalsData())
		{
			if (keyValuePair.Value.IsActive)
			{
				if (num == 0)
				{
					this.goal1.Init(keyValuePair.Value);
				}
				else if (num == 1)
				{
					this.goal2.Init(keyValuePair.Value);
				}
				else
				{
					this.goal3.Init(keyValuePair.Value);
				}
				num++;
			}
		}
		this.SelectedTab(this.state);
		if (showReward)
		{
			this.OnClickReward();
		}
		else
		{
			this.UpdateRewardButton(false, true);
		}
	}

	// Token: 0x0600640D RID: 25613 RVA: 0x001D5A10 File Offset: 0x001D3C10
	public void UpdateRewardCell(Transform item, int dataIndex)
	{
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(this.pressedCategory);
		if (currentTournamentCategory == null)
		{
			return;
		}
		if (dataIndex < currentTournamentCategory.listPosRewards.Count)
		{
			TournamentRewardCellController component = item.GetComponent<TournamentRewardCellController>();
			int num = -1;
			int num2 = -1;
			RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state));
			if (this.pressedCategory == UserState.Instance.CurrentTournamentCategoryType && userRankingData != null)
			{
				num = userRankingData.position;
				num2 = currentTournamentCategory.GetIndexReward(num);
			}
			component.Init(dataIndex, num, currentTournamentCategory.listPosRewards[dataIndex], this, this.pressedCategory, false);
			if (this.pressedCategory == UserState.Instance.CurrentTournamentCategoryType && num > 0)
			{
				if (dataIndex == num2)
				{
					this.shownCell = item.gameObject;
				}
				if (this.inited)
				{
					if (dataIndex < num - 10)
					{
						this.topPlayerRanking.SetActive(false);
						this.botPlayerRanking.SetActive(true);
					}
					else if (dataIndex > num + 10)
					{
						this.topPlayerRanking.SetActive(true);
						this.botPlayerRanking.SetActive(false);
					}
				}
			}
			else
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(false);
			}
		}
	}

	// Token: 0x0600640E RID: 25614 RVA: 0x001D5B5C File Offset: 0x001D3D5C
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

	// Token: 0x0600640F RID: 25615 RVA: 0x001D5B98 File Offset: 0x001D3D98
	public void UpdateGlobalCell(Transform item, int dataIndex)
	{
		List<RankingCellData> ranking = GameData.Instance.GetRankingData().GetRanking(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state));
		TournamentGlobalCellController component = item.GetComponent<TournamentGlobalCellController>();
		RankingCellData rankingCellData = ranking[dataIndex];
		component.Init(dataIndex, rankingCellData, this, this.GetCategoryTexture(rankingCellData.category), false);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			this.shownCell = item.gameObject;
		}
		if (this.inited)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(RankingType.MP_GLOBAL).position;
			if (dataIndex < position - 10)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				this.topPlayerRanking.SetActive(true);
				this.botPlayerRanking.SetActive(false);
			}
		}
	}

	// Token: 0x06006410 RID: 25616 RVA: 0x001D5C78 File Offset: 0x001D3E78
	public void UpdateTournamentCell(Transform item, int dataIndex)
	{
		RankingCellData rankingCellData = GameData.Instance.GetRankingData().GetRanking(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state))[dataIndex];
		TournamentCellController component = item.GetComponent<TournamentCellController>();
		component.Init(dataIndex, rankingCellData, this, false, false);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			this.shownCell = item.gameObject;
		}
		if (this.inited)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)).position;
			if (dataIndex < position - 10)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				this.topPlayerRanking.SetActive(true);
				this.botPlayerRanking.SetActive(false);
			}
		}
	}

	// Token: 0x06006411 RID: 25617 RVA: 0x001D5D5C File Offset: 0x001D3F5C
	public void UpdateLastTournamentCell(Transform item, int dataIndex)
	{
		TournamentCellController component = item.GetComponent<TournamentCellController>();
		RankingCellData rankingCellData = GameData.Instance.GetRankingData().GetRanking(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state))[dataIndex];
		component.Init(dataIndex, rankingCellData, this, true, false);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			this.shownCell = item.gameObject;
		}
		if (this.inited && GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)) != null)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)).position;
			if (dataIndex < position - 10)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				this.topPlayerRanking.SetActive(true);
				this.botPlayerRanking.SetActive(false);
			}
		}
	}

	// Token: 0x06006412 RID: 25618 RVA: 0x001D5E64 File Offset: 0x001D4064
	public void ShownCellHidden(GameObject obj)
	{
		this.shownCell = obj;
	}

	// Token: 0x06006413 RID: 25619 RVA: 0x001D5E70 File Offset: 0x001D4070
	private bool IsInCategory(RankingType type)
	{
		if (this.state == MPTournamentStates.TOURNAMENT)
		{
			if (this.pressedCategory == MPCategory.BRONZE && type == RankingType.MP_BRONZE)
			{
				return true;
			}
			if (this.pressedCategory == MPCategory.SILVER && type == RankingType.MP_SILVER)
			{
				return true;
			}
			if (this.pressedCategory == MPCategory.GOLD && type == RankingType.MP_GOLD)
			{
				return true;
			}
		}
		else if (this.state == MPTournamentStates.LAST)
		{
			if (this.pressedCategory == MPCategory.BRONZE && type == RankingType.MP_PREVIOUS_BRONZE)
			{
				return true;
			}
			if (this.pressedCategory == MPCategory.SILVER && type == RankingType.MP_PREVIOUS_SILVER)
			{
				return true;
			}
			if (this.pressedCategory == MPCategory.GOLD && type == RankingType.MP_PREVIOUS_GOLD)
			{
				return true;
			}
		}
		else if (this.state == MPTournamentStates.GLOBAL && type == RankingType.MP_GLOBAL)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06006414 RID: 25620 RVA: 0x001D5F30 File Offset: 0x001D4130
	public void UpdateIfNeeded()
	{
		this.SelectedTab(this.state);
	}

	// Token: 0x06006415 RID: 25621 RVA: 0x001D5F40 File Offset: 0x001D4140
	private void ForceReload()
	{
		this.SelectedTab(this.state);
	}

	// Token: 0x06006416 RID: 25622 RVA: 0x001D5F50 File Offset: 0x001D4150
	public static MPTournamentStates GetState(RankingType type)
	{
		if (type == RankingType.MP_BRONZE || type == RankingType.MP_GOLD || type == RankingType.MP_SILVER)
		{
			return MPTournamentStates.TOURNAMENT;
		}
		if (type == RankingType.MP_GLOBAL)
		{
			return MPTournamentStates.GLOBAL;
		}
		return MPTournamentStates.LAST;
	}

	// Token: 0x06006417 RID: 25623 RVA: 0x001D5F80 File Offset: 0x001D4180
	public static RankingType GetRankingType(MPCategory categ, MPTournamentStates state)
	{
		if (state == MPTournamentStates.TOURNAMENT)
		{
			if (categ == MPCategory.BRONZE)
			{
				return RankingType.MP_BRONZE;
			}
			if (categ == MPCategory.SILVER)
			{
				return RankingType.MP_SILVER;
			}
			return RankingType.MP_GOLD;
		}
		else
		{
			if (state != MPTournamentStates.LAST)
			{
				return RankingType.MP_GLOBAL;
			}
			if (categ == MPCategory.BRONZE)
			{
				return RankingType.MP_PREVIOUS_BRONZE;
			}
			if (categ == MPCategory.SILVER)
			{
				return RankingType.MP_PREVIOUS_SILVER;
			}
			return RankingType.MP_PREVIOUS_GOLD;
		}
	}

	// Token: 0x06006418 RID: 25624 RVA: 0x001D5FC4 File Offset: 0x001D41C4
	private void DeactivatePicos()
	{
		this.bronzeTournamentPico.SetActive(false);
		this.silverTournamentPico.SetActive(false);
		this.goldTournamentPico.SetActive(false);
		this.bronzeLastPico.SetActive(false);
		this.silverLastPico.SetActive(false);
		this.goldLastPico.SetActive(false);
	}

	// Token: 0x06006419 RID: 25625 RVA: 0x001D601C File Offset: 0x001D421C
	private void SetButtonsToCateg(MPCategory categ)
	{
		this.rankInsideScroll = false;
		this.inited = false;
		this.pressedCategory = categ;
		if (categ == MPCategory.BRONZE)
		{
			this.DeactivatePicos();
			if (!this.rewardPressed)
			{
				if (this.state == MPTournamentStates.TOURNAMENT)
				{
					this.bronzeTournamentPico.SetActive(true);
				}
				else
				{
					this.bronzeLastPico.SetActive(true);
				}
			}
			this.rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			this.lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			this.rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			this.rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
		}
		else if (categ == MPCategory.SILVER)
		{
			this.DeactivatePicos();
			if (!this.rewardPressed)
			{
				if (this.state == MPTournamentStates.TOURNAMENT)
				{
					this.silverTournamentPico.SetActive(true);
				}
				else
				{
					this.silverLastPico.SetActive(true);
				}
			}
			this.rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			this.lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			this.rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			this.rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
		}
		else if (categ == MPCategory.GOLD)
		{
			this.DeactivatePicos();
			if (!this.rewardPressed)
			{
				if (this.state == MPTournamentStates.TOURNAMENT)
				{
					this.goldTournamentPico.SetActive(true);
				}
				else
				{
					this.goldLastPico.SetActive(true);
				}
			}
			this.rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			this.lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			this.rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			this.rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
		}
		RankingType rankingType = PopupMPTournamentInfoController.GetRankingType(categ, this.state);
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData != null && userRankingData.position <= 100)
		{
			this.rankInsideScroll = true;
		}
		if (this.rewardPressed)
		{
			this.rankInsideScroll = false;
			this.topPlayerRanking = this.topPlayerTournamentRewards;
			this.botPlayerRanking = this.botPlayerTournamentRewards;
			this.topPlayerRanking.SetActive(false);
			this.botPlayerRanking.SetActive(false);
			PosReward posReward = null;
			MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(this.pressedCategory);
			if (userRankingData != null && currentTournamentCategory != null)
			{
				posReward = currentTournamentCategory.GetPosReward(userRankingData.position);
			}
			if (userRankingData != null && posReward != null)
			{
				this.topPlayerTournamentRewards.GetComponent<TournamentRewardCellController>().Init(-1, userRankingData.position, posReward, this, this.pressedCategory, true);
				this.botPlayerTournamentRewards.GetComponent<TournamentRewardCellController>().Init(-1, userRankingData.position, posReward, this, this.pressedCategory, true);
				if (categ == UserState.Instance.CurrentTournamentCategoryType && GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
				{
					this.rankInsideScroll = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			if (currentTournamentCategory != null && currentTournamentCategory.listPosRewards != null)
			{
				for (int i = 0; i < currentTournamentCategory.listPosRewards.Count; i++)
				{
					arrayList.Add(1);
				}
			}
			this.spscvRewards.InitTableView(arrayList, true);
			this.spscvRewards.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
		else if (this.state == MPTournamentStates.TOURNAMENT)
		{
			this.ShowCategoryPromotionDemotion(categ);
			this.topPlayerRanking = this.topPlayerTournament;
			this.botPlayerRanking = this.botPlayerTournament;
			this.topPlayerRanking.SetActive(false);
			this.botPlayerRanking.SetActive(false);
			if (userRankingData != null)
			{
				this.topPlayerTournament.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, false, true);
				this.botPlayerTournament.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, false, true);
				if (categ == UserState.Instance.CurrentTournamentCategoryType)
				{
					if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
					{
						this.rankInsideScroll = true;
					}
					else
					{
						this.inited = true;
					}
				}
			}
			ArrayList arrayList2 = new ArrayList();
			for (int j = 0; j < GameData.Instance.GetRankingData().GetRanking(rankingType).Count; j++)
			{
				arrayList2.Add(23);
			}
			this.spscvTournament.InitTableView(arrayList2, true);
			this.spscvTournament.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
		else if (this.state == MPTournamentStates.LAST)
		{
			MPTournamentData previousTournament = GameData.Instance.GetPreviousTournament();
			DateTime dateTime = DateTime.UtcNow.AddSeconds((double)HttpConnectionManager.Instance.GetServerDeltaTimestamp());
			int dayOfWeek = (int)dateTime.AddDays(-1.0).DayOfWeek;
			int num = previousTournament.StartDateWeekDay - dayOfWeek - 7;
			int num2 = previousTournament.EndDateWeekDay - dayOfWeek - 7;
			DateTime dateTime2 = dateTime;
			DateTime dateTime3 = dateTime2.Subtract(dateTime2.TimeOfDay).AddDays((double)num).AddSeconds((double)previousTournament.StartDateTime);
			DateTime dateTime4 = dateTime2.Subtract(dateTime2.TimeOfDay).AddDays((double)num2).AddSeconds((double)previousTournament.EndDateTime);
			this.lastTournamentLabel.SetKey("tid_tournament_hud_leaderboard_last_dates_label", false, new string[]
			{
				PrototypeHelper.FormatMonthDayCulture(dateTime3),
				PrototypeHelper.FormatMonthDayCulture(dateTime4)
			});
			this.topPlayerRanking = this.topLastPlayerTournament;
			this.botPlayerRanking = this.botLastPlayerTournament;
			this.topPlayerRanking.SetActive(false);
			this.botPlayerRanking.SetActive(false);
			if (userRankingData != null)
			{
				this.topPlayerRanking.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, true, true);
				this.botPlayerRanking.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, true, true);
				if (categ == UserState.Instance.PreviousTournamentCategoryType)
				{
					if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
					{
						this.rankInsideScroll = true;
					}
					else
					{
						this.inited = true;
					}
				}
			}
			ArrayList arrayList3 = new ArrayList();
			for (int k = 0; k < GameData.Instance.GetRankingData().GetRanking(rankingType).Count; k++)
			{
				arrayList3.Add(23);
			}
			this.spscvLast.InitTableView(arrayList3, true);
			this.spscvLast.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
	}

	// Token: 0x0600641A RID: 25626 RVA: 0x001D66B8 File Offset: 0x001D48B8
	private void DisableTabs()
	{
		this.tabTournamentButton.SetActive(false);
		this.tabLastTournamentButton.SetActive(false);
		this.tabGlobalButton.SetActive(false);
		this.tabNoTournamentButton.SetActive(false);
		this.tabNoLastTournamentButton.SetActive(false);
		this.tabNoGlobalButton.SetActive(false);
	}

	// Token: 0x0600641B RID: 25627 RVA: 0x001D6710 File Offset: 0x001D4910
	private void SetTab(MPTournamentStates tournamentState)
	{
		this.DisableTabs();
		switch (tournamentState)
		{
		case MPTournamentStates.TOURNAMENT:
			this.tabTournamentButton.SetActive(true);
			this.tabNoLastTournamentButton.SetActive(true);
			this.tabNoGlobalButton.SetActive(true);
			break;
		case MPTournamentStates.LAST:
			this.tabNoTournamentButton.SetActive(true);
			this.tabLastTournamentButton.SetActive(true);
			this.tabNoGlobalButton.SetActive(true);
			break;
		case MPTournamentStates.GLOBAL:
			this.tabNoTournamentButton.SetActive(true);
			this.tabNoLastTournamentButton.SetActive(true);
			this.tabGlobalButton.SetActive(true);
			break;
		}
	}

	// Token: 0x0600641C RID: 25628 RVA: 0x001D67B8 File Offset: 0x001D49B8
	private void SelectedTab(MPTournamentStates tournamentState)
	{
		if (this == null)
		{
			return;
		}
		this.SetTab(tournamentState);
		this.shownCell = null;
		this.state = tournamentState;
		this.rankInsideScroll = false;
		this.inited = false;
		this.contentTournament.SetActive(this.state == MPTournamentStates.TOURNAMENT);
		this.contentLast.SetActive(this.state == MPTournamentStates.LAST);
		this.contentGlobal.SetActive(this.state == MPTournamentStates.GLOBAL);
		if (this.state == MPTournamentStates.TOURNAMENT)
		{
			this.SetButtonsToCateg(UserState.Instance.CurrentTournamentCategoryType);
		}
		else if (this.state == MPTournamentStates.LAST)
		{
			this.SetButtonsToCateg(UserState.Instance.PreviousTournamentCategoryType);
		}
		else if (this.state == MPTournamentStates.GLOBAL)
		{
			this.inited = true;
			this.topPlayerRanking = this.topGlobalPlayerTournament;
			this.botPlayerRanking = this.botGlobalPlayerTournament;
			this.topPlayerRanking.SetActive(false);
			this.botPlayerRanking.SetActive(false);
			RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state));
			if (userRankingData != null)
			{
				this.topPlayerRanking.GetComponent<TournamentGlobalCellController>().Init(userRankingData.position, userRankingData, this, this.GetCategoryTexture(userRankingData.category), true);
				this.botPlayerRanking.GetComponent<TournamentGlobalCellController>().Init(userRankingData.position, userRankingData, this, this.GetCategoryTexture(userRankingData.category), true);
				if (GameData.Instance.GetRankingData().GetUserRanking(RankingType.MP_GLOBAL) <= 100)
				{
					this.rankInsideScroll = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < GameData.Instance.GetRankingData().GetRanking(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)).Count; i++)
			{
				arrayList.Add(23);
			}
			this.spscvGlobal.InitTableView(arrayList, true);
			this.spscvGlobal.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
	}

	// Token: 0x0600641D RID: 25629 RVA: 0x001D69B8 File Offset: 0x001D4BB8
	public void OnTournamentClicked()
	{
		if (this.state != MPTournamentStates.TOURNAMENT)
		{
			this.UpdateRewardButton(false, true);
			this.SelectedTab(MPTournamentStates.TOURNAMENT);
		}
	}

	// Token: 0x0600641E RID: 25630 RVA: 0x001D69D4 File Offset: 0x001D4BD4
	public void OnLastTournamentClicked()
	{
		if (this.state != MPTournamentStates.LAST)
		{
			this.UpdateRewardButton(false, true);
			this.SelectedTab(MPTournamentStates.LAST);
		}
	}

	// Token: 0x0600641F RID: 25631 RVA: 0x001D69F4 File Offset: 0x001D4BF4
	public void OnGlobalTournamentClicked()
	{
		if (this.state != MPTournamentStates.GLOBAL)
		{
			this.UpdateRewardButton(false, true);
			this.SelectedTab(MPTournamentStates.GLOBAL);
		}
	}

	// Token: 0x06006420 RID: 25632 RVA: 0x001D6A14 File Offset: 0x001D4C14
	public void OnBronzeClicked()
	{
		if (this.pressedCategory != MPCategory.BRONZE)
		{
			this.SetButtonsToCateg(MPCategory.BRONZE);
		}
	}

	// Token: 0x06006421 RID: 25633 RVA: 0x001D6A28 File Offset: 0x001D4C28
	public void OnSilverClicked()
	{
		if (this.pressedCategory != MPCategory.SILVER)
		{
			this.SetButtonsToCateg(MPCategory.SILVER);
		}
	}

	// Token: 0x06006422 RID: 25634 RVA: 0x001D6A40 File Offset: 0x001D4C40
	public void OnGoldClicked()
	{
		if (this.pressedCategory != MPCategory.GOLD)
		{
			this.SetButtonsToCateg(MPCategory.GOLD);
		}
	}

	// Token: 0x06006423 RID: 25635 RVA: 0x001D6A58 File Offset: 0x001D4C58
	public void UpdateRewardButton(bool updateInfo = true, bool forceDeactivate = false)
	{
		this.rewardPressed = (!this.rewardPressed && !forceDeactivate);
		this.touramentInfoObj.SetActive(!this.rewardPressed);
		this.rewardInfoObj.SetActive(this.rewardPressed);
		this.rewardsButtonLabel.SetKey((!this.rewardPressed) ? "tid_tournament_hud_rewards_button" : "tid_tournament_hud_leaderboards_button", false);
		if (updateInfo)
		{
			this.SetButtonsToCateg(UserState.Instance.CurrentTournamentCategoryType);
		}
	}

	// Token: 0x06006424 RID: 25636 RVA: 0x001D6AE0 File Offset: 0x001D4CE0
	private static void UpdateRankingTournament(Transform parentTransform)
	{
		foreach (object obj in parentTransform)
		{
			Transform transform = (Transform)obj;
			TournamentCellController component = transform.GetComponent<TournamentCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	// Token: 0x06006425 RID: 25637 RVA: 0x001D6B60 File Offset: 0x001D4D60
	private void UpdateGlobalTournament()
	{
		foreach (object obj in this.spscvGlobal.transform.parent)
		{
			Transform transform = (Transform)obj;
			TournamentGlobalCellController component = transform.GetComponent<TournamentGlobalCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	// Token: 0x06006426 RID: 25638 RVA: 0x001D6BEC File Offset: 0x001D4DEC
	private void UpdateRewardTournament()
	{
		foreach (object obj in this.spscvRewards.transform.parent)
		{
			Transform transform = (Transform)obj;
			TournamentRewardCellController component = transform.GetComponent<TournamentRewardCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	// Token: 0x06006427 RID: 25639 RVA: 0x001D6C78 File Offset: 0x001D4E78
	private void Update()
	{
		if (this.rewardPressed || this.state == MPTournamentStates.GLOBAL)
		{
			this._updateTime += Time.deltaTime;
			if (this._updateTime >= 1f)
			{
				float num = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
				if (num <= 0f)
				{
					if (this._updateTournamentRequired)
					{
						this.tabTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
						this.tabGlobalButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
						this.tabLastTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = true;
						HttpConnectionManager.Instance.SendGetAllTournaments(new Action(this.ForceReload));
						this.SelectedTab(MPTournamentStates.LAST);
					}
					this._updateTournamentRequired = false;
				}
				else if (this.rewardPressed)
				{
					this.labelRemainingTime.SetText(PrototypeHelper.FormatTournamentTime(num), false);
				}
				else if (this.state == MPTournamentStates.GLOBAL)
				{
					this.globalTournamentLabel.SetKey("tid_tournament_hud_leaderboard_global_resets_in_label", false, new string[]
					{
						PrototypeHelper.FormatTournamentTime(num)
					});
				}
				this._updateTime = 0f;
			}
		}
		if (!this.rankInsideScroll)
		{
			return;
		}
		if (this.state == MPTournamentStates.TOURNAMENT && !this.rewardPressed)
		{
			if (this.pressedCategory != UserState.Instance.CurrentTournamentCategoryType)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(false);
			}
			else
			{
				PopupMPTournamentInfoController.UpdateRankingTournament(this.spscvTournament.transform.parent);
			}
		}
		else if (this.state == MPTournamentStates.TOURNAMENT && this.rewardPressed)
		{
			if (this.pressedCategory != UserState.Instance.CurrentTournamentCategoryType)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(false);
			}
			else
			{
				this.UpdateRewardTournament();
			}
		}
		else if (this.state == MPTournamentStates.LAST)
		{
			if (this.pressedCategory != UserState.Instance.PreviousTournamentCategoryType)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(false);
			}
			else
			{
				PopupMPTournamentInfoController.UpdateRankingTournament(this.spscvLast.transform.parent);
			}
		}
		else if (this.state == MPTournamentStates.GLOBAL)
		{
			this.UpdateGlobalTournament();
		}
		if (this.shownCell != null)
		{
			if (this.shownCell.transform.position.y < this.topPlayerRanking.transform.position.y && this.shownCell.transform.position.y > this.botPlayerRanking.transform.position.y)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(false);
			}
			else if (this.shownCell.transform.position.y > this.topPlayerRanking.transform.position.y)
			{
				this.topPlayerRanking.SetActive(true);
				this.botPlayerRanking.SetActive(false);
			}
			else if (this.shownCell.transform.position.y < this.topPlayerRanking.transform.position.y)
			{
				this.topPlayerRanking.SetActive(false);
				this.botPlayerRanking.SetActive(true);
			}
		}
		else if (!this.inited)
		{
			this.inited = true;
			if (GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)) != null)
			{
				this.botPlayerRanking.SetActive(GameData.Instance.GetRankingData().GetUserRanking(PopupMPTournamentInfoController.GetRankingType(this.pressedCategory, this.state)) > 6);
			}
		}
	}

	// Token: 0x06006428 RID: 25640 RVA: 0x001D7084 File Offset: 0x001D5284
	public void OnClickReward()
	{
		this.UpdateRewardButton(true, false);
	}

	// Token: 0x040055AB RID: 21931
	public GameObject prefabRankingCell;

	// Token: 0x040055AC RID: 21932
	public GameObject prefabRewardCell;

	// Token: 0x040055AD RID: 21933
	public GameObject prefabGlobalRankingCell;

	// Token: 0x040055AE RID: 21934
	public GameObject tabTournamentButton;

	// Token: 0x040055AF RID: 21935
	public GameObject tabLastTournamentButton;

	// Token: 0x040055B0 RID: 21936
	public GameObject tabGlobalButton;

	// Token: 0x040055B1 RID: 21937
	public GameObject tabNoTournamentButton;

	// Token: 0x040055B2 RID: 21938
	public GameObject tabNoLastTournamentButton;

	// Token: 0x040055B3 RID: 21939
	public GameObject tabNoGlobalButton;

	// Token: 0x040055B4 RID: 21940
	public GameObject contentTournament;

	// Token: 0x040055B5 RID: 21941
	public GameObject contentLast;

	// Token: 0x040055B6 RID: 21942
	public GameObject contentGlobal;

	// Token: 0x040055B7 RID: 21943
	public GameObject bronzeTournamentPico;

	// Token: 0x040055B8 RID: 21944
	public GameObject silverTournamentPico;

	// Token: 0x040055B9 RID: 21945
	public GameObject goldTournamentPico;

	// Token: 0x040055BA RID: 21946
	public GameObject bronzeLastPico;

	// Token: 0x040055BB RID: 21947
	public GameObject silverLastPico;

	// Token: 0x040055BC RID: 21948
	public GameObject goldLastPico;

	// Token: 0x040055BD RID: 21949
	public GameObject bronzeButton;

	// Token: 0x040055BE RID: 21950
	public GameObject silverButton;

	// Token: 0x040055BF RID: 21951
	public GameObject goldButton;

	// Token: 0x040055C0 RID: 21952
	public GameObject touramentInfoObj;

	// Token: 0x040055C1 RID: 21953
	public GameObject rewardInfoObj;

	// Token: 0x040055C2 RID: 21954
	public GameObject rankingObj;

	// Token: 0x040055C3 RID: 21955
	public SPScrollView spscvTournament;

	// Token: 0x040055C4 RID: 21956
	public UILabel promoLabel;

	// Token: 0x040055C5 RID: 21957
	public UILabel demoLabel;

	// Token: 0x040055C6 RID: 21958
	public UILabel rewardsButtonLabel;

	// Token: 0x040055C7 RID: 21959
	public GameObject topPlayerTournament;

	// Token: 0x040055C8 RID: 21960
	public GameObject botPlayerTournament;

	// Token: 0x040055C9 RID: 21961
	public GameObject topPlayerTournamentRewards;

	// Token: 0x040055CA RID: 21962
	public GameObject botPlayerTournamentRewards;

	// Token: 0x040055CB RID: 21963
	public GameObject topLastPlayerTournament;

	// Token: 0x040055CC RID: 21964
	public GameObject botLastPlayerTournament;

	// Token: 0x040055CD RID: 21965
	public GameObject topGlobalPlayerTournament;

	// Token: 0x040055CE RID: 21966
	public GameObject botGlobalPlayerTournament;

	// Token: 0x040055CF RID: 21967
	public GameObject shownCell;

	// Token: 0x040055D0 RID: 21968
	private bool rewardPressed;

	// Token: 0x040055D1 RID: 21969
	private bool inited;

	// Token: 0x040055D2 RID: 21970
	private GameObject topPlayerRanking;

	// Token: 0x040055D3 RID: 21971
	private GameObject botPlayerRanking;

	// Token: 0x040055D4 RID: 21972
	public UILabel labelRemainingTime;

	// Token: 0x040055D5 RID: 21973
	public SPScrollView spscvRewards;

	// Token: 0x040055D6 RID: 21974
	public MultiplayerGoalUIController goal1;

	// Token: 0x040055D7 RID: 21975
	public MultiplayerGoalUIController goal2;

	// Token: 0x040055D8 RID: 21976
	public MultiplayerGoalUIController goal3;

	// Token: 0x040055D9 RID: 21977
	public GameObject rewardLeftObj;

	// Token: 0x040055DA RID: 21978
	public GameObject rewardRightObj;

	// Token: 0x040055DB RID: 21979
	public GameObject bronzeLastButton;

	// Token: 0x040055DC RID: 21980
	public GameObject silverLastButton;

	// Token: 0x040055DD RID: 21981
	public GameObject goldLastButton;

	// Token: 0x040055DE RID: 21982
	public GameObject lastRankingObj;

	// Token: 0x040055DF RID: 21983
	public SPScrollView spscvLast;

	// Token: 0x040055E0 RID: 21984
	public UILabel lastTournamentLabel;

	// Token: 0x040055E1 RID: 21985
	public SPScrollView spscvGlobal;

	// Token: 0x040055E2 RID: 21986
	public UILabel globalTournamentLabel;

	// Token: 0x040055E3 RID: 21987
	private MPCategory pressedCategory = MPCategory.COUNT;

	// Token: 0x040055E4 RID: 21988
	private MPTournamentStates state = MPTournamentStates.COUNT;

	// Token: 0x040055E5 RID: 21989
	private float _updateTime;

	// Token: 0x040055E6 RID: 21990
	private bool _updateTournamentRequired = true;

	// Token: 0x040055E7 RID: 21991
	private bool rankInsideScroll;
}
