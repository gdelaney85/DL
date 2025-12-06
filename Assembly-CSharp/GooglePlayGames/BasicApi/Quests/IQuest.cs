using System;

namespace GooglePlayGames.BasicApi.Quests
{
	// Token: 0x020000FC RID: 252
	public interface IQuest
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060008AC RID: 2220
		string Id { get; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060008AD RID: 2221
		string Name { get; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060008AE RID: 2222
		string Description { get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060008AF RID: 2223
		string BannerUrl { get; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060008B0 RID: 2224
		string IconUrl { get; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060008B1 RID: 2225
		DateTime StartTime { get; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060008B2 RID: 2226
		DateTime ExpirationTime { get; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060008B3 RID: 2227
		DateTime? AcceptedTime { get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060008B4 RID: 2228
		IQuestMilestone Milestone { get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060008B5 RID: 2229
		QuestState State { get; }
	}
}
