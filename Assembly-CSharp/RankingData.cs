using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

// Token: 0x02000B60 RID: 2912
public class RankingData
{
	// Token: 0x060057E2 RID: 22498 RVA: 0x0018FFD4 File Offset: 0x0018E1D4
	public static string StringGivenTournamentType(RankingType type)
	{
		string result = string.Empty;
		switch (type)
		{
		case RankingType.MP_BRONZE:
			result = "bronze";
			break;
		case RankingType.MP_SILVER:
			result = "silver";
			break;
		case RankingType.MP_GOLD:
			result = "gold";
			break;
		case RankingType.MP_PREVIOUS_BRONZE:
			result = "previous_bronze";
			break;
		case RankingType.MP_PREVIOUS_SILVER:
			result = "previous_silver";
			break;
		case RankingType.MP_PREVIOUS_GOLD:
			result = "previous_gold";
			break;
		case RankingType.MP_GLOBAL:
			result = "global";
			break;
		}
		return result;
	}

	// Token: 0x060057E3 RID: 22499 RVA: 0x00190060 File Offset: 0x0018E260
	private static int SortByScore(RankingCellData o1, RankingCellData o2)
	{
		if (o1.points < o2.points)
		{
			return 1;
		}
		if (o1.points > o2.points)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060057E4 RID: 22500 RVA: 0x0019008C File Offset: 0x0018E28C
	public int GetRankingUser(RankingType aType)
	{
		if (PlayerPrefs.HasKey("MPScore" + aType.ToString()))
		{
			return PlayerPrefs.GetInt("MPScore" + aType.ToString());
		}
		return 0;
	}

	// Token: 0x060057E5 RID: 22501 RVA: 0x001900D4 File Offset: 0x0018E2D4
	public List<RankingCellData> GetRanking(RankingType aType)
	{
		if (this._dicRankings.ContainsKey(aType))
		{
			return this._dicRankings[aType].Ranking;
		}
		return new List<RankingCellData>();
	}

	// Token: 0x060057E6 RID: 22502 RVA: 0x0019010C File Offset: 0x0018E30C
	public RankingCellData GetUserRankingData(RankingType aType)
	{
		if (this._dicRankings.ContainsKey(aType))
		{
			return this._dicRankings[aType].User;
		}
		return null;
	}

	// Token: 0x060057E7 RID: 22503 RVA: 0x00190140 File Offset: 0x0018E340
	public void SetRanking(RankingType aType, int amount)
	{
		PlayerPrefs.SetInt("MPScore" + aType.ToString(), amount);
	}

	// Token: 0x060057E8 RID: 22504 RVA: 0x00190160 File Offset: 0x0018E360
	public RankingCellData FindCellID(RankingType aType, ulong id)
	{
		RankingCellData result = null;
		List<RankingCellData> ranking = this.GetRanking(aType);
		for (int i = 0; i < ranking.Count; i++)
		{
			if (ranking[i].id == id)
			{
				result = ranking[i];
				break;
			}
		}
		return result;
	}

	// Token: 0x060057E9 RID: 22505 RVA: 0x001901B0 File Offset: 0x0018E3B0
	private void InsertRankingIfNeed(RankingType aType)
	{
		if (this.GetRanking(aType).Contains(this.GetUserRankingData(aType)))
		{
			return;
		}
		int points = this.GetRanking(aType)[this.GetRanking(aType).Count - 1].points;
		int points2 = this.GetUserRankingData(aType).points;
		if (points2 > points)
		{
			if (this.GetRanking(aType).Count >= 100)
			{
				this.GetRanking(aType).RemoveAt(this.GetRanking(aType).Count - 1);
			}
			this.GetRanking(aType).Add(this.GetUserRankingData(aType));
		}
	}

	// Token: 0x060057EA RID: 22506 RVA: 0x0019024C File Offset: 0x0018E44C
	public void UpdateRanking()
	{
		for (int i = 0; i < 12; i++)
		{
			this._dicRankings[(RankingType)i].Ranking.Sort();
		}
	}

	// Token: 0x060057EB RID: 22507 RVA: 0x00190284 File Offset: 0x0018E484
	public void SetRanking(List<RankingCellData> aList, RankingType aRanking)
	{
		if (!this._dicRankings.ContainsKey(aRanking))
		{
			this._dicRankings.Add(aRanking, new RankingElements());
		}
		this._dicRankings[aRanking].Ranking = aList;
	}

	// Token: 0x060057EC RID: 22508 RVA: 0x001902C8 File Offset: 0x0018E4C8
	public void SetRanking(RankingCellData rcd, RankingType aRanking)
	{
		if (!this._dicRankings.ContainsKey(aRanking))
		{
			this._dicRankings.Add(aRanking, new RankingElements());
		}
		this._dicRankings[aRanking].User = rcd;
	}

	// Token: 0x060057ED RID: 22509 RVA: 0x0019030C File Offset: 0x0018E50C
	public int GetUserRanking(RankingType aRanking)
	{
		return this._dicRankings[aRanking].User.position;
	}

	// Token: 0x060057EE RID: 22510 RVA: 0x00190324 File Offset: 0x0018E524
	private List<RankingCellData> ParseLeaderCellList(AttrList attList)
	{
		List<RankingCellData> list = new List<RankingCellData>();
		foreach (Attr attr in attList)
		{
			AttrDic asDic = attr.AsDic;
			list.Add(this.parseUserData(asDic));
		}
		return list;
	}

	// Token: 0x060057EF RID: 22511 RVA: 0x00190368 File Offset: 0x0018E568
	private RankingCellData parseUserData(AttrDic dic)
	{
		return new RankingCellData
		{
			id = (ulong)dic.Get("id").AsValue.ToLong(),
			name = ((!(dic.Get("name") != null)) ? "UNKNOWN" : dic.Get("name").AsValue.ToString()),
			points = dic.Get("score").AsValue.ToInt(),
			position = dic.Get("position").AsValue.ToInt(),
			levelDragon = dic.Get("level").AsValue.ToInt(),
			dragonID = dic.Get("dragon").AsValue.ToInt(),
			skinID = dic.Get("skin").AsValue.ToInt(),
			category = MPTournamentGoalData.GetCategory(dic.Get("category").AsValue.ToString()),
			promotion = dic.Get("promotion").AsValue.ToInt(),
			campaignLastNode = dic.Get("node").AsValue.ToInt(),
			fastTrackLastScoreTS = (ulong)dic.Get("last_high_score_at").AsValue.ToLong(),
			provider = dic.Get("external_provider").AsValue.ToString(),
			externalID = (ulong)dic.Get("external_id").AsValue.ToLong(),
			fake = dic.Get("fake").AsValue.ToBool()
		};
	}

	// Token: 0x060057F0 RID: 22512 RVA: 0x0019051C File Offset: 0x0018E71C
	public void StoreLastFastTrackRankings(AttrDic dic)
	{
		PlayerPrefs.SetString("stored_fast_track_ranking", new JsonAttrSerializer().SerializeString(dic));
	}

	// Token: 0x060057F1 RID: 22513 RVA: 0x00190534 File Offset: 0x0018E734
	public void LoadStoredFastTrackData()
	{
		if (!PlayerPrefs.HasKey("stored_fast_track_ranking"))
		{
			return;
		}
		AttrDic asDic = new JsonAttrParser().ParseString(PlayerPrefs.GetString("stored_fast_track_ranking")).AsDic;
		this.LoadRankingData(asDic, RankingType.FAST_TRACK_FRIENDS);
	}

	// Token: 0x060057F2 RID: 22514 RVA: 0x00190574 File Offset: 0x0018E774
	public void LoadMPRankingData(string text)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(text).AsDic["tournament_leaderboard"].AsDic;
		AttrList asList = asDic.AsList;
		this.LoadRankingData(asList[0].AsDic, RankingType.MP_GLOBAL);
		this.LoadRankingData(asList[1].AsDic, RankingType.MP_BRONZE);
		this.LoadRankingData(asList[2].AsDic, RankingType.MP_SILVER);
		this.LoadRankingData(asList[3].AsDic, RankingType.MP_GOLD);
		this.LoadRankingData(asList[4].AsDic, RankingType.MP_PREVIOUS_BRONZE);
		this.LoadRankingData(asList[5].AsDic, RankingType.MP_PREVIOUS_SILVER);
		this.LoadRankingData(asList[6].AsDic, RankingType.MP_PREVIOUS_GOLD);
	}

