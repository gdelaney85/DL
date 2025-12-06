using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F0 RID: 1264
	public interface IAppInfo
	{
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002A0F RID: 10767
		string SeedId { get; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002A10 RID: 10768
		string Id { get; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002A11 RID: 10769
		string Version { get; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002A12 RID: 10770
		string ShortVersion { get; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002A13 RID: 10771
		string Language { get; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002A14 RID: 10772
		string Country { get; }
	}
}
