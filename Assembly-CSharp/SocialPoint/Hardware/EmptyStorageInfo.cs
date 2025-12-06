using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004EF RID: 1263
	public class EmptyStorageInfo : IStorageInfo
	{
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x000C3388 File Offset: 0x000C1588
		// (set) Token: 0x06002A09 RID: 10761 RVA: 0x000C3390 File Offset: 0x000C1590
		public ulong TotalStorage { get; set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x000C339C File Offset: 0x000C159C
		// (set) Token: 0x06002A0B RID: 10763 RVA: 0x000C33A4 File Offset: 0x000C15A4
		public ulong FreeStorage { get; set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x000C33B0 File Offset: 0x000C15B0
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x000C33B8 File Offset: 0x000C15B8
		public ulong UsedStorage { get; set; }

		// Token: 0x06002A0E RID: 10766 RVA: 0x000C33C4 File Offset: 0x000C15C4
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
