using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004EC RID: 1260
	public class EmptyDeviceInfo : IDeviceInfo
	{
		// Token: 0x060029D8 RID: 10712 RVA: 0x000C3178 File Offset: 0x000C1378
		public EmptyDeviceInfo()
		{
			this.MemoryInfo = new EmptyMemoryInfo();
			this.StorageInfo = new EmptyStorageInfo();
			this.AppInfo = new EmptyAppInfo();
			this.NetworkInfo = new EmptyNetworkInfo();
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060029D9 RID: 10713 RVA: 0x000C31B8 File Offset: 0x000C13B8
		// (set) Token: 0x060029DA RID: 10714 RVA: 0x000C31C0 File Offset: 0x000C13C0
		public string String { get; set; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060029DB RID: 10715 RVA: 0x000C31CC File Offset: 0x000C13CC
		// (set) Token: 0x060029DC RID: 10716 RVA: 0x000C31D4 File Offset: 0x000C13D4
		public string Uid { get; set; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x000C31E0 File Offset: 0x000C13E0
		// (set) Token: 0x060029DE RID: 10718 RVA: 0x000C31E8 File Offset: 0x000C13E8
		public IMemoryInfo MemoryInfo { get; set; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000C31F4 File Offset: 0x000C13F4
		// (set) Token: 0x060029E0 RID: 10720 RVA: 0x000C31FC File Offset: 0x000C13FC
		public IStorageInfo StorageInfo { get; set; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000C3208 File Offset: 0x000C1408
		// (set) Token: 0x060029E2 RID: 10722 RVA: 0x000C3210 File Offset: 0x000C1410
		public IAppInfo AppInfo { get; set; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000C321C File Offset: 0x000C141C
		// (set) Token: 0x060029E4 RID: 10724 RVA: 0x000C3224 File Offset: 0x000C1424
		public INetworkInfo NetworkInfo { get; set; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060029E5 RID: 10725 RVA: 0x000C3230 File Offset: 0x000C1430
		// (set) Token: 0x060029E6 RID: 10726 RVA: 0x000C3238 File Offset: 0x000C1438
		public string Platform { get; set; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060029E7 RID: 10727 RVA: 0x000C3244 File Offset: 0x000C1444
		// (set) Token: 0x060029E8 RID: 10728 RVA: 0x000C324C File Offset: 0x000C144C
		public string PlatformVersion { get; set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060029E9 RID: 10729 RVA: 0x000C3258 File Offset: 0x000C1458
		// (set) Token: 0x060029EA RID: 10730 RVA: 0x000C3260 File Offset: 0x000C1460
		public string Model { get; set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x000C326C File Offset: 0x000C146C
		// (set) Token: 0x060029EC RID: 10732 RVA: 0x000C3274 File Offset: 0x000C1474
		public string Language { get; set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x000C3280 File Offset: 0x000C1480
		// (set) Token: 0x060029EE RID: 10734 RVA: 0x000C3288 File Offset: 0x000C1488
		public string AdvertisingId { get; set; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060029EF RID: 10735 RVA: 0x000C3294 File Offset: 0x000C1494
		public string IDFA
		{
			get
			{
				return this.AdvertisingId;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000C329C File Offset: 0x000C149C
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x000C32A4 File Offset: 0x000C14A4
		public bool AdvertisingIdEnabled { get; set; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x000C32B0 File Offset: 0x000C14B0
		// (set) Token: 0x060029F3 RID: 10739 RVA: 0x000C32B8 File Offset: 0x000C14B8
		public bool Rooted { get; set; }

		// Token: 0x060029F4 RID: 10740 RVA: 0x000C32C4 File Offset: 0x000C14C4
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DE7 RID: 7655
		private EmptyMemoryInfo _memoryInfo;

		// Token: 0x04001DE8 RID: 7656
		private EmptyStorageInfo _storageInfo;

		// Token: 0x04001DE9 RID: 7657
		private EmptyAppInfo _appInfo;

		// Token: 0x04001DEA RID: 7658
		private EmptyNetworkInfo _networkInfo;
	}
}
