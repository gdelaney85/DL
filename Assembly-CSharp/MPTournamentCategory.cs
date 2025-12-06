using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B43 RID: 2883
public class MPTournamentCategory
{
	// Token: 0x06005680 RID: 22144 RVA: 0x00187AB4 File Offset: 0x00185CB4
	public MPTournamentCategory(AttrDic node)
	{
		this.ID = node["id"].AsValue.ToString();
		this.CategName = node["tid_name"].AsValue.ToString();
		this.CategIcon = node["image"].AsValue.ToString();
		this.PromoAmount = node["promoting_players"].AsValue.ToFloat();
		this.DemoAmount = node["demoting_players"].AsValue.ToFloat();
		this.GoldMultiplier = node["gold_multiplier"].AsValue.ToInt();
		this.GemPercentage = node["gem_percentage"].AsValue.ToFloat();
		AttrList asList = node["tournament_rewards"].AsDic["rewards"].AsList;
		this.listPosRewards = new List<PosReward>();
		foreach (Attr attr in asList)
		{
			PosReward item = new PosReward(attr.AsDic);
			this.listPosRewards.Add(item);
		}
	}

	// Token: 0x17000A56 RID: 2646
	// (get) Token: 0x06005682 RID: 22146 RVA: 0x00187BF0 File Offset: 0x00185DF0
	// (set) Token: 0x06005681 RID: 22145 RVA: 0x00187BE4 File Offset: 0x00185DE4
	public string ID { get; private set; }

	// Token: 0x17000A57 RID: 2647
	// (get) Token: 0x06005684 RID: 22148 RVA: 0x00187C04 File Offset: 0x00185E04
	// (set) Token: 0x06005683 RID: 22147 RVA: 0x00187BF8 File Offset: 0x00185DF8
	public string CategName { get; private set; }

	// Token: 0x17000A58 RID: 2648
	// (get) Token: 0x06005686 RID: 22150 RVA: 0x00187C18 File Offset: 0x00185E18
	// (set) Token: 0x06005685 RID: 22149 RVA: 0x00187C0C File Offset: 0x00185E0C
	public string CategIcon { get; private set; }

	// Token: 0x17000A59 RID: 2649
	// (get) Token: 0x06005688 RID: 22152 RVA: 0x00187C2C File Offset: 0x00185E2C
	// (set) Token: 0x06005687 RID: 22151 RVA: 0x00187C20 File Offset: 0x00185E20
	public float PromoAmount { get; private set; }

	// Token: 0x17000A5A RID: 2650
	// (get) Token: 0x0600568A RID: 22154 RVA: 0x00187C40 File Offset: 0x00185E40
	// (set) Token: 0x06005689 RID: 22153 RVA: 0x00187C34 File Offset: 0x00185E34
	public float DemoAmount { get; private set; }

	// Token: 0x17000A5B RID: 2651
	// (get) Token: 0x0600568C RID: 22156 RVA: 0x00187C54 File Offset: 0x00185E54
	// (set) Token: 0x0600568B RID: 22155 RVA: 0x00187C48 File Offset: 0x00185E48
	public int GoldMultiplier { get; private set; }

	// Token: 0x17000A5C RID: 2652
	// (get) Token: 0x0600568E RID: 22158 RVA: 0x00187C68 File Offset: 0x00185E68
	// (set) Token: 0x0600568D RID: 22157 RVA: 0x00187C5C File Offset: 0x00185E5C
	public float GemPercentage { get; private set; }

	// Token: 0x17000A5D RID: 2653
	// (get) Token: 0x06005690 RID: 22160 RVA: 0x00187C7C File Offset: 0x00185E7C
	// (set) Token: 0x0600568F RID: 22159 RVA: 0x00187C70 File Offset: 0x00185E70
	public List<PosReward> listPosRewards { get; set; }

	// Token: 0x06005691 RID: 22161 RVA: 0x00187C84 File Offset: 0x00185E84
	public PosReward GetPosReward(int positionInRanking)
	{
		int num = 9999;
		for (int i = 0; i < this.listPosRewards.Count; i++)
		{
			if (this.listPosRewards[i].To >= positionInRanking && this.listPosRewards[i].From <= positionInRanking)
			{
				num = i;
				break;
			}
		}
		if (num == 9999)
		{
			return null;
		}
		return this.listPosRewards[num];
	}

	// Token: 0x06005692 RID: 22162 RVA: 0x00187D04 File Offset: 0x00185F04
	public int GetIndexReward(int positionInRanking)
	{
		int result = 9999;
		for (int i = 0; i < this.listPosRewards.Count; i++)
		{
			if (this.listPosRewards[i].To >= positionInRanking && this.listPosRewards[i].From <= positionInRanking)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	// Token: 0x040046FC RID: 18172
	private const string IDKey = "id";

	// Token: 0x040046FD RID: 18173
	private const string NameKey = "tid_name";

	// Token: 0x040046FE RID: 18174
	private const string ImageKey = "image";

	// Token: 0x040046FF RID: 18175
	private const string PromoKey = "promoting_players";

	// Token: 0x04004700 RID: 18176
	private const string DemoKey = "demoting_players";

	// Token: 0x04004701 RID: 18177
	private const string GoldMultKey = "gold_multiplier";

	// Token: 0x04004702 RID: 18178
	private const string GemPercKey = "gem_percentage";

	// Token: 0x04004703 RID: 18179
	private const string TournamentRewKey = "tournament_rewards";

	// Token: 0x04004704 RID: 18180
	private const string ProgressionRewKey = "progression_rewards";

	// Token: 0x04004705 RID: 18181
	private const string StreakRewKey = "streak_rewards";

	// Token: 0x04004706 RID: 18182
	private const string RewardsKey = "rewards";
}
