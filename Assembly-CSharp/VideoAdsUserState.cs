using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000DB8 RID: 3512
public class VideoAdsUserState
{
	// Token: 0x06006B45 RID: 27461 RVA: 0x001F6194 File Offset: 0x001F4394
	public VideoAdsUserState()
	{
		this.LastVideoTSRewardLive = 0.0;
		this.FirstVideoTSRewardResource = 0.0;
		this.DailyCountRewardLive = 0;
		this.IndexRewardResource = 0;
	}

	// Token: 0x06006B46 RID: 27462 RVA: 0x001F61D4 File Offset: 0x001F43D4
	public VideoAdsUserState(AttrDic node)
	{
		this.LastVideoTSRewardLive = node["last_video_ts_live"].AsValue.ToDouble();
		this.FirstVideoTSRewardResource = node["first_video_ts_resource"].AsValue.ToDouble();
		this.DailyCountRewardLive = node["daily_count_live"].AsValue.ToInt();
		this.IndexRewardResource = node["index_resource"].AsValue.ToInt();
	}

	// Token: 0x17000C2C RID: 3116
	// (get) Token: 0x06006B47 RID: 27463 RVA: 0x001F6254 File Offset: 0x001F4454
	// (set) Token: 0x06006B48 RID: 27464 RVA: 0x001F625C File Offset: 0x001F445C
	public double LastVideoTSRewardLive { get; private set; }

	// Token: 0x17000C2D RID: 3117
	// (get) Token: 0x06006B49 RID: 27465 RVA: 0x001F6268 File Offset: 0x001F4468
	// (set) Token: 0x06006B4A RID: 27466 RVA: 0x001F6270 File Offset: 0x001F4470
	public double FirstVideoTSRewardResource { get; private set; }

	// Token: 0x17000C2E RID: 3118
	// (get) Token: 0x06006B4B RID: 27467 RVA: 0x001F627C File Offset: 0x001F447C
	// (set) Token: 0x06006B4C RID: 27468 RVA: 0x001F6284 File Offset: 0x001F4484
	public int DailyCountRewardLive { get; private set; }

	// Token: 0x17000C2F RID: 3119
	// (get) Token: 0x06006B4D RID: 27469 RVA: 0x001F6290 File Offset: 0x001F4490
	// (set) Token: 0x06006B4E RID: 27470 RVA: 0x001F6298 File Offset: 0x001F4498
	public int IndexRewardResource { get; private set; }

