using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B47 RID: 2887
public class MPTournamentGoalData
{
	// Token: 0x060056BA RID: 22202 RVA: 0x00188538 File Offset: 0x00186738
	public MPTournamentGoalData(AttrDic node)
	{
		this.Rewards = new Dictionary<MPCategory, ResourceData>();
		this.Requirements = new Dictionary<MPCategory, KeyValuePair<NetworkBoosterType, int>>();
		this.ID = node["id"].AsValue.ToString();
		this.NumID = node["num_id"].AsValue.ToInt();
		this.GoalDescription = node["goal_desc"].AsValue.ToString();
		this.NotifText = node["goal_notif_text"].AsValue.ToString();
		AttrList asList = node["reward"].AsDic["reward"].AsList;
		foreach (Attr attr in asList)
		{
			KeyValuePair<string, Attr> keyValuePair = attr.AsDic.ElementAt(0);
			this.Rewards.Add(MPTournamentGoalData.GetCategory(keyValuePair.Key), new ResourceData(keyValuePair.Value.AsDic));
		}
		this.SetTypeGoal(node["requirement_type"].AsValue.ToString());
		AttrList asList2 = node["requirements"].AsDic["requirements"].AsList;
		foreach (Attr attr2 in asList2)
		{
			KeyValuePair<string, Attr> keyValuePair2 = attr2.AsDic.ElementAt(0);
			MPCategory category = MPTournamentGoalData.GetCategory(keyValuePair2.Key);
			int value = keyValuePair2.Value.AsDic["amount"].AsValue.ToInt();
			NetworkBoosterType key = NetworkBoosterType.NONE;
			if (keyValuePair2.Value.AsDic.ContainsKey("type"))
			{
				string value2 = keyValuePair2.Value.AsDic["type"].AsValue.ToString();
				if (string.IsNullOrEmpty(value2))
				{
					key = NetworkBoosterType.NONE;
				}
				else
				{
					key = (NetworkBoosterType)((int)Enum.Parse(typeof(NetworkBoosterType), value2));
				}
			}
			this.Requirements.Add(category, new KeyValuePair<NetworkBoosterType, int>(key, value));
		}
	}

	// Token: 0x17000A6A RID: 2666
	// (get) Token: 0x060056BC RID: 22204 RVA: 0x00188764 File Offset: 0x00186964
	// (set) Token: 0x060056BB RID: 22203 RVA: 0x00188758 File Offset: 0x00186958
	public string ID { get; private set; }

	// Token: 0x17000A6B RID: 2667
	// (get) Token: 0x060056BE RID: 22206 RVA: 0x00188778 File Offset: 0x00186978
	// (set) Token: 0x060056BD RID: 22205 RVA: 0x0018876C File Offset: 0x0018696C
	public int NumID { get; private set; }

	// Token: 0x17000A6C RID: 2668
	// (get) Token: 0x060056C0 RID: 22208 RVA: 0x0018878C File Offset: 0x0018698C
	// (set) Token: 0x060056BF RID: 22207 RVA: 0x00188780 File Offset: 0x00186980
	public string GoalDescription { get; private set; }

	// Token: 0x17000A6D RID: 2669
	// (get) Token: 0x060056C2 RID: 22210 RVA: 0x001887A0 File Offset: 0x001869A0
	// (set) Token: 0x060056C1 RID: 22209 RVA: 0x00188794 File Offset: 0x00186994
	public string NotifText { get; private set; }

	// Token: 0x17000A6E RID: 2670
	// (get) Token: 0x060056C4 RID: 22212 RVA: 0x001887B4 File Offset: 0x001869B4
	// (set) Token: 0x060056C3 RID: 22211 RVA: 0x001887A8 File Offset: 0x001869A8
	public Dictionary<MPCategory, KeyValuePair<NetworkBoosterType, int>> Requirements { get; private set; }

	// Token: 0x17000A6F RID: 2671
	// (get) Token: 0x060056C5 RID: 22213 RVA: 0x001887BC File Offset: 0x001869BC
	// (set) Token: 0x060056C6 RID: 22214 RVA: 0x001887C4 File Offset: 0x001869C4
	public Dictionary<MPCategory, ResourceData> Rewards { get; private set; }

	// Token: 0x17000A70 RID: 2672
	// (get) Token: 0x060056C8 RID: 22216 RVA: 0x001887DC File Offset: 0x001869DC
	// (set) Token: 0x060056C7 RID: 22215 RVA: 0x001887D0 File Offset: 0x001869D0
	public TypeTournamentGoal TypeGoal { get; private set; }

	// Token: 0x17000A71 RID: 2673
	// (get) Token: 0x060056CA RID: 22218 RVA: 0x001887F0 File Offset: 0x001869F0
	// (set) Token: 0x060056C9 RID: 22217 RVA: 0x001887E4 File Offset: 0x001869E4
	public int GoalProgress { get; set; }