	// Token: 0x060057F3 RID: 22515 RVA: 0x00190630 File Offset: 0x0018E830
	public void LoadSocialRanking(string text)
	{
		AttrDic asDic = new JsonAttrParser().ParseString(text).AsDic;
		this.LoadRankingData(asDic["multiplayer"].AsDic["global"].AsDic, RankingType.MP_GLOBAL);
		this.LoadRankingData(asDic["multiplayer"].AsDic["friends"].AsDic, RankingType.MP_GLOBAL_FRIENDS);
		this.LoadRankingData(asDic["campaign"].AsDic["global"].AsDic, RankingType.CAMPAIGN);
		this.LoadRankingData(asDic["campaign"].AsDic["friends"].AsDic, RankingType.CAMPAIGN_FRIENDS);
		this.LoadRankingData(asDic["fast_track"].AsDic["global"].AsDic, RankingType.FAST_TRACK);
		this.LoadRankingData(asDic["fast_track"].AsDic["friends"].AsDic, RankingType.FAST_TRACK_FRIENDS);
		this.StoreLastFastTrackRankings(asDic["fast_track"].AsDic["friends"].AsDic);
	}

	// Token: 0x060057F4 RID: 22516 RVA: 0x0019075C File Offset: 0x0018E95C
	public void LoadRankingData(AttrDic dic, RankingType type)
	{
		AttrDic asDic = dic.Get("ranking").AsDic;
		List<RankingCellData> aList = this.ParseLeaderCellList(asDic.AsList);
		this.SetRanking(aList, type);
		if (dic.ContainsKey("user"))
		{
			AttrDic asDic2 = dic.Get("user").AsDic;
			this.SetRanking(this.parseUserData(asDic2), type);
		}
	}

	// Token: 0x060057F5 RID: 22517 RVA: 0x001907C0 File Offset: 0x0018E9C0
	private static bool IsRankingLast(RankingType type)
	{
		return type == RankingType.MP_PREVIOUS_GOLD || type == RankingType.MP_PREVIOUS_BRONZE || type == RankingType.MP_PREVIOUS_SILVER;
	}

	// Token: 0x060057F6 RID: 22518 RVA: 0x001907D8 File Offset: 0x0018E9D8
	private static bool IsRankingActual(RankingType type)
	{
		return type == RankingType.MP_GOLD || type == RankingType.MP_BRONZE || type == RankingType.MP_SILVER;
	}

	// Token: 0x04004965 RID: 18789
	private const string storedFastTrackKey = "stored_fast_track_ranking";

	// Token: 0x04004966 RID: 18790
	private Dictionary<RankingType, RankingElements> _dicRankings = new Dictionary<RankingType, RankingElements>();

	// Token: 0x04004967 RID: 18791
	private string lastTouramentId;
}