	// Token: 0x06006B4F RID: 27471 RVA: 0x001F62A4 File Offset: 0x001F44A4
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("last_video_ts_live", this.LastVideoTSRewardLive);
		attrDic.SetValue("first_video_ts_resource", this.FirstVideoTSRewardResource);
		attrDic.SetValue("daily_count_live", this.DailyCountRewardLive);
		attrDic.SetValue("index_resource", this.IndexRewardResource);
		return attrDic;
	}

	// Token: 0x06006B50 RID: 27472 RVA: 0x001F6304 File Offset: 0x001F4504
	private void ResetDailyLive()
	{
		this.DailyCountRewardLive = 0;
	}

	// Token: 0x06006B51 RID: 27473 RVA: 0x001F6310 File Offset: 0x001F4510
	private void ResetLastVideoTSLive()
	{
		this.LastVideoTSRewardLive = 0.0;
	}

	// Token: 0x06006B52 RID: 27474 RVA: 0x001F6324 File Offset: 0x001F4524
	public void ResetLive()
	{
		this.ResetDailyLive();
		this.ResetLastVideoTSLive();
	}

	// Token: 0x06006B53 RID: 27475 RVA: 0x001F6334 File Offset: 0x001F4534
	private void ResetIndexResource()
	{
		this.IndexRewardResource = 0;
	}

	// Token: 0x06006B54 RID: 27476 RVA: 0x001F6340 File Offset: 0x001F4540
	private void ResetFirstVideoTSResource()
	{
		this.FirstVideoTSRewardResource = 0.0;
	}

	// Token: 0x06006B55 RID: 27477 RVA: 0x001F6354 File Offset: 0x001F4554
	public void ResetResource()
	{
		this.ResetIndexResource();
		this.ResetFirstVideoTSResource();
	}

	// Token: 0x06006B56 RID: 27478 RVA: 0x001F6364 File Offset: 0x001F4564
	public void Reset()
	{
		this.ResetResource();
		this.ResetLive();
	}

	// Token: 0x06006B57 RID: 27479 RVA: 0x001F6374 File Offset: 0x001F4574
	public bool IsVideoAdRewardLivesAvaliable(int currentLives, int minLiveRequired, int dailyMax, double deltaTime, double currentTS)
	{
		return currentLives < minLiveRequired && dailyMax > this.DailyCountRewardLive && currentTS - this.LastVideoTSRewardLive > deltaTime;
	}

	// Token: 0x06006B58 RID: 27480 RVA: 0x001F63AC File Offset: 0x001F45AC
	public void UpdateLiveReward(double thresholdTS)
	{
		if (this.LastVideoTSRewardLive < thresholdTS)
		{
			this.ResetDailyLive();
		}
	}

	// Token: 0x06006B59 RID: 27481 RVA: 0x001F63C0 File Offset: 0x001F45C0
	public ResourceData WatchVideoForLiveReward(double time)
	{
		this.LastVideoTSRewardLive = time;
		this.DailyCountRewardLive++;
		return GameData.Instance.GetVideoAdsData().RewardLive;
	}

	// Token: 0x06006B5A RID: 27482 RVA: 0x001F63F4 File Offset: 0x001F45F4
	public bool UpdateRewardResource(double time)
	{
		if (time - this.FirstVideoTSRewardResource > (double)GameData.Instance.GetVideoAdsData().CooldownRewardResources)
		{
			this.ResetResource();
			return true;
		}
		return this.IndexRewardResource < GameData.Instance.GetVideoAdsData().RewardResources.Count;
	}

	// Token: 0x06006B5B RID: 27483 RVA: 0x001F6448 File Offset: 0x001F4648
	public float VideoAdRewardResourceTimeLeft(double time)
	{
		return Mathf.Max(0f, (float)((double)GameData.Instance.GetVideoAdsData().CooldownRewardResources - (time - this.FirstVideoTSRewardResource)));
	}

	// Token: 0x06006B5C RID: 27484 RVA: 0x001F647C File Offset: 0x001F467C
	public ResourceData WatchVideoForRewardResource(double time)
	{
		List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
		if (rewardResources.Count > 0 && this.IndexRewardResource < rewardResources.Count)
		{
			if (this.IndexRewardResource == 0)
			{
				this.FirstVideoTSRewardResource = time;
			}
			ResourceData result = VideoAdsUserState.SetupReward(rewardResources[this.IndexRewardResource]);
			this.IndexRewardResource++;
			return result;
		}
		return null;
	}

	// Token: 0x06006B5D RID: 27485 RVA: 0x001F64EC File Offset: 0x001F46EC
	private static ResourceData SetupReward(ResourceData reward)
	{
		if (reward.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			return VideoAdsUserState.GetLevelReward(UserState.Instance.MaxLevelReached, GameData.Instance.GetVideoAdsLevelRewards(), GameData.Instance.GetVideoAdsData().VariabilityGold);
		}
		return reward;
	}

	// Token: 0x06006B5E RID: 27486 RVA: 0x001F6530 File Offset: 0x001F4730
	private static ResourceData GetLevelReward(int levelId, Dictionary<int, ResourceData> levelRewards, float variance)
	{
		while (!levelRewards.ContainsKey(levelId))
		{
			levelId--;
		}
		if (levelRewards.ContainsKey(levelId))
		{
			float num = (float)levelRewards[levelId].Value;
			float num2 = UnityEngine.Random.Range(-variance, variance);
			float num3 = num + num * num2;
			return new ResourceData(GameResourcesManager.ResourceType.GOLD, (int)num3, 0, 0);
		}
		return null;
	}

	// Token: 0x04005A96 RID: 23190
	private const string VideoAdLastVideoTSLiveKey = "last_video_ts_live";

	// Token: 0x04005A97 RID: 23191
	private const string VideoAdFirstVideoTSResourceKey = "first_video_ts_resource";

	// Token: 0x04005A98 RID: 23192
	private const string VideoAdDailyCountLiveKey = "daily_count_live";

	// Token: 0x04005A99 RID: 23193
	private const string VideoAdIndexResourceKey = "index_resource";
}