	// Token: 0x17000A72 RID: 2674
	// (get) Token: 0x060056CC RID: 22220 RVA: 0x00188804 File Offset: 0x00186A04
	// (set) Token: 0x060056CB RID: 22219 RVA: 0x001887F8 File Offset: 0x001869F8
	public bool IsActive { get; set; }

	// Token: 0x17000A73 RID: 2675
	// (get) Token: 0x060056CE RID: 22222 RVA: 0x00188818 File Offset: 0x00186A18
	// (set) Token: 0x060056CD RID: 22221 RVA: 0x0018880C File Offset: 0x00186A0C
	public bool IsNotificatedCompleted { get; set; }

	// Token: 0x060056CF RID: 22223 RVA: 0x00188820 File Offset: 0x00186A20
	public string GetLocalizedDecription(MPCategory categ)
	{
		string text = Localization.Get(this.GoalDescription);
		text.Replace("{0}", this.Requirements[categ].Value.ToString());
		text.Replace("{1}", Localization.Get(this.Requirements[categ].Key.ToString()));
		return text;
	}

	// Token: 0x060056D0 RID: 22224 RVA: 0x00188894 File Offset: 0x00186A94
	public void AddProgress(MPCategory categ, int amount, NetworkBoosterType type = NetworkBoosterType.NONE)
	{
		bool flag = this.TypeGoal == TypeTournamentGoal.USE_SPEC_BOOSTER;
		if (flag && this.Requirements[categ].Key != type)
		{
			return;
		}
		this.GoalProgress += amount;
		if (this.Achieved(categ))
		{
			GameData.Instance.GetMessageData().AddNotificationTournamentGoal("NotificationDailyGoal", this.ID);
		}
	}

	// Token: 0x060056D1 RID: 22225 RVA: 0x00188900 File Offset: 0x00186B00
	public void AdminPanelAddProgress(MPCategory categ)
	{
		this.GoalProgress = this.Requirements[categ].Value;
		if (this.Achieved(categ))
		{
			GameData.Instance.GetMessageData().AddNotificationTournamentGoal("NotificationDailyGoal", this.ID);
		}
	}

	// Token: 0x060056D2 RID: 22226 RVA: 0x00188950 File Offset: 0x00186B50
	public bool Achieved(MPCategory categ)
	{
		return this.GoalProgress >= this.Requirements[categ].Value;
	}

	// Token: 0x060056D3 RID: 22227 RVA: 0x0018897C File Offset: 0x00186B7C
	public static MPCategory GetCategory(string text)
	{
		MPCategory result = MPCategory.BRONZE;
		if (text != null)
		{
			if (MPTournamentGoalData.<>f__switch$map10 == null)
			{
				MPTournamentGoalData.<>f__switch$map10 = new Dictionary<string, int>(2)
				{
					{
						"silver",
						0
					},
					{
						"gold",
						1
					}
				};
			}
			int num;
			if (MPTournamentGoalData.<>f__switch$map10.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						result = MPCategory.GOLD;
					}
				}
				else
				{
					result = MPCategory.SILVER;
				}
			}
		}
		return result;
	}

	// Token: 0x060056D4 RID: 22228 RVA: 0x001889FC File Offset: 0x00186BFC
	private void SetTypeGoal(string text)
	{
		switch (text)
		{
		case "score_points":
			this.TypeGoal = TypeTournamentGoal.SCORE_POINTS;
			break;
		case "win_races":
			this.TypeGoal = TypeTournamentGoal.WIN_RACES;
			break;
		case "win_races_row":
			this.TypeGoal = TypeTournamentGoal.WIN_RACES_ROW;
			break;
		case "use_booster":
			this.TypeGoal = TypeTournamentGoal.USE_BOOSTER;
			break;
		case "use_spec_booster":
			this.TypeGoal = TypeTournamentGoal.USE_SPEC_BOOSTER;
			break;
		}
	}

	// Token: 0x04004739 RID: 18233
	private const string IDKey = "id";

	// Token: 0x0400473A RID: 18234
	private const string NUMIDKey = "num_id";

	// Token: 0x0400473B RID: 18235
	private const string GoalDescKey = "goal_desc";

	// Token: 0x0400473C RID: 18236
	private const string RewardKey = "reward";

	// Token: 0x0400473D RID: 18237
	private const string GoalTypeKey = "requirement_type";

	// Token: 0x0400473E RID: 18238
	private const string RequirementsKey = "requirements";

	// Token: 0x0400473F RID: 18239
	private const string ReqAmountKey = "amount";

	// Token: 0x04004740 RID: 18240
	private const string ReqTypeKey = "type";

	// Token: 0x04004741 RID: 18241
	private const string NotifTextKey = "goal_notif_text";
}
