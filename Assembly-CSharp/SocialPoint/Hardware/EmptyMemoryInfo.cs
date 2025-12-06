using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004ED RID: 1261
	public class EmptyMemoryInfo : IMemoryInfo
	{
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x000C32D4 File Offset: 0x000C14D4
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x000C32DC File Offset: 0x000C14DC
		public ulong TotalMemory { get; set; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x000C32E8 File Offset: 0x000C14E8
		// (set) Token: 0x060029F9 RID: 10745 RVA: 0x000C32F0 File Offset: 0x000C14F0
		public ulong FreeMemory { get; set; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x000C32FC File Offset: 0x000C14FC
		// (set) Token: 0x060029FB RID: 10747 RVA: 0x000C3304 File Offset: 0x000C1504
		public ulong UsedMemory { get; set; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x000C3310 File Offset: 0x000C1510
		// (set) Token: 0x060029FD RID: 10749 RVA: 0x000C3318 File Offset: 0x000C1518
		public ulong ActiveMemory { get; set; }

		// Token: 0x060029FE RID: 10750 RVA: 0x000C3324 File Offset: 0x000C1524
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
