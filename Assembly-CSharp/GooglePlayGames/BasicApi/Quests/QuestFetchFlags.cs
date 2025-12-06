using System;

namespace GooglePlayGames.BasicApi.Quests
{
	// Token: 0x020000FF RID: 255
	[Flags]
	public enum QuestFetchFlags
	{
		// Token: 0x04000748 RID: 1864
		Upcoming = 1,
		// Token: 0x04000749 RID: 1865
		Open = 2,
		// Token: 0x0400074A RID: 1866
		Accepted = 4,
		// Token: 0x0400074B RID: 1867
		Completed = 8,
		// Token: 0x0400074C RID: 1868
		CompletedNotClaimed = 16,
		// Token: 0x0400074D RID: 1869
		Expired = 32,
		// Token: 0x0400074E RID: 1870
		EndingSoon = 64,
		// Token: 0x0400074F RID: 1871
		Failed = 128,
		// Token: 0x04000750 RID: 1872
		All = -1
	}
}
