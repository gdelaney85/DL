using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D5F RID: 3423
public class EventTrackerHelper
{
	// Token: 0x060065A8 RID: 26024 RVA: 0x001DCED4 File Offset: 0x001DB0D4
	public static void GoldEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.gold_earning", attrDic);
	}

	// Token: 0x060065A9 RID: 26025 RVA: 0x001DCF1C File Offset: 0x001DB11C
	public static void GoldSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.gold_spending", attrDic);
	}

	// Token: 0x060065AA RID: 26026 RVA: 0x001DCF64 File Offset: 0x001DB164
	public static void GemsEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.gems_earning", attrDic);
	}

	// Token: 0x060065AB RID: 26027 RVA: 0x001DCFAC File Offset: 0x001DB1AC
	public static void GemsSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.gems_spending", attrDic);
	}

	// Token: 0x060065AC RID: 26028 RVA: 0x001DCFF4 File Offset: 0x001DB1F4
	public static void KeysEarning(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.keys_earning", attrDic);
	}

	// Token: 0x060065AD RID: 26029 RVA: 0x001DD03C File Offset: 0x001DB23C
	public static void KeysSpending(long amount, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.keys_spending", attrDic);
	}

	// Token: 0x060065AE RID: 26030 RVA: 0x001DD084 File Offset: 0x001DB284
	public static void LinkExternalPlatform(string clickPoint, string provider)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("click_point", clickPoint);
		attrDic2.SetValue("external_source", provider);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.link_external_platfrom", attrDic);
	}

	// Token: 0x060065AF RID: 26031 RVA: 0x001DD0D0 File Offset: 0x001DB2D0
	public static void OpenRanking()
	{
		AttrDic data = EventTrackerHelper.CreateTrackData();
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.open_popup_ranking_screen", data);
	}

	// Token: 0x060065B0 RID: 26032 RVA: 0x001DD0F0 File Offset: 0x001DB2F0
	public static void CrystalEarning(long amount, string category, string subcategory, string resourceType)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = EventTrackerHelper.CreateResourceTypeTrackData(resourceType, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.crystal_earning", attrDic);
	}

	// Token: 0x060065B1 RID: 26033 RVA: 0x001DD150 File Offset: 0x001DB350
	public static void CrystalSpending(long amount, string category, string subcategory, string resourceType)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = EventTrackerHelper.CreateResourceTypeTrackData(resourceType, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.crystal_spending", attrDic);
	}

	// Token: 0x060065B2 RID: 26034 RVA: 0x001DD1B0 File Offset: 0x001DB3B0
	public static void PotionEarning(long amount, string category, string subcategory, string resourceType, string resourceSubtype)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = EventTrackerHelper.CreateResourceTypeTrackData(resourceType, resourceSubtype);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.potion_earning", attrDic);
	}

	// Token: 0x060065B3 RID: 26035 RVA: 0x001DD210 File Offset: 0x001DB410
	public static void PotionSpending(long amount, string category, string subcategory, string resourceType, string resourceSubtype)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOperationTrackData(amount, category, subcategory);
		AttrDic attr3 = EventTrackerHelper.CreateResourceTypeTrackData(resourceType, resourceSubtype);
		attrDic.Set("game", attr);
		attrDic.Set("operation", attr2);
		attrDic.Set("resource", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.potion_spending", attrDic);
	}

	// Token: 0x060065B4 RID: 26036 RVA: 0x001DD270 File Offset: 0x001DB470
	public static void EnergyEarning(string category, short amount)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateEnergyEarningTransactionTrackData(category, amount);
		attrDic.Set("game", attr);
		attrDic.Set("energy_transaction", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.energy_earning", attrDic);
	}

	// Token: 0x060065B5 RID: 26037 RVA: 0x001DD2B8 File Offset: 0x001DB4B8
	public static void EnergySpending(string category, string usedIn, short amount)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateEnergySpendingTransactionTrackData(category, usedIn, amount);
		attrDic.Set("game", attr);
		attrDic.Set("energy_transaction", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("economy.energy_spending", attrDic);
	}

	// Token: 0x060065B6 RID: 26038 RVA: 0x001DD300 File Offset: 0x001DB500
	public static void ShareScreenShot(string type, int episode, int node, int score, bool isHighScore, string source)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateShareStageTrackData(type, episode, node);
		AttrDic attr2 = EventTrackerHelper.CreateShareTrackTrackData(score, isHighScore, source);
		attrDic.Set("stage", attr);
		attrDic.Set("game", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("virality.share_sent", attrDic);
	}

	// Token: 0x060065B7 RID: 26039 RVA: 0x001DD34C File Offset: 0x001DB54C
	public static void DragonBoostPurchased(int dragonId, int level, int gems, int blevel)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("gems", gems);
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.Set("resources", attrDic2);
		AttrDic attrDic4 = new AttrDic(null);
		attrDic4.SetValue("level", level);
		attrDic4.SetValue("id", dragonId);
		attrDic4.SetValue("boost_level", blevel);
		attrDic.Set("game", attrDic3);
		attrDic.Set("dragon", attrDic4);
		EventTrackerHelper.TrackEventWithCommandQueue("game.dragon_stat_boost_purchased", attrDic);
	}

	// Token: 0x060065B8 RID: 26040 RVA: 0x001DD3DC File Offset: 0x001DB5DC
	public static void RateApp(string action)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateActionTrackData(action, false);
		attrDic.Set("game_action", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.rating", attrDic);
	}

	// Token: 0x060065B9 RID: 26041 RVA: 0x001DD410 File Offset: 0x001DB610
	public static void HavingFun(string haveFunAction, string closeAction)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("have_fun", haveFunAction);
		attrDic.SetValue("close_action", closeAction);
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		if (UserState.IsValid)
		{
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic2.Set("basic", attrDic3);
		}
		AttrDic attrDic4 = new AttrDic(null);
		attrDic4.Set("popup", attrDic);
		attrDic4.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.having_fun_popup_close", attrDic4);
	}

	// Token: 0x060065BA RID: 26042 RVA: 0x001DD4A4 File Offset: 0x001DB6A4
	public static void ProgressiveFriendClaimed(int step, GameResourcesManager.ResourceType resourceType, int fieldValue)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("step", step);
		attrDic.SetValue("gems", (resourceType != GameResourcesManager.ResourceType.GEMS) ? 0 : fieldValue);
		attrDic.SetValue("gold", (resourceType != GameResourcesManager.ResourceType.GOLD) ? 0 : fieldValue);
		attrDic.SetValue("skin_id", (resourceType != GameResourcesManager.ResourceType.SKIN) ? 0 : fieldValue);
		attrDic.SetValue("dragon_id", (resourceType != GameResourcesManager.ResourceType.DRAGON) ? 0 : fieldValue);
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		if (UserState.IsValid)
		{
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic2.Set("basic", attrDic3);
		}
		AttrDic attrDic4 = new AttrDic(null);
		attrDic4.Set("reward", attrDic);
		attrDic4.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("virality.invite_reward_received", attrDic4);
	}

	// Token: 0x060065BB RID: 26043 RVA: 0x001DD594 File Offset: 0x001DB794
	public static void UpdateApp(string action, bool forceUpgrade)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateActionTrackData(action, forceUpgrade);
		attrDic.Set("game_action", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.update", attrDic);
	}

	// Token: 0x060065BC RID: 26044 RVA: 0x001DD5C8 File Offset: 0x001DB7C8
	public static void GoalCompleted(int id, string type)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateGoalTrackData(id, type);
		attrDic.Set("game", attr);
		attrDic.Set("goal", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("game.goal_completed", attrDic);
	}

	// Token: 0x060065BD RID: 26045 RVA: 0x001DD610 File Offset: 0x001DB810
	public static void FlashOfferPopupClose(string closeAction, string actionTrigger, int missingGems, bool firstTime)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic3.SetValue("show_first_time", firstTime);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gems_missing", missingGems);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.flash_offer_popup_close", attrDic);
	}

	// Token: 0x060065BE RID: 26046 RVA: 0x001DD698 File Offset: 0x001DB898
	public static void NoMoreGoldPopupClose(string closeAction, string actionTrigger, int missingGold)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gold_missing", missingGold);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.not_enough_gold_popup_close", attrDic);
	}

	// Token: 0x060065BF RID: 26047 RVA: 0x001DD714 File Offset: 0x001DB914
	public static void NoMoreGemsPopupClose(string closeAction, string actionTrigger, int missingGems)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("close_action", closeAction);
		attrDic3.SetValue("action_triggered", actionTrigger);
		attrDic.Set("popup", attrDic3);
		attrDic2["resources"].AsDic.SetValue("gems_missing", missingGems);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.not_enough_gems_popup_close", attrDic);
	}

	// Token: 0x060065C0 RID: 26048 RVA: 0x001DD790 File Offset: 0x001DB990
	public static void FreeGemsPopupClose(string closeAction, string source)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("close_action", closeAction);
		attrDic2.SetValue("source", source);
		attrDic.Set("popup", attrDic3);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.free_gems_popup_close", attrDic);
	}

	// Token: 0x060065C1 RID: 26049 RVA: 0x001DD7F0 File Offset: 0x001DB9F0
	public static void DailyBonusPopupClose(string source, int streak_day, int amount, string type)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		attrDic2.SetValue("streak_day", streak_day);
		AttrDic attrDic3 = EventTrackerHelper.CreateOperationTrackData((long)amount, source, string.Empty);
		attrDic3.SetValue("type", type);
		attrDic.Set("game", attrDic2);
		attrDic.Set("operation", attrDic3);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.daily_bonus_popup_close", attrDic);
	}

	// Token: 0x060065C2 RID: 26050 RVA: 0x001DD858 File Offset: 0x001DBA58
	public static void PopupUpgradeEvolveStart(int time, int price_gems, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateTrackData();
		attrDic2.SetValue("time", Mathf.Max(0, time));
		attrDic2.SetValue("price_gems", price_gems);
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("evolve", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.dragon_evolve_start", attrDic);
	}

	// Token: 0x060065C3 RID: 26051 RVA: 0x001DD8E0 File Offset: 0x001DBAE0
	public static void PopupUpgradeEvolveEnd(bool speed_up, int remaining_time, int gems_paid, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateTrackData();
		attrDic2.SetValue("speed_up", speed_up);
		attrDic2.SetValue("remaining_time", Mathf.Max(0, remaining_time));
		attrDic2.SetValue("gems_paid", gems_paid);
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("evolve", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.dragon_evolve_end", attrDic);
	}

	// Token: 0x060065C4 RID: 26052 RVA: 0x001DD974 File Offset: 0x001DBB74
	public static void TournamentEndReward(string rewardType, int amount, string rewardSubType, string category, int ranking)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateTournamentTrackData(rewardType, amount, rewardSubType, category, ranking);
		attrDic.Set("tournament", attr);
		EventTrackerHelper.TrackEventWithCommandQueue("game.tournament_reward", attrDic);
	}

	// Token: 0x060065C5 RID: 26053 RVA: 0x001DD9AC File Offset: 0x001DBBAC
	public static void Funnel(string type, int step)
	{
		EventTrackerHelper.Funnel(type, step.ToString());
	}

	// Token: 0x060065C6 RID: 26054 RVA: 0x001DD9BC File Offset: 0x001DBBBC
	public static void Funnel(string type, string step)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateFunnelTrackData(type, step);
		attrDic.Set("funnel", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.funnel", attrDic);
	}

	// Token: 0x060065C7 RID: 26055 RVA: 0x001DD9F0 File Offset: 0x001DBBF0
	public static void LoginStep(string step)
	{
		string loginStepSessionUID = EventTrackerHelper.GetLoginStepSessionUID();
		if (string.IsNullOrEmpty(loginStepSessionUID))
		{
			return;
		}
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateLoginStepTrackData(loginStepSessionUID, step);
		attrDic.Set("login", attr);
		if (EventTrackerHelper.LoginStepSendUrgent)
		{
			EventTrackerHelper.TrackUrgentEventWithAnalyticQueue("login.step", attrDic);
		}
		else
		{
			EventTrackerHelper.TrackEventWithAnalyticQueue("login.step", attrDic);
		}
	}

	// Token: 0x060065C8 RID: 26056 RVA: 0x001DDA50 File Offset: 0x001DBC50
	public static void PaymentStep(string uid, string step, string result, string productId)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreatePaymentStepTrackData(uid, step, result, productId);
		attrDic.Set("payment", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("payment.step", attrDic);
	}

	// Token: 0x060065C9 RID: 26057 RVA: 0x001DDA88 File Offset: 0x001DBC88
	public static void Loading(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		attrDic.Set("stage", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.stage_loading", attrDic);
	}

	// Token: 0x060065CA RID: 26058 RVA: 0x001DDAC8 File Offset: 0x001DBCC8
	public static void StageStarted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int hitPoints, string recommendedStat, bool dragonRecommendedStats, int loadingTime, float handicap)
	{
		EventTrackerHelper.GenerateStageSession();
		EventTrackerHelper.StoreStageHP(hitPoints);
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateStageStartTrackData(hitPoints, loadingTime);
		AttrDic attrDic2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, 0, 0, EventTrackerHelper.GetStageSessionTimeStamp());
		AttrDic attr3 = EventTrackerHelper.CreateDragonStatTrackData(recommendedStat, dragonRecommendedStats);
		attrDic2.SetValue("handicap_factor", handicap);
		attrDic.Set("game", attr);
		attrDic.Set("stage_start", attr2);
		attrDic.Set("stage", attrDic2);
		attrDic.Set("dragon_stat", attr3);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.stage_started", attrDic);
	}

	// Token: 0x060065CB RID: 26059 RVA: 0x001DDB74 File Offset: 0x001DBD74
	public static void StageEnd(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isSuccess, bool exit, bool restart, bool secret, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, bool lifeConsumed, int dragonsUsed, int skinsUsed, int enemiesKilled, int timeSpent, int lifePicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionHpCollected, int boosterCollected, bool timeOut, float handicap)
	{
		EventTrackerHelper.StageCompleted("game.stage_completed", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, handicap);
		if (stageType != "FastTrack")
		{
			if (isSuccess)
			{
				EventTrackerHelper.StageCompleted("game.stage_win", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (exit)
			{
				EventTrackerHelper.StageCompleted("game.stage_exit_pause", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (restart)
			{
				EventTrackerHelper.StageCompleted("game.stage_restart_pause", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else if (secret)
			{
				EventTrackerHelper.StageCompleted("game.stage_secret_portal", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
			else
			{
				EventTrackerHelper.StageCompleted("game.stage_lose", stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, isSuccess, exit, restart, secret, isReward, isLocked, isFirstUnlocked, isExtra, lifeConsumed, dragonsUsed, skinsUsed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, potionHpCollected, boosterCollected, timeOut, 0f);
			}
		}
	}

	// Token: 0x060065CC RID: 26060 RVA: 0x001DDD60 File Offset: 0x001DBF60
	private static void StageCompleted(string eventName, string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isSuccess, bool exit, bool restart, bool secret, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, bool lifeConsumed, int dragonsUsed, int skinsUsed, int enemiesKilled, int timeSpent, int lifePicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionHpCollected, int boosterCollected, bool timeOut, float handicap)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateStageStartTrackData(hitPoints);
		AttrDic attrDic2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, dragonsUsed, skinsUsed, EventTrackerHelper.GetStageSessionTimeStamp());
		if (eventName.Equals("game.stage_completed"))
		{
			attrDic2.SetValue("handicap_factor", handicap);
		}
		AttrDic attr3 = EventTrackerHelper.CreateStageEndTrackData(isSuccess, exit, restart, secret, lifeConsumed, enemiesKilled, timeSpent, lifePicked, hpLost, hitPoints, damageDealt, gemsCollected, redCrystalsCollected, keysCollected, 0, 0, 0, potionHpCollected, boosterCollected, timeOut);
		attrDic.Set("game", attr);
		attrDic.Set("stage_start", attr2);
		attrDic.Set("stage", attrDic2);
		attrDic.Set("stage_end", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue(eventName, attrDic);
	}

	// Token: 0x060065CD RID: 26061 RVA: 0x001DDE2C File Offset: 0x001DC02C
	public static void StageRevive(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int gemsRequired)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = new AttrDic(null);
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("gems", gemsRequired);
		attrDic2.Set("resources", attrDic3);
		attrDic.Set("game", attrDic2);
		attrDic.Set("stage", attr);
		EventTrackerHelper.TrackEventWithCommandQueue("game.revive", attrDic);
	}

	// Token: 0x060065CE RID: 26062 RVA: 0x001DDEA0 File Offset: 0x001DC0A0
	public static void StagePerformance(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int min, int max, int average)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr2 = EventTrackerHelper.CreatePerformanceTrackData((float)min, (float)max, (float)average);
		attrDic.Set("stage", attr);
		attrDic.Set("game", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.performance", attrDic);
	}

	// Token: 0x060065CF RID: 26063 RVA: 0x001DDEFC File Offset: 0x001DC0FC
	public static void FastTrackFinish(int score, bool isHighScore, int levelsCompleted, int lastLevelId, int waypointsReached, string difficulty, string reason)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateFastTrackFinishGameData(score, isHighScore, levelsCompleted, lastLevelId, waypointsReached, difficulty, reason);
		attrDic.Set("game", attr);
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("uuid", EventTrackerHelper.GetStageSessionUID());
		attrDic.Set("stage", attrDic2);
		EventTrackerHelper.TrackEventWithCommandQueue("game.fast_track_finish", attrDic);
	}

	// Token: 0x060065D0 RID: 26064 RVA: 0x001DDF5C File Offset: 0x001DC15C
	public static void DragonStageCompleted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int id, string name, int level, int levelEnd, bool levelUp, int skin, int hpLost, int hp, int damageDealt)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr2 = EventTrackerHelper.CreateDragonStageTrackData(id, name, level, levelEnd, levelUp, hpLost, hp, damageDealt, skin);
		attrDic.Set("stage", attr);
		attrDic.Set("dragon", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("game.stage_completed_dragon", attrDic);
	}

	// Token: 0x060065D1 RID: 26065 RVA: 0x001DDFC0 File Offset: 0x001DC1C0
	public static void OpenPopupStart(float requiredLife, float maxLife, int requiredDragon, string stat, bool mandatoryLife, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("required_dragon", requiredDragon);
		attrDic2.SetValue("stat", stat);
		attrDic2.SetValue("mandatory_life", mandatoryLife);
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("required_life", requiredLife);
		attrDic3.SetValue("max_life", maxLife);
		attrDic.Set("dragon", attrDic2);
		attrDic.Set("dragon_stat", attrDic3);
		attrDic.Set("stage", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.open_popup_start_level", attrDic);
	}

	// Token: 0x060065D2 RID: 26066 RVA: 0x001DE068 File Offset: 0x001DC268
	public static void ClosePopupPlay(float requiredLife, float maxLife, int requiredDragon, string stat, bool mandatoryLife, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType, string closeAction)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = new AttrDic(null);
		attrDic2.SetValue("required_dragon", requiredDragon);
		attrDic2.SetValue("stat", stat);
		attrDic2.SetValue("mandatory_life", mandatoryLife);
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("required_life", requiredLife);
		attrDic3.SetValue("max_life", maxLife);
		AttrDic attrDic4 = new AttrDic(null);
		attrDic4.SetValue("close_action", closeAction);
		attrDic.Set("dragon", attrDic2);
		attrDic.Set("dragon_stat", attrDic3);
		attrDic.Set("stage", attr);
		attrDic.Set("popup", attrDic4);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.close_popup_start_level", attrDic);
	}

	// Token: 0x060065D3 RID: 26067 RVA: 0x001DE134 File Offset: 0x001DC334
	public static void OpenPopupBuyEpisode(string episodeId, bool unlocked, int gold, int gems, bool bothRequired)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr = EventTrackerHelper.CreateBuyEpisodeTrackData(episodeId, unlocked, gold, gems, bothRequired);
		attrDic2.Set("episode", attr);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.buy_episode_popup_open", attrDic);
	}

	// Token: 0x060065D4 RID: 26068 RVA: 0x001DE180 File Offset: 0x001DC380
	public static void UnlockBoss(bool gameHasUnlockedBoss, int gameCollectedCrystals, int gameNeededCrystals, string stageId, long stageUniqueId, int stageEpisodeId, int stageNodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		attrDic2.SetValue("has_unlocked_boss", gameHasUnlockedBoss);
		attrDic2.SetValue("collected_crystals", gameCollectedCrystals);
		attrDic2.SetValue("needed_crystals", gameNeededCrystals);
		attrDic.Set("game", attrDic2);
		attrDic.Set("stage", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.unlock_boss", attrDic);
	}

	// Token: 0x060065D5 RID: 26069 RVA: 0x001DE1F8 File Offset: 0x001DC3F8
	public static void EnemyStageCompleted(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, string enemyType, int amount)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, enemyType, amount);
		AttrDic attr2 = EventTrackerHelper.CreateDragonStageTrackData(dragonId, skinId);
		attrDic.Set("stage", attr);
		attrDic.Set("dragon", attr2);
		EventTrackerHelper.TrackEventWithCommandQueue("game.stage_completed_enemy", attrDic);
	}

	// Token: 0x060065D6 RID: 26070 RVA: 0x001DE254 File Offset: 0x001DC454
	public static void LostHeartPiece(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int dragonsUsed, int skinsUsed, int checkpoint, string reason, int damage, int dragonId, int hit_points, string coordCompacts, Vector3 position, bool lastHit)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStageStartTrackData(EventTrackerHelper.GetStageSessionHP());
		AttrDic attr2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, isReward, isLocked, isFirstUnlocked, isExtra, dragonsUsed, skinsUsed, EventTrackerHelper.GetStageSessionTimeStamp());
		AttrDic attr3 = EventTrackerHelper.CreateStageEnergyLostTrackData(checkpoint, reason, damage, coordCompacts, position, lastHit);
		AttrDic attr4 = EventTrackerHelper.CreateDragonEnergyLostTrackTrackData(dragonId, hit_points);
		attrDic.Set("stage_start", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("stage_energy_lost", attr3);
		attrDic.Set("dragon", attr4);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.stage_energy_lost", attrDic);
	}

	// Token: 0x060065D7 RID: 26071 RVA: 0x001DE2F4 File Offset: 0x001DC4F4
	public static void BoosterEarned(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, string itemName, int itemUid, bool singlePlayer, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType);
		AttrDic attr3 = EventTrackerHelper.CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		AttrDic attr4 = EventTrackerHelper.CreateOperationTrackData(1L, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		attrDic.Set("operation", attr4);
		EventTrackerHelper.TrackEventWithCommandQueue("game.booster_earned", attrDic);
	}

	// Token: 0x060065D8 RID: 26072 RVA: 0x001DE390 File Offset: 0x001DC590
	public static void BoosterUsed(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkpointId, string itemName, int itemUid, bool singlePlayer)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, checkpointId);
		AttrDic attr3 = EventTrackerHelper.CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.booster_used", attrDic);
	}

	// Token: 0x060065D9 RID: 26073 RVA: 0x001DE410 File Offset: 0x001DC610
	public static void BoosterSpending(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkpointId, string itemName, int itemUid, bool singlePlayer)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateStageTrackData(stageId, stageUniqueId, EventTrackerHelper.GetStageSessionUID(), stageNodeId, stageEpisodeId, stageType, stageSubType, checkpointId);
		AttrDic attr3 = EventTrackerHelper.CreateBoosterTrackData(itemName, itemUid, (!singlePlayer) ? "MultiPlayer" : "SinglePlayer");
		attrDic.Set("game", attr);
		attrDic.Set("stage", attr2);
		attrDic.Set("booster", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.booster_spent", attrDic);
	}

	// Token: 0x060065DA RID: 26074 RVA: 0x001DE490 File Offset: 0x001DC690
	public static void OpenShop(string source, string detail)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateOriginTrackData(source, detail);
		attrDic.Set("game", attr);
		attrDic.Set("origin", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.open_shop", attrDic);
	}

	// Token: 0x060065DB RID: 26075 RVA: 0x001DE4D8 File Offset: 0x001DC6D8
	public static void OpenDailyGoal(string source)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateOriginTrackData(source, string.Empty);
		attrDic.Set("origin", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.open_goal_popup", attrDic);
	}

	// Token: 0x060065DC RID: 26076 RVA: 0x001DE510 File Offset: 0x001DC710
	public static void FacebookInvite(int num, string source)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("num_invites", num);
		attrDic2.SetValue("source", source);
		attrDic.Set("facebook", attrDic3);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("virality.facebook_invite", attrDic);
	}

	// Token: 0x060065DD RID: 26077 RVA: 0x001DE570 File Offset: 0x001DC770
	public static void BuyDragon(int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, int hard_currency, bool free)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateTransactionTrackData("dragon_buy", id.ToString(), (long)soft_currency, (long)hard_currency, free);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.dragon_buy", attrDic);
	}

	// Token: 0x060065DE RID: 26078 RVA: 0x001DE5E8 File Offset: 0x001DC7E8
	public static void LevelUpDragon(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateTransactionTrackData("dragon_level_up", id.ToString(), (long)soft_currency, 0L, false);
		AttrDic attr4 = EventTrackerHelper.CreateOperationTrackData((long)soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		attrDic.Set("operation", attr4);
		EventTrackerHelper.TrackEventWithCommandQueue("game.dragon_level_up", attrDic);
	}

	// Token: 0x060065DF RID: 26079 RVA: 0x001DE67C File Offset: 0x001DC87C
	public static void ExperienceUpDragon(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateTransactionTrackData("dragon_experience_earning", id.ToString(), (long)soft_currency, 0L, false);
		AttrDic attr4 = EventTrackerHelper.CreateOperationTrackData((long)soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("currency_transaction", attr3);
		attrDic.Set("operation", attr4);
		EventTrackerHelper.TrackEventWithCommandQueue("game.dragon_experience_earning", attrDic);
	}

	// Token: 0x060065E0 RID: 26080 RVA: 0x001DE710 File Offset: 0x001DC910
	public static void LevelUpDragonStat(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3, int soft_currency, string category, string subcategory, string statType, float currentValue, float increasedValue, float capacity, float increasedCapacity, bool recommendedValues)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, levelEnd, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateDragonStatTrackData(statType, currentValue, increasedValue, capacity, increasedCapacity, recommendedValues, 0f);
		AttrDic attr4 = EventTrackerHelper.CreateOperationTrackData((long)soft_currency, category, subcategory);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("dragon_stat", attr3);
		attrDic.Set("operation", attr4);
		EventTrackerHelper.TrackEventWithCommandQueue("game.dragon_stat_upgrade", attrDic);
	}

	// Token: 0x060065E1 RID: 26081 RVA: 0x001DE7A0 File Offset: 0x001DC9A0
	public static void EquipSkinDragon(int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		attrDic.Set("dragon", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.dragon_skin_equipped", attrDic);
	}

	// Token: 0x060065E2 RID: 26082 RVA: 0x001DE7DC File Offset: 0x001DC9DC
	public static void MultiplayerRaceLoading(int botCount)
	{
		EventTrackerHelper.GenerateStageSession();
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), false, false, botCount, 0, 0, 0, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("multiplayer", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.multiplayer_race_loading", attrDic);
	}

	// Token: 0x060065E3 RID: 26083 RVA: 0x001DE838 File Offset: 0x001DCA38
	public static void MultiplayerRaceStarted(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int loadingTime)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), friends, false, botCount, 0, 0, 0, string.Empty, loadingTime);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.multiplayer_race_started", attrDic);
	}

	// Token: 0x060065E4 RID: 26084 RVA: 0x001DE8B0 File Offset: 0x001DCAB0
	public static void MultiplayerHit(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, string reason)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr2 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), friends, false, 0, 0, 0, 0, reason);
		attrDic.Set("dragon", attr);
		attrDic.Set("multiplayer", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.multiplayer_hit", attrDic);
	}

	// Token: 0x060065E5 RID: 26085 RVA: 0x001DE910 File Offset: 0x001DCB10
	public static void MultiplayerRaceEnd(bool friends, bool exitPause, bool disconnected, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, bool exit, int botCount, int hitCount, int points, int ranking)
	{
		EventTrackerHelper.MultiplayerRaceCompleted(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, exit, botCount, hitCount, points, ranking);
		if (exitPause)
		{
			EventTrackerHelper.MultiplayerRaceExit(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, botCount, hitCount, points, ranking);
		}
		if (disconnected)
		{
			EventTrackerHelper.MultiplayerDisconnected(friends, id, name, level, skin, elementalType1, elementalType2, elementalType3, botCount, hitCount, points, ranking);
		}
	}

	// Token: 0x060065E6 RID: 26086 RVA: 0x001DE97C File Offset: 0x001DCB7C
	private static void MultiplayerRaceCompleted(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, bool exit, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), friends, exit, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.multiplayer_race_completed", attrDic);
	}

	// Token: 0x060065E7 RID: 26087 RVA: 0x001DE9F4 File Offset: 0x001DCBF4
	private static void MultiplayerRaceExit(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), friends, true, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.multiplayer_race_exit_pause", attrDic);
	}

	// Token: 0x060065E8 RID: 26088 RVA: 0x001DEA6C File Offset: 0x001DCC6C
	private static void MultiplayerDisconnected(bool friends, int id, string name, int level, int skin, string elementalType1, string elementalType2, string elementalType3, int botCount, int hitCount, int points, int ranking)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameTrackData();
		AttrDic attr2 = EventTrackerHelper.CreateDragonTrackData(id, name, level, level, skin, elementalType1, elementalType2, elementalType3);
		AttrDic attr3 = EventTrackerHelper.CreateMPTrackData(EventTrackerHelper.GetStageSessionUID(), friends, true, botCount, hitCount, points, ranking, string.Empty);
		attrDic.Set("game", attr);
		attrDic.Set("dragon", attr2);
		attrDic.Set("multiplayer", attr3);
		EventTrackerHelper.TrackEventWithCommandQueue("game.multiplayer_race_exit_disconnected", attrDic);
	}

	// Token: 0x060065E9 RID: 26089 RVA: 0x001DEAE4 File Offset: 0x001DCCE4
	public static void Gacha(ResourceData resourceData, string gachaType, string source, bool doubled)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGachaTrackData(EventTrackerHelper._gachaSessionUID, gachaType, resourceData, source, doubled);
		attrDic.Set("gacha", attr);
		EventTrackerHelper.TrackEventWithCommandQueue("game.gacha", attrDic);
	}

	// Token: 0x060065EA RID: 26090 RVA: 0x001DEB20 File Offset: 0x001DCD20
	public static void WelcomeBack(List<ResourceData> resourceData, string lastConnection)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		int val = 0;
		int val2 = 0;
		int num = 0;
		string[] array = new string[]
		{
			"booster_1_type",
			"booster_2_type",
			"booster_3_type"
		};
		string[] array2 = new string[]
		{
			"booster_1_amount",
			"booster_2_amount",
			"booster_3_amount"
		};
		string[] array3 = new string[]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};
		int[] array4 = new int[3];
		for (int i = 0; i < resourceData.Count; i++)
		{
			if (resourceData[i] != null)
			{
				GameResourcesManager.ResourceType typeResource = resourceData[i].TypeResource;
				if (typeResource != GameResourcesManager.ResourceType.GOLD)
				{
					if (typeResource != GameResourcesManager.ResourceType.GEMS)
					{
						if (typeResource == GameResourcesManager.ResourceType.BOOSTER)
						{
							array3[num] = GameData.Instance.GetItemById(resourceData[i].Type).Name;
							array4[num] = resourceData[i].Value;
							num++;
						}
					}
					else
					{
						val = resourceData[i].Value;
					}
				}
				else
				{
					val2 = resourceData[i].Value;
				}
			}
		}
		attrDic2.SetValue("date_last_connected", lastConnection);
		attrDic2.SetValue("gems_amount", val);
		attrDic2.SetValue("gold_amount", val2);
		for (int j = 0; j < array3.Length; j++)
		{
			attrDic2.SetValue(array[j], array3[j]);
			attrDic2.SetValue(array2[j], array4[j]);
		}
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithCommandQueue("game.welcome_back_popup", attrDic);
	}

	// Token: 0x060065EB RID: 26091 RVA: 0x001DECDC File Offset: 0x001DCEDC
	public static void OpenStatPopup(int dragonId, int skinId, string statType, float currentValue, int requiredValue)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateDragonStageTrackData(dragonId, skinId);
		AttrDic attr2 = EventTrackerHelper.CreateDragonStatTrackData(statType, currentValue, 0f, 0f, 0f, false, (float)requiredValue);
		attrDic.Set("dragon", attr);
		attrDic.Set("dragon_stat", attr2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.stage_stat_required_popup", attrDic);
	}

	// Token: 0x060065EC RID: 26092 RVA: 0x001DED38 File Offset: 0x001DCF38
	public static void PopupAction(string action)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateStagePopupTrackData(action);
		attrDic.Set("popup", attr);
		EventTrackerHelper.TrackEventWithAnalyticQueue("game.stage_stat_required_popup_action", attrDic);
	}

	// Token: 0x060065ED RID: 26093 RVA: 0x001DED6C File Offset: 0x001DCF6C
	public static void VideoAdShow(string source)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attrDic2 = EventTrackerHelper.CreateGameTrackData();
		attrDic2.SetValue("source", source);
		attrDic.Set("game", attrDic2);
		EventTrackerHelper.TrackEventWithAnalyticQueue("videoads.impress", attrDic);
	}

	// Token: 0x060065EE RID: 26094 RVA: 0x001DEDAC File Offset: 0x001DCFAC
	public static void VideoAdRewardEarning(GameResourcesManager.ResourceType resourceType, int amount)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		AttrDic attr = EventTrackerHelper.CreateGameRewardTrackData(resourceType, amount);
		attrDic.Set("game", attr);
		EventTrackerHelper.TrackEventWithCommandQueue("videoads.collect_reward", attrDic);
	}

	// Token: 0x060065EF RID: 26095 RVA: 0x001DEDE0 File Offset: 0x001DCFE0
	public static void MarketingLog(string source, string log)
	{
		AttrDic attrDic = EventTrackerHelper.CreateTrackData();
		attrDic.SetValue("source", source);
		attrDic.SetValue("detail", log);
		EventTrackerHelper.TrackEventWithAnalyticQueue("log.marketing", attrDic);
	}

	// Token: 0x060065F0 RID: 26096 RVA: 0x001DEE18 File Offset: 0x001DD018
	private static void GenerateStageSession()
	{
		EventTrackerHelper._stageSessionUID = RandomUtils.GetUuid("N");
		EventTrackerHelper._stageTimeStamp = TimeEx.GetTimeStamp();
	}

	// Token: 0x060065F1 RID: 26097 RVA: 0x001DEE34 File Offset: 0x001DD034
	public static string GetStageSessionUID()
	{
		return EventTrackerHelper._stageSessionUID;
	}

	// Token: 0x060065F2 RID: 26098 RVA: 0x001DEE3C File Offset: 0x001DD03C
	private static int GetStageSessionTimeStamp()
	{
		return EventTrackerHelper._stageTimeStamp;
	}

	// Token: 0x060065F3 RID: 26099 RVA: 0x001DEE44 File Offset: 0x001DD044
	private static void StoreStageHP(int hitPoints)
	{
		EventTrackerHelper._stageHitPoints = hitPoints;
	}

	// Token: 0x060065F4 RID: 26100 RVA: 0x001DEE4C File Offset: 0x001DD04C
	private static int GetStageSessionHP()
	{
		return EventTrackerHelper._stageHitPoints;
	}

	// Token: 0x060065F5 RID: 26101 RVA: 0x001DEE54 File Offset: 0x001DD054
	public static void GenerateGachaSession()
	{
		EventTrackerHelper._gachaSessionUID = RandomUtils.GetUuid("N");
	}

	// Token: 0x060065F6 RID: 26102 RVA: 0x001DEE68 File Offset: 0x001DD068
	public static void GenerateLoginStepSessionUID()
	{
		EventTrackerHelper._loginStepSessionUID = RandomUtils.GetUuid("N");
		EventTrackerHelper.LoadPrefLoginStepSendUrgent();
	}

	// Token: 0x060065F7 RID: 26103 RVA: 0x001DEE80 File Offset: 0x001DD080
	private static void LoadPrefLoginStepSendUrgent()
	{
		if (PlayerPrefs.HasKey("send_login_step_as_urgent"))
		{
			bool.TryParse(PlayerPrefs.GetString("send_login_step_as_urgent"), out EventTrackerHelper.LoginStepSendUrgent);
		}
	}

	// Token: 0x060065F8 RID: 26104 RVA: 0x001DEEB4 File Offset: 0x001DD0B4
	public static void SetPrefLoginStepSendUrgent(string value)
	{
		PlayerPrefs.SetString("send_login_step_as_urgent", value);
		PlayerPrefs.Save();
	}

	// Token: 0x060065F9 RID: 26105 RVA: 0x001DEEC8 File Offset: 0x001DD0C8
	public static string GetLoginStepSessionUID()
	{
		return EventTrackerHelper._loginStepSessionUID;
	}

	// Token: 0x060065FA RID: 26106 RVA: 0x001DEED0 File Offset: 0x001DD0D0
	public static void ClearLoginStepSessionUID()
	{
		EventTrackerHelper._loginStepSessionUID = string.Empty;
	}

	// Token: 0x060065FB RID: 26107 RVA: 0x001DEEDC File Offset: 0x001DD0DC
	private static AttrDic CreateTrackData()
	{
		return new AttrDic(null);
	}

	// Token: 0x060065FC RID: 26108 RVA: 0x001DEEE4 File Offset: 0x001DD0E4
	private static AttrDic CreateGameTrackData()
	{
		AttrDic attrDic = new AttrDic(null);
		AttrDic attrDic2 = new AttrDic(null);
		AttrDic attrDic3 = new AttrDic(null);
		if (UserState.IsValid)
		{
			attrDic2.SetValue("life", UserState.Instance.Lives);
			attrDic2.SetValue("energy_mp", 0);
			attrDic2.SetValue("gold", UserState.Instance.Coins);
			attrDic2.SetValue("gems", UserState.Instance.Gems);
			attrDic2.SetValue("keys", UserState.Instance.Keys);
			attrDic2.SetValue("crystal_red", UserState.Instance.RedCrystals);
			attrDic2.SetValue("potion_xp1", 0);
			attrDic2.SetValue("potion_xp2", 0);
			attrDic2.SetValue("potion_xp3", 0);
			attrDic2.SetValue("potion_life", UserState.Instance.GetAmountItem(8));
			attrDic3.SetValue("level", UserState.Instance.MaxLevelCompleted);
		}
		attrDic.Set("resources", attrDic2);
		attrDic.Set("basic", attrDic3);
		return attrDic;
	}

	// Token: 0x060065FD RID: 26109 RVA: 0x001DEFFC File Offset: 0x001DD1FC
	private static AttrDic CreateGameRewardTrackData(GameResourcesManager.ResourceType resourceType, int amount)
	{
		AttrDic attrDic = new AttrDic(null);
		AttrDic attrDic2 = new AttrDic(null);
		string val = string.Empty;
		switch (resourceType)
		{
		case GameResourcesManager.ResourceType.GOLD:
			val = "gold";
			break;
		case GameResourcesManager.ResourceType.GEMS:
			val = "gems";
			break;
		case GameResourcesManager.ResourceType.LIVES:
			val = "life";
			break;
		}
		if (UserState.IsValid)
		{
			attrDic2.SetValue("level", UserState.Instance.MaxLevelCompleted);
		}
		attrDic.SetValue("reward_type", val);
		attrDic.SetValue("reward_amount", amount);
		attrDic.Set("basic", attrDic2);
		return attrDic;
	}

	// Token: 0x060065FE RID: 26110 RVA: 0x001DF0A4 File Offset: 0x001DD2A4
	private static AttrDic CreateOperationTrackData(long amount, string category, string subcategory)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("category", category);
		attrDic.SetValue("subcategory", subcategory);
		return attrDic;
	}

	// Token: 0x060065FF RID: 26111 RVA: 0x001DF0E0 File Offset: 0x001DD2E0
	private static AttrDic CreateResourceTypeTrackData(string type, string subtype)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", type);
		if (!string.IsNullOrEmpty(subtype))
		{
			attrDic.SetValue("subtype", subtype);
		}
		return attrDic;
	}

	// Token: 0x06006600 RID: 26112 RVA: 0x001DF11C File Offset: 0x001DD31C
	private static AttrDic CreateEnergyEarningTransactionTrackData(string category, short amount)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("category", category);
		attrDic.SetValue("amount", amount);
		return attrDic;
	}

	// Token: 0x06006601 RID: 26113 RVA: 0x001DF14C File Offset: 0x001DD34C
	private static AttrDic CreateEnergySpendingTransactionTrackData(string category, string usedIn, short amount)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("category", category);
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("used_in", usedIn);
		return attrDic;
	}

	// Token: 0x06006602 RID: 26114 RVA: 0x001DF188 File Offset: 0x001DD388
	private static AttrDic CreateActionTrackData(string action, bool forceUpgrade)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", action);
		attrDic.SetValue("force_upgrade", forceUpgrade);
		return attrDic;
	}

	// Token: 0x06006603 RID: 26115 RVA: 0x001DF1B8 File Offset: 0x001DD3B8
	private static AttrDic CreateGoalTrackData(int id, string type)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", id);
		attrDic.SetValue("type", type);
		return attrDic;
	}

	// Token: 0x06006604 RID: 26116 RVA: 0x001DF1E8 File Offset: 0x001DD3E8
	private static AttrDic CreateShareStageTrackData(string type, int episode, int node)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", type);
		attrDic.SetValue("episode", episode);
		attrDic.SetValue("node", node);
		return attrDic;
	}

	// Token: 0x06006605 RID: 26117 RVA: 0x001DF224 File Offset: 0x001DD424
	private static AttrDic CreateShareTrackTrackData(int score, bool isHighScore, string source)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("score", score);
		attrDic.SetValue("is_high_score", isHighScore);
		attrDic.SetValue("source", source);
		return attrDic;
	}

	// Token: 0x06006606 RID: 26118 RVA: 0x001DF260 File Offset: 0x001DD460
	private static AttrDic CreateTournamentTrackData(string rewardType, int amount, string rewardSubType, string category, int ranking)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("reward_type", rewardType);
		attrDic.SetValue("reward_subtype", amount);
		attrDic.SetValue("reward_amount", rewardSubType);
		attrDic.SetValue("current_category", category);
		attrDic.SetValue("current_rank", ranking);
		return attrDic;
	}

	// Token: 0x06006607 RID: 26119 RVA: 0x001DF2B8 File Offset: 0x001DD4B8
	private static AttrDic CreateFunnelTrackData(string type, string step)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", type);
		attrDic.SetValue("step", step);
		return attrDic;
	}

	// Token: 0x06006608 RID: 26120 RVA: 0x001DF2E8 File Offset: 0x001DD4E8
	private static AttrDic CreateLoginStepTrackData(string uid, string step)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("step", step);
		return attrDic;
	}

	// Token: 0x06006609 RID: 26121 RVA: 0x001DF318 File Offset: 0x001DD518
	private static AttrDic CreatePaymentStepTrackData(string uid, string step, string result, string productId)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("step", step);
		attrDic.SetValue("result", result);
		attrDic.SetValue("product", productId);
		return attrDic;
	}

	// Token: 0x0600660A RID: 26122 RVA: 0x001DF364 File Offset: 0x001DD564
	private static AttrDic CreateLoadingTrackData(string status)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("status", status);
		return attrDic;
	}

	// Token: 0x0600660B RID: 26123 RVA: 0x001DF388 File Offset: 0x001DD588
	private static AttrDic CreateOriginTrackData(string source, string detail)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("source", source);
		if (!string.IsNullOrEmpty(detail))
		{
			attrDic.SetValue("detail", detail);
		}
		return attrDic;
	}

	// Token: 0x0600660C RID: 26124 RVA: 0x001DF3C4 File Offset: 0x001DD5C4
	private static AttrDic CreateDragonCapTrackData(bool hasEvolved, int idDragon, int tier)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("has_evolved", hasEvolved);
		attrDic.SetValue("id", idDragon);
		attrDic.SetValue("tier", tier);
		return attrDic;
	}

	// Token: 0x0600660D RID: 26125 RVA: 0x001DF400 File Offset: 0x001DD600
	private static AttrDic CreateGachaTrackData(string uid, string gachaType, ResourceData resource, string source, bool doubled)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("unique_id", uid);
		attrDic.SetValue("type", gachaType);
		attrDic.SetValue("open_source", source);
		attrDic.SetValue("amount", resource.Value);
		attrDic.SetValue("category", ResourceData.GetStringResource(resource.TypeResource));
		attrDic.SetValue("doubled", doubled);
		switch (resource.TypeResource)
		{
		case GameResourcesManager.ResourceType.BOOSTER:
			attrDic.SetValue("subcategory", GameData.Instance.GetItemById(resource.Type).Name);
			break;
		case GameResourcesManager.ResourceType.DRAGON:
		case GameResourcesManager.ResourceType.SKIN:
			attrDic.SetValue("subcategory", resource.Type.ToString());
			break;
		}
		return attrDic;
	}

	// Token: 0x0600660E RID: 26126 RVA: 0x001DF508 File Offset: 0x001DD708
	private static AttrDic CreateStagePopupTrackData(string action)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("action", action);
		return attrDic;
	}

	// Token: 0x0600660F RID: 26127 RVA: 0x001DF52C File Offset: 0x001DD72C
	private static AttrDic CreateBuyEpisodeTrackData(string episodeId, bool unlocked, int gold, int gems, bool bothRequired)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", episodeId);
		attrDic.SetValue("can_unlock", unlocked);
		attrDic.SetValue("gold_required", gold);
		attrDic.SetValue("gems_required", gems);
		attrDic.SetValue("both_mandatory", bothRequired);
		return attrDic;
	}

	// Token: 0x06006610 RID: 26128 RVA: 0x001DF584 File Offset: 0x001DD784
	private static AttrDic CreateStageStartTrackData(int hp)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("hit_points", hp);
		return attrDic;
	}

	// Token: 0x06006611 RID: 26129 RVA: 0x001DF5A8 File Offset: 0x001DD7A8
	private static AttrDic CreateStageStartTrackData(int hp, int loadingTime)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("hit_points", hp);
		attrDic.SetValue("loading_time", loadingTime);
		return attrDic;
	}

	// Token: 0x06006612 RID: 26130 RVA: 0x001DF5D8 File Offset: 0x001DD7D8
	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		return attrDic;
	}

	// Token: 0x06006613 RID: 26131 RVA: 0x001DF640 File Offset: 0x001DD840
	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		return attrDic;
	}

	// Token: 0x06006614 RID: 26132 RVA: 0x001DF6B4 File Offset: 0x001DD8B4
	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int checkPoint)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("checkpoint_id", checkPoint);
		return attrDic;
	}

	// Token: 0x06006615 RID: 26133 RVA: 0x001DF738 File Offset: 0x001DD938
	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, string enemyType, int amount)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("enemy_type", enemyType);
		attrDic.SetValue("enemy_amount", amount);
		return attrDic;
	}

	// Token: 0x06006616 RID: 26134 RVA: 0x001DF7C8 File Offset: 0x001DD9C8
	private static AttrDic CreateStageTrackData(string stageId, long stageUniqueId, string sessionUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, bool isReward, bool isLocked, bool isFirstUnlocked, bool isExtra, int dragonsUsed, int skinsUsed, int timeStamp)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", stageId);
		attrDic.SetValue("uid", stageUniqueId);
		attrDic.SetValue("uuid", sessionUniqueId);
		attrDic.SetValue("node", stageNodeId);
		attrDic.SetValue("episode", stageEpisodeId);
		attrDic.SetValue("type", stageType);
		attrDic.SetValue("subtype", stageSubType);
		attrDic.SetValue("reward", isReward);
		attrDic.SetValue("locked", isLocked);
		attrDic.SetValue("first_unlocked", isFirstUnlocked);
		attrDic.SetValue("extra", isExtra);
		attrDic.SetValue("num_dragons_used", dragonsUsed);
		attrDic.SetValue("num_skins_used", skinsUsed);
		attrDic.SetValue("start_datetime", timeStamp);
		return attrDic;
	}

	// Token: 0x06006617 RID: 26135 RVA: 0x001DF8A0 File Offset: 0x001DDAA0
	private static AttrDic CreateStageEndTrackData(bool isSuccess, bool exit, bool restart, bool secret, bool lifeConsumed, int enemiesKilled, int timeSpent, int lifesPicked, int hpLost, int hitPoints, int damageDealt, int gemsCollected, int redCrystalsCollected, int keysCollected, int potionXp1Collected, int potionXp2Collected, int potionXp3Collected, int potionHpCollected, int boosterCollected, bool timeOut)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("success", isSuccess);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("restart_pause", restart);
		attrDic.SetValue("secret_portal", secret);
		attrDic.SetValue("enemies_killed", enemiesKilled);
		attrDic.SetValue("time_spent", timeSpent);
		attrDic.SetValue("lifes_picked", lifesPicked);
		attrDic.SetValue("hp_lost", hpLost);
		attrDic.SetValue("hit_points", hitPoints);
		attrDic.SetValue("damage_dealt", damageDealt);
		attrDic.SetValue("gems_collected", gemsCollected);
		attrDic.SetValue("red_crystals_collected", redCrystalsCollected);
		attrDic.SetValue("keys_collected", keysCollected);
		attrDic.SetValue("potion_xp1_collected", potionXp1Collected);
		attrDic.SetValue("potion_xp2_collected", potionXp2Collected);
		attrDic.SetValue("potion_xp3_collected", potionXp3Collected);
		attrDic.SetValue("potion_hp_collected", potionHpCollected);
		attrDic.SetValue("boosters_collected", boosterCollected);
		attrDic.SetValue("kill_app", false);
		attrDic.SetValue("life_consumed", lifeConsumed);
		attrDic.SetValue("time_out", timeOut);
		return attrDic;
	}

	// Token: 0x06006618 RID: 26136 RVA: 0x001DF9D8 File Offset: 0x001DDBD8
	private static AttrDic CreateDragonStageTrackData(int id, string name, int level, int levelEnd, bool levelUp, int hpLost, int hp, int damageDealt, int skin)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", id);
		attrDic.SetValue("name", name);
		attrDic.SetValue("level", level);
		attrDic.SetValue("level_end", levelEnd);
		attrDic.SetValue("level_up", levelUp);
		attrDic.SetValue("hp_lost", hpLost);
		attrDic.SetValue("hit_points", hp);
		attrDic.SetValue("damage_dealt", damageDealt);
		attrDic.SetValue("skin", skin);
		return attrDic;
	}

	// Token: 0x06006619 RID: 26137 RVA: 0x001DFA68 File Offset: 0x001DDC68
	private static AttrDic CreateDragonStageTrackData(int id, int skin)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", id);
		attrDic.SetValue("skin", skin);
		return attrDic;
	}

	// Token: 0x0600661A RID: 26138 RVA: 0x001DFA98 File Offset: 0x001DDC98
	private static AttrDic CreateDragonEnergyLostTrackTrackData(int id, int hit_points)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", id);
		attrDic.SetValue("hit_points", hit_points);
		return attrDic;
	}

	// Token: 0x0600661B RID: 26139 RVA: 0x001DFAC8 File Offset: 0x001DDCC8
	private static AttrDic CreateStageEnergyLostTrackData(int checkpoint, string reason, int amount, string coordCompacts, Vector3 position, bool lastHit)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("checkpoint_id", checkpoint);
		attrDic.SetValue("reason", reason);
		attrDic.SetValue("amount", amount);
		attrDic.SetValue("compact_coords", coordCompacts);
		attrDic.SetValue("last_hit_point", lastHit);
		attrDic.SetValue("x", (int)position.x);
		attrDic.SetValue("y", (int)position.y);
		attrDic.SetValue("z", (int)position.z);
		return attrDic;
	}

	// Token: 0x0600661C RID: 26140 RVA: 0x001DFB5C File Offset: 0x001DDD5C
	private static AttrDic CreateBoosterTrackData(string name, int id, string type)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("name", name);
		attrDic.SetValue("id", id);
		attrDic.SetValue("type", type);
		return attrDic;
	}

	// Token: 0x0600661D RID: 26141 RVA: 0x001DFB98 File Offset: 0x001DDD98
	private static AttrDic CreateDragonTrackData(int id, string name, int level, int levelEnd, int skin, string elementalType1, string elementalType2, string elementalType3)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("id", id);
		attrDic.SetValue("name", name);
		attrDic.SetValue("level", level);
		attrDic.SetValue("level_end", levelEnd);
		attrDic.SetValue("skin", skin);
		attrDic.SetValue("elemental_type_1", elementalType1);
		attrDic.SetValue("elemental_type_2", elementalType2);
		attrDic.SetValue("elemental_type_3", elementalType3);
		return attrDic;
	}

	// Token: 0x0600661E RID: 26142 RVA: 0x001DFC1C File Offset: 0x001DDE1C
	private static AttrDic CreateDragonStatTrackData(string statType, bool recommendedValues)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", statType);
		attrDic.SetValue("recommended_values", recommendedValues);
		return attrDic;
	}

	// Token: 0x0600661F RID: 26143 RVA: 0x001DFC4C File Offset: 0x001DDE4C
	private static AttrDic CreateDragonStatTrackData(string statType, float currentValue, float increasedValue, float capacity, float increasedCapacity, bool recommendedValues, float requiredValue)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("type", statType);
		attrDic.SetValue("current_value", currentValue);
		attrDic.SetValue("increased_value", increasedValue);
		attrDic.SetValue("capacity", capacity);
		attrDic.SetValue("increased_capacity", increasedCapacity);
		attrDic.SetValue("required_value", requiredValue);
		attrDic.SetValue("recommended_values", recommendedValues);
		return attrDic;
	}

	// Token: 0x06006620 RID: 26144 RVA: 0x001DFCC0 File Offset: 0x001DDEC0
	private static AttrDic CreateTransactionTrackData(string category, string subcategory, long soft_currency, long hard_currency, bool free)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("category", category);
		attrDic.SetValue("subcategory", subcategory);
		attrDic.SetValue("amount_soft", soft_currency);
		attrDic.SetValue("amount_hard", hard_currency);
		attrDic.SetValue("free", free);
		return attrDic;
	}

	// Token: 0x06006621 RID: 26145 RVA: 0x001DFD18 File Offset: 0x001DDF18
	private static AttrDic CreateMPTrackData(string uid, bool friends, bool exit, int botCount, int hitCount, int points, int ranking, string reason)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("playing_with_friends", friends);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("number_of_bots", botCount);
		attrDic.SetValue("number_of_hits", hitCount);
		attrDic.SetValue("points", points);
		attrDic.SetValue("ranking", ranking);
		if (!string.IsNullOrEmpty(reason))
		{
			attrDic.SetValue("reason", reason);
		}
		return attrDic;
	}

	// Token: 0x06006622 RID: 26146 RVA: 0x001DFDA8 File Offset: 0x001DDFA8
	private static AttrDic CreateMPTrackData(string uid, bool friends, bool exit, int botCount, int hitCount, int points, int ranking, string reason, int loadingTime)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("uid", uid);
		attrDic.SetValue("playing_with_friends", friends);
		attrDic.SetValue("exit_pause", exit);
		attrDic.SetValue("number_of_bots", botCount);
		attrDic.SetValue("number_of_hits", hitCount);
		attrDic.SetValue("points", points);
		attrDic.SetValue("ranking", ranking);
		attrDic.SetValue("loading_time", loadingTime);
		if (!string.IsNullOrEmpty(reason))
		{
			attrDic.SetValue("reason", reason);
		}
		return attrDic;
	}

	// Token: 0x06006623 RID: 26147 RVA: 0x001DFE44 File Offset: 0x001DE044
	private static AttrDic CreateFastTrackFinishGameData(int score, bool isHighScore, int levelsCompleted, int lastLevelId, int waypointsReached, string difficulty, string reason)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("score", score);
		attrDic.SetValue("is_high_score", isHighScore);
		attrDic.SetValue("levels_completed", levelsCompleted);
		attrDic.SetValue("last_level_id", lastLevelId);
		attrDic.SetValue("difficulty", difficulty);
		attrDic.SetValue("reason", reason);
		AttrDic attrDic2 = new AttrDic(null);
		if (UserState.IsValid)
		{
			attrDic2.SetValue("level", UserState.Instance.MaxLevelCompleted);
			attrDic.Set("basic", attrDic2);
		}
		AttrDic attrDic3 = new AttrDic(null);
		attrDic3.SetValue("gems", waypointsReached);
		attrDic.Set("resources", attrDic3);
		return attrDic;
	}

	// Token: 0x06006624 RID: 26148 RVA: 0x001DFF00 File Offset: 0x001DE100
	private static AttrDic CreatePerformanceTrackData(float min, float max, float average)
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("fps_min", min);
		attrDic.SetValue("fps_max", max);
		attrDic.SetValue("fps_average", average);
		return attrDic;
	}

	// Token: 0x06006625 RID: 26149 RVA: 0x001DFF3C File Offset: 0x001DE13C
	private static void TrackEventWithCommandQueue(string eventId, AttrDic data)
	{
		ServiceLocator.Instance.EventTracker.TrackEvent(eventId, data, new CommandErrorDelegate(EventTrackerHelper.TrackerErrorDelegate));
	}

	// Token: 0x06006626 RID: 26150 RVA: 0x001DFF68 File Offset: 0x001DE168
	private static void TrackEventWithAnalyticQueue(string eventId, AttrDic data)
	{
		ServiceLocator.Instance.EventTracker.TrackSystemEvent(eventId, data, new CommandErrorDelegate(EventTrackerHelper.TrackerErrorDelegate));
	}

	// Token: 0x06006627 RID: 26151 RVA: 0x001DFF94 File Offset: 0x001DE194
	private static void TrackUrgentEventWithAnalyticQueue(string eventId, AttrDic data)
	{
		ServiceLocator.Instance.EventTracker.TrackUrgentSystemEvent(eventId, data, new CommandErrorDelegate(EventTrackerHelper.TrackerErrorDelegate));
	}

	// Token: 0x06006628 RID: 26152 RVA: 0x001DFFC0 File Offset: 0x001DE1C0
	private static void TrackerErrorDelegate(Command cmd, Error err, Attr resp)
	{
		if (!Error.IsNullOrEmpty(err))
		{
		}
	}

	// Token: 0x0400573F RID: 22335
	private const string GoldEarningEventName = "economy.gold_earning";

	// Token: 0x04005740 RID: 22336
	private const string GoldSpendingEventName = "economy.gold_spending";

	// Token: 0x04005741 RID: 22337
	private const string GemsEarningEventName = "economy.gems_earning";

	// Token: 0x04005742 RID: 22338
	private const string GemsSpendingEventName = "economy.gems_spending";

	// Token: 0x04005743 RID: 22339
	private const string KeysEarningEventName = "economy.keys_earning";

	// Token: 0x04005744 RID: 22340
	private const string KeysSpendingEventName = "economy.keys_spending";

	// Token: 0x04005745 RID: 22341
	private const string CrystalEarningEventName = "economy.crystal_earning";

	// Token: 0x04005746 RID: 22342
	private const string CrystalSpendingEventName = "economy.crystal_spending";

	// Token: 0x04005747 RID: 22343
	private const string PotionEarningEventName = "economy.potion_earning";

	// Token: 0x04005748 RID: 22344
	private const string PotionSpendingEventName = "economy.potion_spending";

	// Token: 0x04005749 RID: 22345
	private const string EnergyEarningEventName = "economy.energy_earning";

	// Token: 0x0400574A RID: 22346
	private const string EnergySpendingEventName = "economy.energy_spending";

	// Token: 0x0400574B RID: 22347
	private const string RateAppEventName = "game.rating";

	// Token: 0x0400574C RID: 22348
	private const string UpdateAppEventName = "game.update";

	// Token: 0x0400574D RID: 22349
	private const string GoalCompletedEventName = "game.goal_completed";

	// Token: 0x0400574E RID: 22350
	private const string TournamentRewardEventName = "game.tournament_reward";

	// Token: 0x0400574F RID: 22351
	private const string FunnelEventName = "game.funnel";

	// Token: 0x04005750 RID: 22352
	private const string LoginStepEventName = "login.step";

	// Token: 0x04005751 RID: 22353
	private const string PaymentStepEventName = "payment.step";

	// Token: 0x04005752 RID: 22354
	private const string LoadingEventName = "game.stage_loading";

	// Token: 0x04005753 RID: 22355
	private const string StageStartedEventName = "game.stage_started";

	// Token: 0x04005754 RID: 22356
	private const string StageCompletedEventName = "game.stage_completed";

	// Token: 0x04005755 RID: 22357
	private const string StageWinEventName = "game.stage_win";

	// Token: 0x04005756 RID: 22358
	private const string StageExitPauseEventName = "game.stage_exit_pause";

	// Token: 0x04005757 RID: 22359
	private const string StageRestartPauseEventName = "game.stage_restart_pause";

	// Token: 0x04005758 RID: 22360
	private const string StageSecretPortalEventName = "game.stage_secret_portal";

	// Token: 0x04005759 RID: 22361
	private const string StageLoseEventName = "game.stage_lose";

	// Token: 0x0400575A RID: 22362
	private const string StageReviveEventName = "game.revive";

	// Token: 0x0400575B RID: 22363
	private const string StagePerformanceEventName = "game.performance";

	// Token: 0x0400575C RID: 22364
	private const string StageCompletedDragonEventName = "game.stage_completed_dragon";

	// Token: 0x0400575D RID: 22365
	private const string StageCompletedEnemyEventName = "game.stage_completed_enemy";

	// Token: 0x0400575E RID: 22366
	private const string StageEnergyLostEventName = "game.stage_energy_lost";

	// Token: 0x0400575F RID: 22367
	private const string StageStatPopupEventName = "game.stage_stat_required_popup";

	// Token: 0x04005760 RID: 22368
	private const string StageStatPopupActionEventName = "game.stage_stat_required_popup_action";

	// Token: 0x04005761 RID: 22369
	private const string MPRaceLoadingEventName = "game.multiplayer_race_loading";

	// Token: 0x04005762 RID: 22370
	private const string MPRaceStartedEventName = "game.multiplayer_race_started";

	// Token: 0x04005763 RID: 22371
	private const string MPRaceHitEventName = "game.multiplayer_hit";

	// Token: 0x04005764 RID: 22372
	private const string MPRaceCompletedEventName = "game.multiplayer_race_completed";

	// Token: 0x04005765 RID: 22373
	private const string MPExitPauseEventName = "game.multiplayer_race_exit_pause";

	// Token: 0x04005766 RID: 22374
	private const string MPExitDisconnectedEventName = "game.multiplayer_race_exit_disconnected";

	// Token: 0x04005767 RID: 22375
	private const string BoosterEarnedEventName = "game.booster_earned";

	// Token: 0x04005768 RID: 22376
	private const string BoosterUsedEventName = "game.booster_used";

	// Token: 0x04005769 RID: 22377
	private const string BoosterSpentEventName = "game.booster_spent";

	// Token: 0x0400576A RID: 22378
	private const string DragonBuyEventName = "game.dragon_buy";

	// Token: 0x0400576B RID: 22379
	private const string DragonLevelUpEventName = "game.dragon_level_up";

	// Token: 0x0400576C RID: 22380
	private const string DragonExperienceEarningEventName = "game.dragon_experience_earning";

	// Token: 0x0400576D RID: 22381
	private const string DragonStatUpgradeEventName = "game.dragon_stat_upgrade";

	// Token: 0x0400576E RID: 22382
	private const string DragonSkinEquippedEventName = "game.dragon_skin_equipped";

	// Token: 0x0400576F RID: 22383
	private const string GachaEventName = "game.gacha";

	// Token: 0x04005770 RID: 22384
	private const string WelcomeBackEventName = "game.welcome_back_popup";

	// Token: 0x04005771 RID: 22385
	private const string OpenShopEventName = "game.open_shop";

	// Token: 0x04005772 RID: 22386
	private const string OpenGoalPopupEventName = "game.open_goal_popup";

	// Token: 0x04005773 RID: 22387
	private const string OpenDragonCapPopupEventName = "game.open_cap_dragon_popup";

	// Token: 0x04005774 RID: 22388
	private const string LinkExternalPlatformEventName = "game.link_external_platfrom";

	// Token: 0x04005775 RID: 22389
	private const string OpenRankingScreenEventName = "game.open_popup_ranking_screen";

	// Token: 0x04005776 RID: 22390
	private const string VideoAdsShowEventName = "videoads.impress";

	// Token: 0x04005777 RID: 22391
	private const string VideoAdsEarnRewardEventName = "videoads.collect_reward";

	// Token: 0x04005778 RID: 22392
	private const string UnlockBossEventName = "game.unlock_boss";

	// Token: 0x04005779 RID: 22393
	private const string OpenStartLevelEventName = "game.open_popup_start_level";

	// Token: 0x0400577A RID: 22394
	private const string PopupPlayCloseEventName = "game.close_popup_start_level";

	// Token: 0x0400577B RID: 22395
	private const string FlashOfferPopupCloseEventName = "game.flash_offer_popup_close";

	// Token: 0x0400577C RID: 22396
	private const string OpenBuyEpisodePopupEventName = "game.buy_episode_popup_open";

	// Token: 0x0400577D RID: 22397
	private const string PopupMoreGoldCloseEventName = "game.not_enough_gold_popup_close";

	// Token: 0x0400577E RID: 22398
	private const string PopupMoreGemsCloseEventName = "game.not_enough_gems_popup_close";

	// Token: 0x0400577F RID: 22399
	private const string PopupFreeGemsCloseEventName = "game.free_gems_popup_close";

	// Token: 0x04005780 RID: 22400
	private const string BoostDragonEventName = "game.dragon_stat_boost_purchased";

	// Token: 0x04005781 RID: 22401
	private const string PopupDailyBonusCloseEventName = "game.daily_bonus_popup_close";

	// Token: 0x04005782 RID: 22402
	private const string PopupUpgradeEvolveStartEventName = "game.dragon_evolve_start";

	// Token: 0x04005783 RID: 22403
	private const string PopupUpgradeEvolveEndEventName = "game.dragon_evolve_end";

	// Token: 0x04005784 RID: 22404
	private const string HavingFunEventName = "game.having_fun_popup_close";

	// Token: 0x04005785 RID: 22405
	private const string ShareEventName = "virality.share_sent";

	// Token: 0x04005786 RID: 22406
	private const string FacebookInviteEventName = "virality.facebook_invite";

	// Token: 0x04005787 RID: 22407
	private const string MarketingLogEventName = "log.marketing";

	// Token: 0x04005788 RID: 22408
	private const string GameFieldName = "game";

	// Token: 0x04005789 RID: 22409
	private const string BasicFieldName = "basic";

	// Token: 0x0400578A RID: 22410
	private const string OperationFieldName = "operation";

	// Token: 0x0400578B RID: 22411
	private const string ResourcesFieldName = "resources";

	// Token: 0x0400578C RID: 22412
	private const string ResourceFieldName = "resource";

	// Token: 0x0400578D RID: 22413
	private const string EnergyTransactionFieldName = "energy_transaction";

	// Token: 0x0400578E RID: 22414
	private const string DragonFieldName = "dragon";

	// Token: 0x0400578F RID: 22415
	private const string GachaFieldName = "gacha";

	// Token: 0x04005790 RID: 22416
	private const string PopUpFieldName = "popup";

	// Token: 0x04005791 RID: 22417
	private const string OfferFieldName = "offer";

	// Token: 0x04005792 RID: 22418
	private const string CurrencyTransactionFieldName = "currency_transaction";

	// Token: 0x04005793 RID: 22419
	private const string MultiplayerFieldName = "multiplayer";

	// Token: 0x04005794 RID: 22420
	private const string FacebookFieldName = "facebook";

	// Token: 0x04005795 RID: 22421
	private const string LifeFieldName = "life";

	// Token: 0x04005796 RID: 22422
	private const string EnergyFieldName = "energy_mp";

	// Token: 0x04005797 RID: 22423
	private const string GoldFieldName = "gold";

	// Token: 0x04005798 RID: 22424
	private const string GoldRequiredFieldName = "gold_required";

	// Token: 0x04005799 RID: 22425
	private const string GemsFieldName = "gems";

	// Token: 0x0400579A RID: 22426
	private const string GemsRequiredFieldName = "gems_required";

	// Token: 0x0400579B RID: 22427
	private const string KeysFieldName = "keys";

	// Token: 0x0400579C RID: 22428
	private const string CrystalRedFieldName = "crystal_red";

	// Token: 0x0400579D RID: 22429
	private const string PotionXP1FieldName = "potion_xp1";

	// Token: 0x0400579E RID: 22430
	private const string PotionXP2FieldName = "potion_xp2";

	// Token: 0x0400579F RID: 22431
	private const string PotionXP3FieldName = "potion_xp3";

	// Token: 0x040057A0 RID: 22432
	private const string PotionLifeFieldName = "potion_life";

	// Token: 0x040057A1 RID: 22433
	private const string SoftCurrencyFieldName = "soft_currency";

	// Token: 0x040057A2 RID: 22434
	private const string AmountSoftCurrencyFieldName = "amount_soft";

	// Token: 0x040057A3 RID: 22435
	private const string HardCurrencyFieldName = "hard_currency";

	// Token: 0x040057A4 RID: 22436
	private const string AmountHardCurrencyFieldName = "amount_hard";

	// Token: 0x040057A5 RID: 22437
	private const string FreeFieldName = "free";

	// Token: 0x040057A6 RID: 22438
	private const string EvolveFieldName = "evolve";

	// Token: 0x040057A7 RID: 22439
	private const string ClickPointName = "click_point";

	// Token: 0x040057A8 RID: 22440
	private const string ExternalSourceName = "external_source";

	// Token: 0x040057A9 RID: 22441
	private const string UniqueIdFieldName = "unique_id";

	// Token: 0x040057AA RID: 22442
	private const string AmountFieldName = "amount";

	// Token: 0x040057AB RID: 22443
	private const string CategoryFieldName = "category";

	// Token: 0x040057AC RID: 22444
	private const string UsedInFieldName = "used_in";

	// Token: 0x040057AD RID: 22445
	private const string SubcategoryFieldName = "subcategory";

	// Token: 0x040057AE RID: 22446
	private const string TypeFieldName = "type";

	// Token: 0x040057AF RID: 22447
	private const string StreakDayFieldName = "streak_day";

	// Token: 0x040057B0 RID: 22448
	private const string SubTypeFieldName = "subtype";

	// Token: 0x040057B1 RID: 22449
	private const string DoubledFieldName = "doubled";

	// Token: 0x040057B2 RID: 22450
	private const string IdFieldName = "id";

	// Token: 0x040057B3 RID: 22451
	private const string StepFieldName = "step";

	// Token: 0x040057B4 RID: 22452
	private const string ResultFieldName = "result";

	// Token: 0x040057B5 RID: 22453
	private const string ProductFieldName = "product";

	// Token: 0x040057B6 RID: 22454
	private const string StatusFieldName = "status";

	// Token: 0x040057B7 RID: 22455
	private const string SourceFieldName = "source";

	// Token: 0x040057B8 RID: 22456
	private const string OpenSourceFieldName = "open_source";

	// Token: 0x040057B9 RID: 22457
	private const string DetailFieldName = "detail";

	// Token: 0x040057BA RID: 22458
	private const string ActionFieldName = "action";

	// Token: 0x040057BB RID: 22459
	private const string GameActionFieldName = "game_action";

	// Token: 0x040057BC RID: 22460
	private const string ForceUpgradeFieldName = "force_upgrade";

	// Token: 0x040057BD RID: 22461
	private const string GoalFieldName = "goal";

	// Token: 0x040057BE RID: 22462
	private const string TournamentFieldName = "tournament";

	// Token: 0x040057BF RID: 22463
	private const string RewardTypeFieldName = "reward_type";

	// Token: 0x040057C0 RID: 22464
	private const string RewardSubTypeFieldName = "reward_subtype";

	// Token: 0x040057C1 RID: 22465
	private const string RewardAmountFieldName = "reward_amount";

	// Token: 0x040057C2 RID: 22466
	private const string CurrentCategoryFieldName = "current_category";

	// Token: 0x040057C3 RID: 22467
	private const string CurrentRankFieldName = "current_rank";

	// Token: 0x040057C4 RID: 22468
	private const string FunnelFieldName = "funnel";

	// Token: 0x040057C5 RID: 22469
	private const string LoginFieldName = "login";

	// Token: 0x040057C6 RID: 22470
	private const string PaymentFieldName = "payment";

	// Token: 0x040057C7 RID: 22471
	private const string LoadingFieldName = "loading";

	// Token: 0x040057C8 RID: 22472
	private const string OriginFieldName = "origin";

	// Token: 0x040057C9 RID: 22473
	private const string MaxLevelRequiredFieldName = "number_max_level_required";

	// Token: 0x040057CA RID: 22474
	private const string MaxLevelFieldName = "max_level";

	// Token: 0x040057CB RID: 22475
	private const string EvolutionTimeFieldName = "time";

	// Token: 0x040057CC RID: 22476
	private const string EvolutionPriceGemsFieldName = "price_gems";

	// Token: 0x040057CD RID: 22477
	private const string EvolutionSpeedUpFieldName = "speed_up";

	// Token: 0x040057CE RID: 22478
	private const string EvolutionRemainingTimeFieldName = "remaining_time";

	// Token: 0x040057CF RID: 22479
	private const string EvolutionGemsPaidFieldName = "gems_paid";

	// Token: 0x040057D0 RID: 22480
	private const string HaveFunFieldName = "have_fun";

	// Token: 0x040057D1 RID: 22481
	private const string ProgressiveInviteEventName = "virality.invite_reward_received";

	// Token: 0x040057D2 RID: 22482
	private const string ProgressiveInviteRewardFieldCategory = "reward";

	// Token: 0x040057D3 RID: 22483
	private const string ProgressiveInviteStepFieldName = "step";

	// Token: 0x040057D4 RID: 22484
	private const string ProgressiveInviteGemsFieldName = "gems";

	// Token: 0x040057D5 RID: 22485
	private const string ProgressiveInviteGoldFieldName = "gold";

	// Token: 0x040057D6 RID: 22486
	private const string ProgressiveInviteSkinFieldName = "skin_id";

	// Token: 0x040057D7 RID: 22487
	private const string ProgressiveInviteDragonFieldName = "dragon_id";

	// Token: 0x040057D8 RID: 22488
	private const string CloseActionFieldName = "close_action";

	// Token: 0x040057D9 RID: 22489
	private const string ActionTriggeredFieldName = "action_triggered";

	// Token: 0x040057DA RID: 22490
	private const string ShowFirstTime = "show_first_time";

	// Token: 0x040057DB RID: 22491
	private const string GemsMissingFieldName = "gems_missing";

	// Token: 0x040057DC RID: 22492
	private const string GoldMissingFieldName = "gold_missing";

	// Token: 0x040057DD RID: 22493
	private const string DateLastConnectedFieldName = "date_last_connected";

	// Token: 0x040057DE RID: 22494
	private const string GemsAmountFieldName = "gems_amount";

	// Token: 0x040057DF RID: 22495
	private const string GoldAmountFieldName = "gold_amount";

	// Token: 0x040057E0 RID: 22496
	private const string Booster1TypeFieldName = "booster_1_type";

	// Token: 0x040057E1 RID: 22497
	private const string Booster2TypeFieldName = "booster_2_type";

	// Token: 0x040057E2 RID: 22498
	private const string Booster3TypeFieldName = "booster_3_type";

	// Token: 0x040057E3 RID: 22499
	private const string Booster1AmountFieldName = "booster_1_amount";

	// Token: 0x040057E4 RID: 22500
	private const string Booster2AmountFieldName = "booster_2_amount";

	// Token: 0x040057E5 RID: 22501
	private const string Booster3AmountFieldName = "booster_3_amount";

	// Token: 0x040057E6 RID: 22502
	private const string StageStartFieldName = "stage_start";

	// Token: 0x040057E7 RID: 22503
	private const string StageFieldName = "stage";

	// Token: 0x040057E8 RID: 22504
	private const string StageEndFieldName = "stage_end";

	// Token: 0x040057E9 RID: 22505
	private const string StageEnergyLostFieldName = "stage_energy_lost";

	// Token: 0x040057EA RID: 22506
	private const string HPFieldName = "hit_points";

	// Token: 0x040057EB RID: 22507
	private const string LoadingTimeFieldName = "loading_time";

	// Token: 0x040057EC RID: 22508
	private const string UIDFieldName = "uid";

	// Token: 0x040057ED RID: 22509
	private const string StageSessionUIDFieldName = "uuid";

	// Token: 0x040057EE RID: 22510
	private const string StageNodeFieldName = "node";

	// Token: 0x040057EF RID: 22511
	private const string StageEpisodeFieldName = "episode";

	// Token: 0x040057F0 RID: 22512
	private const string StageTypeFieldName = "type";

	// Token: 0x040057F1 RID: 22513
	private const string StageSubtypeFieldName = "subtype";

	// Token: 0x040057F2 RID: 22514
	private const string StageCheckpointFieldName = "checkpoint_id";

	// Token: 0x040057F3 RID: 22515
	private const string StageRewardFieldName = "reward";

	// Token: 0x040057F4 RID: 22516
	private const string StageLockedFieldName = "locked";

	// Token: 0x040057F5 RID: 22517
	private const string StageFirstUnlockedFieldName = "first_unlocked";

	// Token: 0x040057F6 RID: 22518
	private const string StageExtraFieldName = "extra";

	// Token: 0x040057F7 RID: 22519
	private const string StageDragonsUsedFieldName = "num_dragons_used";

	// Token: 0x040057F8 RID: 22520
	private const string StageSkinsUsedFieldName = "num_skins_used";

	// Token: 0x040057F9 RID: 22521
	private const string StageTimeFieldName = "start_datetime";

	// Token: 0x040057FA RID: 22522
	private const string StageEnemyAmountFieldName = "enemy_amount";

	// Token: 0x040057FB RID: 22523
	private const string StageEnemyTypeFieldName = "enemy_type";

	// Token: 0x040057FC RID: 22524
	private const string StageSuccesFieldName = "success";

	// Token: 0x040057FD RID: 22525
	private const string StageExitPauseFieldName = "exit_pause";

	// Token: 0x040057FE RID: 22526
	private const string StageRestartPauseFieldName = "restart_pause";

	// Token: 0x040057FF RID: 22527
	private const string StageSecretPortalFieldName = "secret_portal";

	// Token: 0x04005800 RID: 22528
	private const string StageTimeSpentFieldName = "time_spent";

	// Token: 0x04005801 RID: 22529
	private const string StageEnemiesKilledFieldName = "enemies_killed";

	// Token: 0x04005802 RID: 22530
	private const string StageLifesPickedFieldName = "lifes_picked";

	// Token: 0x04005803 RID: 22531
	private const string StageHPLostFieldName = "hp_lost";

	// Token: 0x04005804 RID: 22532
	private const string StageGemsCollectedFieldName = "gems_collected";

	// Token: 0x04005805 RID: 22533
	private const string StageRedCrystalsCollectedFieldName = "red_crystals_collected";

	// Token: 0x04005806 RID: 22534
	private const string StageKeysCollectedFieldName = "keys_collected";

	// Token: 0x04005807 RID: 22535
	private const string StagePotionXP1FieldName = "potion_xp1_collected";

	// Token: 0x04005808 RID: 22536
	private const string StagePotionXP2FieldName = "potion_xp2_collected";

	// Token: 0x04005809 RID: 22537
	private const string StagePotionXP3FieldName = "potion_xp3_collected";

	// Token: 0x0400580A RID: 22538
	private const string StagePotionHPFieldName = "potion_hp_collected";

	// Token: 0x0400580B RID: 22539
	private const string StageBoosterCollectedFieldName = "boosters_collected";

	// Token: 0x0400580C RID: 22540
	private const string StageDamageDealtFieldName = "damage_dealt";

	// Token: 0x0400580D RID: 22541
	private const string StageKillAppFieldName = "kill_app";

	// Token: 0x0400580E RID: 22542
	private const string StageWithFriendsFieldName = "playing_with_friends";

	// Token: 0x0400580F RID: 22543
	private const string StageBotCountFieldName = "number_of_bots";

	// Token: 0x04005810 RID: 22544
	private const string StageHitCountFieldName = "number_of_hits";

	// Token: 0x04005811 RID: 22545
	private const string StagePointsFieldName = "points";

	// Token: 0x04005812 RID: 22546
	private const string StageBoosterUserFieldName = "booster_used";

	// Token: 0x04005813 RID: 22547
	private const string StageRankingFieldName = "ranking";

	// Token: 0x04005814 RID: 22548
	private const string StageLifeConsumed = "life_consumed";

	// Token: 0x04005815 RID: 22549
	private const string StageTimeOut = "time_out";

	// Token: 0x04005816 RID: 22550
	private const string NameFieldName = "name";

	// Token: 0x04005817 RID: 22551
	private const string LevelFieldName = "level";

	// Token: 0x04005818 RID: 22552
	private const string LevelEndFieldName = "level_end";

	// Token: 0x04005819 RID: 22553
	private const string LevelUpFieldName = "level_up";

	// Token: 0x0400581A RID: 22554
	private const string SkinFieldName = "skin";

	// Token: 0x0400581B RID: 22555
	private const string Elemental1FieldName = "elemental_type_1";

	// Token: 0x0400581C RID: 22556
	private const string Elemental2FieldName = "elemental_type_2";

	// Token: 0x0400581D RID: 22557
	private const string Elemental3FieldName = "elemental_type_3";

	// Token: 0x0400581E RID: 22558
	private const string BoostLevelFieldName = "boost_level";

	// Token: 0x0400581F RID: 22559
	private const string BoosterFieldName = "booster";

	// Token: 0x04005820 RID: 22560
	private const string ReasonFieldName = "reason";

	// Token: 0x04005821 RID: 22561
	private const string XCoordFieldName = "x";

	// Token: 0x04005822 RID: 22562
	private const string YCoordFieldName = "y";

	// Token: 0x04005823 RID: 22563
	private const string ZCoordFieldName = "z";

	// Token: 0x04005824 RID: 22564
	private const string LastHitFieldName = "last_hit_point";

	// Token: 0x04005825 RID: 22565
	private const string CompactCoordFieldName = "compact_coords";

	// Token: 0x04005826 RID: 22566
	private const string DragonBuyTransactionFieldName = "dragon_buy";

	// Token: 0x04005827 RID: 22567
	private const string DragonLevelUpFieldName = "dragon_level_up";

	// Token: 0x04005828 RID: 22568
	private const string DragonXPEarningFieldName = "dragon_experience_earning";

	// Token: 0x04005829 RID: 22569
	private const string DragonStatFieldName = "dragon_stat";

	// Token: 0x0400582A RID: 22570
	private const string StatCurrentValueFieldName = "current_value";

	// Token: 0x0400582B RID: 22571
	private const string StatIncreasedValueFieldName = "increased_value";

	// Token: 0x0400582C RID: 22572
	private const string StatCapacityFieldName = "capacity";

	// Token: 0x0400582D RID: 22573
	private const string StatIncreasedCapacityFieldName = "increased_capacity";

	// Token: 0x0400582E RID: 22574
	private const string StatRequiredValueFieldName = "required_value";

	// Token: 0x0400582F RID: 22575
	private const string StatRecommendedValuesFieldName = "recommended_values";

	// Token: 0x04005830 RID: 22576
	private const string FastTrackFinishEventName = "game.fast_track_finish";

	// Token: 0x04005831 RID: 22577
	private const string FieldFastTrackScore = "score";

	// Token: 0x04005832 RID: 22578
	private const string FieldFastTrackIsHighScore = "is_high_score";

	// Token: 0x04005833 RID: 22579
	private const string FieldFastTrackLevelsCompleted = "levels_completed";

	// Token: 0x04005834 RID: 22580
	private const string FieldFastTrackLastLevelId = "last_level_id";

	// Token: 0x04005835 RID: 22581
	private const string FieldFastTrackDifficulty = "difficulty";

	// Token: 0x04005836 RID: 22582
	private const string FieldHasEvolvedDragon = "has_evolved";

	// Token: 0x04005837 RID: 22583
	private const string FieldEvolvedGemsRequired = "gems_required";

	// Token: 0x04005838 RID: 22584
	private const string FieldEvolvedTier = "tier";

	// Token: 0x04005839 RID: 22585
	private const string FieldHasUnlockedBos = "has_unlocked_boss";

	// Token: 0x0400583A RID: 22586
	private const string FieldCollectedCrystals = "collected_crystals";

	// Token: 0x0400583B RID: 22587
	private const string FieldNeededCrystals = "needed_crystals";

	// Token: 0x0400583C RID: 22588
	private const string FieldDragonStatRequiredLife = "required_life";

	// Token: 0x0400583D RID: 22589
	private const string FieldDragonStatsMaxLife = "max_life";

	// Token: 0x0400583E RID: 22590
	private const string FieldDragonRequiredDragon = "required_dragon";

	// Token: 0x0400583F RID: 22591
	private const string FieldDragonMandatoryLife = "mandatory_life";

	// Token: 0x04005840 RID: 22592
	private const string FieldDragonStat = "stat";

	// Token: 0x04005841 RID: 22593
	private const string FieldPopupCloseAction = "close_action";

	// Token: 0x04005842 RID: 22594
	private const string MinFpsField = "fps_min";

	// Token: 0x04005843 RID: 22595
	private const string MaxFpsField = "fps_max";

	// Token: 0x04005844 RID: 22596
	private const string AverageFpsField = "fps_average";

	// Token: 0x04005845 RID: 22597
	private const string UserCanUnlockFieldName = "can_unlock";

	// Token: 0x04005846 RID: 22598
	private const string BothRequiredFiledName = "both_mandatory";

	// Token: 0x04005847 RID: 22599
	private const string NumInvitesFieldName = "num_invites";

	// Token: 0x04005848 RID: 22600
	private const string HandicatFieldName = "handicap_factor";

	// Token: 0x04005849 RID: 22601
	public const string LoginStepComponentsLoading = "1000";

	// Token: 0x0400584A RID: 22602
	public const string LoginStepComponentsLoaded = "1001";

	// Token: 0x0400584B RID: 22603
	public const string LoginStepGameLoading = "1002";

	// Token: 0x0400584C RID: 22604
	public const string LoginStepGameLoaded = "1003";

	// Token: 0x0400584D RID: 22605
	public const string LoginStepMainViewLoading = "1004";

	// Token: 0x0400584E RID: 22606
	public const string LoginStepMainViewLoaded = "1005";

	// Token: 0x0400584F RID: 22607
	public const string PrefLoginStepSendUrgent = "send_login_step_as_urgent";

	// Token: 0x04005850 RID: 22608
	private static string _stageSessionUID;

	// Token: 0x04005851 RID: 22609
	private static int _stageTimeStamp;

	// Token: 0x04005852 RID: 22610
	private static int _stageHitPoints;

	// Token: 0x04005853 RID: 22611
	private static string _gachaSessionUID;

	// Token: 0x04005854 RID: 22612
	private static string _loginStepSessionUID;

	// Token: 0x04005855 RID: 22613
	public static bool LoginStepSendUrgent = true;
}
