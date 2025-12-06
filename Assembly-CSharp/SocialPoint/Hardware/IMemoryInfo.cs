using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F2 RID: 1266
	public interface IMemoryInfo
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002A23 RID: 10787
		ulong TotalMemory { get; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002A24 RID: 10788
		ulong FreeMemory { get; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002A25 RID: 10789
		ulong UsedMemory { get; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002A26 RID: 10790
		ulong ActiveMemory { get; }
	}
}
