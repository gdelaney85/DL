using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F5 RID: 1269
	public interface IStorageInfo
	{
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002A2A RID: 10794
		ulong TotalStorage { get; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002A2B RID: 10795
		ulong FreeStorage { get; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002A2C RID: 10796
		ulong UsedStorage { get; }
	}
}
