using System;

namespace SocialPoint.Social
{
	// Token: 0x02000587 RID: 1415
	public class GoogleLeaderboardScoreEntry
	{
		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060030D2 RID: 12498 RVA: 0x000D647C File Offset: 0x000D467C
		// (set) Token: 0x060030D3 RID: 12499 RVA: 0x000D6484 File Offset: 0x000D4684
		public string Name { get; set; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060030D4 RID: 12500 RVA: 0x000D6490 File Offset: 0x000D4690
		// (set) Token: 0x060030D5 RID: 12501 RVA: 0x000D6498 File Offset: 0x000D4698
		public long Rank { get; set; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x000D64A4 File Offset: 0x000D46A4
		// (set) Token: 0x060030D7 RID: 12503 RVA: 0x000D64AC File Offset: 0x000D46AC
		public long Score { get; set; }
	}
}
