using System;

namespace GooglePlayGames.BasicApi.Quests
{
	// Token: 0x020000FE RID: 254
	public interface IQuestMilestone
	{
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060008B6 RID: 2230
		string Id { get; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060008B7 RID: 2231
		string EventId { get; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060008B8 RID: 2232
		string QuestId { get; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060008B9 RID: 2233
		ulong CurrentCount { get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060008BA RID: 2234
		ulong TargetCount { get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060008BB RID: 2235
		byte[] CompletionRewardData { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060008BC RID: 2236
		MilestoneState State { get; }
	}
}
