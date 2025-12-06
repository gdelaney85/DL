using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B44 RID: 2884
public class MPTournamentData
{
	// Token: 0x06005693 RID: 22163 RVA: 0x00187D6C File Offset: 0x00185F6C
	public MPTournamentData(AttrDic node)
	{
		this.ID = node["id"].AsValue.ToString();
		this.Title = node["title"].AsValue.ToString();
		this.CategoriesID = new List<string>();
		foreach (Attr attr in node["categories"].AsList)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				this.CategoriesID.Add(asList[i].AsValue.ToString());
			}
		}
		this.StartDateWeekDay = node["start_date"].AsDic["week_day"].AsValue.ToInt();
		this.StartDateTime = node["start_date"].AsDic["time"].AsValue.ToFloat();
		this.EndDateWeekDay = node["end_date"].AsDic["week_day"].AsValue.ToInt();
		this.EndDateTime = node["end_date"].AsDic["time"].AsValue.ToFloat();
		this.MessageCenterIcon = node["message_center_icon"].AsValue.ToString();
		this.MessageCenterTitle = node["message_center_title_id"].AsValue.ToString();
		this.MessageCenterPrizeDescription = node["message_center_prize_description_tid"].AsValue.ToString();
		this.MessageCenterPrizeAction = node["message_center_prize_action_tid"].AsValue.ToString();
		this.MessageCenterNoPrizeDescription = node["message_center_no_prize_description_tid"].AsValue.ToString();
		this.MessageCenterNoPrizeAction = node["message_center_no_prize_action_tid"].AsValue.ToString();
		this.Categories = new Dictionary<MPCategory, MPTournamentCategory>();
	}

	// Token: 0x17000A5E RID: 2654
	// (get) Token: 0x06005695 RID: 22165 RVA: 0x00187F88 File Offset: 0x00186188
	// (set) Token: 0x06005694 RID: 22164 RVA: 0x00187F7C File Offset: 0x0018617C
	public List<string> CategoriesID { get; set; }

	// Token: 0x17000A5F RID: 2655
	// (get) Token: 0x06005697 RID: 22167 RVA: 0x00187F9C File Offset: 0x0018619C
	// (set) Token: 0x06005696 RID: 22166 RVA: 0x00187F90 File Offset: 0x00186190
	public Dictionary<MPCategory, MPTournamentCategory> Categories { get; set; }

	// Token: 0x17000A60 RID: 2656
	// (get) Token: 0x06005699 RID: 22169 RVA: 0x00187FB0 File Offset: 0x001861B0
	// (set) Token: 0x06005698 RID: 22168 RVA: 0x00187FA4 File Offset: 0x001861A4
	public int StartDateWeekDay { get; set; }

	// Token: 0x17000A61 RID: 2657
	// (get) Token: 0x0600569B RID: 22171 RVA: 0x00187FC4 File Offset: 0x001861C4
	// (set) Token: 0x0600569A RID: 22170 RVA: 0x00187FB8 File Offset: 0x001861B8
	public float StartDateTime { get; set; }

	// Token: 0x17000A62 RID: 2658
	// (get) Token: 0x0600569D RID: 22173 RVA: 0x00187FD8 File Offset: 0x001861D8
	// (set) Token: 0x0600569C RID: 22172 RVA: 0x00187FCC File Offset: 0x001861CC
	public int EndDateWeekDay { get; set; }

	// Token: 0x17000A63 RID: 2659
	// (get) Token: 0x0600569F RID: 22175 RVA: 0x00187FEC File Offset: 0x001861EC
	// (set) Token: 0x0600569E RID: 22174 RVA: 0x00187FE0 File Offset: 0x001861E0
	public float EndDateTime { get; set; }

	// Token: 0x17000A64 RID: 2660
	// (get) Token: 0x060056A1 RID: 22177 RVA: 0x00188000 File Offset: 0x00186200
	// (set) Token: 0x060056A0 RID: 22176 RVA: 0x00187FF4 File Offset: 0x001861F4
	public string MessageCenterIcon { get; set; }

	// Token: 0x17000A65 RID: 2661
	// (get) Token: 0x060056A3 RID: 22179 RVA: 0x00188014 File Offset: 0x00186214
	// (set) Token: 0x060056A2 RID: 22178 RVA: 0x00188008 File Offset: 0x00186208
	public string MessageCenterTitle { get; set; }

	// Token: 0x17000A66 RID: 2662
	// (get) Token: 0x060056A5 RID: 22181 RVA: 0x00188028 File Offset: 0x00186228
	// (set) Token: 0x060056A4 RID: 22180 RVA: 0x0018801C File Offset: 0x0018621C
	public string MessageCenterPrizeDescription { get; set; }

	// Token: 0x17000A67 RID: 2663
	// (get) Token: 0x060056A7 RID: 22183 RVA: 0x0018803C File Offset: 0x0018623C
	// (set) Token: 0x060056A6 RID: 22182 RVA: 0x00188030 File Offset: 0x00186230
	public string MessageCenterPrizeAction { get; set; }

	// Token: 0x17000A68 RID: 2664
	// (get) Token: 0x060056A9 RID: 22185 RVA: 0x00188050 File Offset: 0x00186250
	// (set) Token: 0x060056A8 RID: 22184 RVA: 0x00188044 File Offset: 0x00186244
	public string MessageCenterNoPrizeDescription { get; set; }

	// Token: 0x17000A69 RID: 2665
	// (get) Token: 0x060056AB RID: 22187 RVA: 0x00188064 File Offset: 0x00186264
	// (set) Token: 0x060056AA RID: 22186 RVA: 0x00188058 File Offset: 0x00186258
	public string MessageCenterNoPrizeAction { get; set; }

	// Token: 0x060056AC RID: 22188 RVA: 0x0018806C File Offset: 0x0018626C
	public void AddCategory(MPCategory category, MPTournamentCategory tournamentCategory)
	{
		this.Categories.Add(category, tournamentCategory);
	}

	// Token: 0x0400470F RID: 18191
	private const string IDKey = "id";

	// Token: 0x04004710 RID: 18192
	private const string TitleKey = "title";

	// Token: 0x04004711 RID: 18193
	private const string CategoriesKey = "categories";

	// Token: 0x04004712 RID: 18194
	private const string StartDateKey = "start_date";

	// Token: 0x04004713 RID: 18195
	private const string EndDateKey = "end_date";

	// Token: 0x04004714 RID: 18196
	private const string WeekdayKey = "week_day";

	// Token: 0x04004715 RID: 18197
	private const string TimeKey = "time";

	// Token: 0x04004716 RID: 18198
	private const string MessageCenterIconKey = "message_center_icon";

	// Token: 0x04004717 RID: 18199
	private const string MessageCenterTitleKey = "message_center_title_id";

	// Token: 0x04004718 RID: 18200
	private const string MessageCenterPrizeDescKey = "message_center_prize_description_tid";

	// Token: 0x04004719 RID: 18201
	private const string MessageCenterPrizeActionKey = "message_center_prize_action_tid";

	// Token: 0x0400471A RID: 18202
	private const string MessageCenterNoPrizeDescKey = "message_center_no_prize_description_tid";

	// Token: 0x0400471B RID: 18203
	private const string MessageCenterNoPrizeActionKey = "message_center_no_prize_action_tid";

	// Token: 0x0400471C RID: 18204
	public string ID;

	// Token: 0x0400471D RID: 18205
	public string Title;
}
