using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B19 RID: 2841
public class GachaRewardsData
{
	// Token: 0x06005422 RID: 21538 RVA: 0x00180A9C File Offset: 0x0017EC9C
	public GachaRewardsData(Dictionary<int, List<GachaRewardData>> freeGacha, Dictionary<int, GachaRewardDataFirstTry> firstTryGacha)
	{
		this._gachaFreeRewards = freeGacha;
		this._gachaRewardsFirstTry = firstTryGacha;
		this.CalcWeights();
	}

	// Token: 0x06005423 RID: 21539 RVA: 0x00180ADC File Offset: 0x0017ECDC
	public void CalcWeights()
	{
		for (int i = 0; i < this._gachaFreeRewards.Count; i++)
		{
			float num = 0f;
			List<GachaRewardData> list = this._gachaFreeRewards[i];
			for (int j = 0; j < list.Count; j++)
			{
				num += list[j].Chance;
				num = Mathf.Round(num * 100f) / 100f;
				list[j].Weight = num;
			}
			this._gachaFreeWeight.Add(num);
		}
	}

	// Token: 0x06005424 RID: 21540 RVA: 0x00180B6C File Offset: 0x0017ED6C
	private int GetGachaFirstRewardBase()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.GOLD, 0, 0, 0);
		GachaRewardDataFirstTry gachaRewardDataFirstTry;
		if (this._gachaRewardsFirstTry.TryGetValue(UserState.Instance.MaxLevelReachedAnyEpisode, out gachaRewardDataFirstTry) && gachaRewardDataFirstTry != null)
		{
			resourceData = gachaRewardDataFirstTry.RewardFree;
		}
		return resourceData.Value;
	}

	// Token: 0x06005425 RID: 21541 RVA: 0x00180BB4 File Offset: 0x0017EDB4
	private float GetGachaFirstRewardVariability()
	{
		float result = 0f;
		GlobalData globalGachaByKey = GameData.Instance.GetGlobalGachaByKey("variability_gold_prize_free_gift", "0");
		if (globalGachaByKey != null)
		{
			result = globalGachaByKey.AsFloat;
		}
		return result;
	}

	// Token: 0x06005426 RID: 21542 RVA: 0x00180BEC File Offset: 0x0017EDEC
	public GachaRewardData GetFirstReward()
	{
		int num = 5;
		int gachaFirstRewardBase = this.GetGachaFirstRewardBase();
		float gachaFirstRewardVariability = this.GetGachaFirstRewardVariability();
		GlobalData globalGachaByKey = GameData.Instance.GetGlobalGachaByKey("round_gold_prize", "0");
		if (globalGachaByKey != null)
		{
			num = globalGachaByKey.AsInt;
		}
		float num2 = UnityEngine.Random.Range(-gachaFirstRewardVariability, gachaFirstRewardVariability);
		float num3 = (float)gachaFirstRewardBase * (1f + num2);
		int quantity = (int)Mathf.Round(num3 / (float)num) * num;
		return new GachaRewardData(999, 100f, new ResourceData(GameResourcesManager.ResourceType.GOLD, quantity, 0, 0), false, 0f);
	}

	// Token: 0x06005427 RID: 21543 RVA: 0x00180C70 File Offset: 0x0017EE70
	public List<GachaRewardData> GetFreeGachaRewards()
	{
		List<GachaRewardData> list = new List<GachaRewardData>();
		GachaRewardData firstReward = this.GetFirstReward();
		if (firstReward != null)
		{
			list.Add(firstReward);
		}
		for (int i = 0; i < GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number", "0").AsInt - 1; i++)
		{
			this.GetIndividualReward(ref list, i, false);
		}
		return list;
	}

	// Token: 0x06005428 RID: 21544 RVA: 0x00180CD0 File Offset: 0x0017EED0
	private void GetIndividualReward(ref List<GachaRewardData> rewards, int gachaRewardType, bool checkDuplicatedReward = false)
	{
		bool flag = false;
		List<GachaRewardData> list = this._gachaFreeRewards[gachaRewardType];
		do
		{
			float max = this._gachaFreeWeight[gachaRewardType];
			float num = Mathf.Round(UnityEngine.Random.Range(0.01f, max) * 100f) / 100f;
			float num2 = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				float num3 = num2 + 0.01f;
				float weight = list[i].Weight;
				if (num >= num3 && num <= weight)
				{
					if (checkDuplicatedReward)
					{
						if (!this.ExistsReward(rewards, list[i]))
						{
							GachaRewardData item = list[i];
							if (this.RewardIsDragonOrSkin(list[i]))
							{
								if (this.CanGetDragonSkinReward(list[i]))
								{
									item = this.GetDragonSkinReward(list[i]);
								}
								else
								{
									item = this.GetSameCostReward(list[i], rewards, gachaRewardType);
								}
							}
							rewards.Add(item);
							flag = true;
						}
					}
					else
					{
						GachaRewardData item2 = list[i];
						if (this.RewardIsDragonOrSkin(list[i]))
						{
							if (this.CanGetDragonSkinReward(list[i]))
							{
								item2 = this.GetDragonSkinReward(list[i]);
							}
							else
							{
								item2 = this.GetSameCostReward(list[i], rewards, gachaRewardType);
							}
						}
						rewards.Add(item2);
						flag = true;
					}
					break;
				}
				num2 = weight;
			}
		}
		while (!flag);
	}

	// Token: 0x06005429 RID: 21545 RVA: 0x00180E68 File Offset: 0x0017F068
	private bool ExistsReward(List<GachaRewardData> rewards, GachaRewardData currentReward)
	{
		GachaRewardData gachaRewardData = rewards.Find((GachaRewardData x) => x.Id == currentReward.Id && x.Cost == currentReward.Cost);
		return gachaRewardData != null;
	}

	// Token: 0x0600542A RID: 21546 RVA: 0x00180E9C File Offset: 0x0017F09C
	private bool RewardIsDragonOrSkin(GachaRewardData currentReward)
	{
		return currentReward.Reward.TypeResource == GameResourcesManager.ResourceType.DRAGON || currentReward.Reward.TypeResource == GameResourcesManager.ResourceType.SKIN;
	}

	// Token: 0x0600542B RID: 21547 RVA: 0x00180ECC File Offset: 0x0017F0CC
	private List<SkinsDragon> GetDragonsByTier(DragonTier tier)
	{
		List<SkinsDragon> dragonsByTier = GameData.Instance.GetDragonsByTier(tier);
		for (int i = dragonsByTier.Count - 1; i >= 0; i--)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonsByTier[i].DragonID);
			if (dragonOwnedById != null)
			{
				dragonsByTier.RemoveAt(i);
			}
		}
		return dragonsByTier;
	}

	// Token: 0x0600542C RID: 21548 RVA: 0x00180F24 File Offset: 0x0017F124
	private List<SkinsDragon> GetSkinsByTier(DragonTier tier)
	{
		List<SkinsDragon> dragonSkinsByTier = GameData.Instance.GetDragonSkinsByTier(tier);
		for (int i = dragonSkinsByTier.Count - 1; i >= 0; i--)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByTier[i].DragonID);
			if (UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByTier[i].SkinID))
			{
				dragonSkinsByTier.RemoveAt(i);
			}
		}
		return dragonSkinsByTier;
	}

	// Token: 0x0600542D RID: 21549 RVA: 0x00180F94 File Offset: 0x0017F194
	private bool CanGetDragonSkinReward(GachaRewardData currentReward)
	{
		bool result = false;
		GameResourcesManager.ResourceType typeResource = currentReward.Reward.TypeResource;
		if (typeResource != GameResourcesManager.ResourceType.DRAGON)
		{
			if (typeResource == GameResourcesManager.ResourceType.SKIN)
			{
				List<SkinsDragon> skinsByTier = this.GetSkinsByTier(currentReward.Reward.Tier);
				if (skinsByTier.Count > 0)
				{
					result = true;
				}
			}
		}
		else
		{
			List<SkinsDragon> dragonsByTier = this.GetDragonsByTier(currentReward.Reward.Tier);
			if (dragonsByTier.Count > 0)
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600542E RID: 21550 RVA: 0x00181010 File Offset: 0x0017F210
	private GachaRewardData GetDragonSkinReward(GachaRewardData currentReward)
	{
		GachaRewardData result = null;
		GameResourcesManager.ResourceType typeResource = currentReward.Reward.TypeResource;
		if (typeResource != GameResourcesManager.ResourceType.DRAGON)
		{
			if (typeResource == GameResourcesManager.ResourceType.SKIN)
			{
				List<SkinsDragon> skinsByTier = this.GetSkinsByTier(currentReward.Reward.Tier);
				if (skinsByTier.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, skinsByTier.Count);
					currentReward.Reward.SetType(skinsByTier[index].SkinUniqueID);
					result = currentReward;
				}
			}
		}
		else
		{
			List<SkinsDragon> dragonsByTier = this.GetDragonsByTier(currentReward.Reward.Tier);
			if (dragonsByTier.Count > 0)
			{
				int index2 = UnityEngine.Random.Range(0, dragonsByTier.Count);
				currentReward.Reward.SetType(dragonsByTier[index2].SkinUniqueID);
				result = currentReward;
			}
		}
		return result;
	}

	// Token: 0x0600542F RID: 21551 RVA: 0x001810D8 File Offset: 0x0017F2D8
	private GachaRewardData GetSameCostReward(GachaRewardData currentReward, List<GachaRewardData> rewards, int gachaRewardType)
	{
		List<GachaRewardData> list = this._gachaFreeRewards[gachaRewardType];
		GachaRewardData result = null;
		float cost = currentReward.Cost;
		float num = float.MaxValue;
		for (int i = 0; i < list.Count; i++)
		{
			if (!this.ExistsReward(rewards, list[i]))
			{
				float num2 = Mathf.Abs(list[i].Cost - cost);
				if (num2 < num)
				{
					if (this.RewardIsDragonOrSkin(list[i]))
					{
						if (this.CanGetDragonSkinReward(list[i]))
						{
							num = num2;
							result = this.GetDragonSkinReward(list[i]);
						}
					}
					else
					{
						num = num2;
						result = list[i];
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06005430 RID: 21552 RVA: 0x00181198 File Offset: 0x0017F398
	private int SortByCost(GachaRewardData o1, GachaRewardData o2)
	{
		if (o1.Cost > o2.Cost)
		{
			return 1;
		}
		if (o1.Cost < o2.Cost)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x04004477 RID: 17527
	private Dictionary<int, List<GachaRewardData>> _gachaFreeRewards = new Dictionary<int, List<GachaRewardData>>();

	// Token: 0x04004478 RID: 17528
	private Dictionary<int, GachaRewardDataFirstTry> _gachaRewardsFirstTry = new Dictionary<int, GachaRewardDataFirstTry>();

	// Token: 0x04004479 RID: 17529
	private List<float> _gachaFreeWeight = new List<float>();
}
