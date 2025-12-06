using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F1 RID: 1265
	public interface IDeviceInfo
	{
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002A15 RID: 10773
		string String { get; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002A16 RID: 10774
		string Uid { get; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002A17 RID: 10775
		IMemoryInfo MemoryInfo { get; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002A18 RID: 10776
		IStorageInfo StorageInfo { get; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002A19 RID: 10777
		IAppInfo AppInfo { get; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002A1A RID: 10778
		INetworkInfo NetworkInfo { get; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002A1B RID: 10779
		string Platform { get; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002A1C RID: 10780
		string PlatformVersion { get; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002A1D RID: 10781
		string Model { get; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002A1E RID: 10782
		string Language { get; }

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002A1F RID: 10783
		string AdvertisingId { get; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002A20 RID: 10784
		bool AdvertisingIdEnabled { get; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002A21 RID: 10785
		bool Rooted { get; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002A22 RID: 10786
		[Obsolete("Use AdvertisingId instead", true)]
		string IDFA { get; }
	}
}
