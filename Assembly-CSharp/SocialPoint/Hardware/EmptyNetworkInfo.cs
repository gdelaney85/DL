using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004EE RID: 1262
	public class EmptyNetworkInfo : INetworkInfo
	{
		// Token: 0x060029FF RID: 10751 RVA: 0x000C332C File Offset: 0x000C152C
		public EmptyNetworkInfo()
		{
			this.Connectivity = INetworkInfoStatus.Unknown;
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002A00 RID: 10752 RVA: 0x000C333C File Offset: 0x000C153C
		// (set) Token: 0x06002A01 RID: 10753 RVA: 0x000C3344 File Offset: 0x000C1544
		public INetworkInfoStatus Connectivity { get; set; }

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002A02 RID: 10754 RVA: 0x000C3350 File Offset: 0x000C1550
		// (set) Token: 0x06002A03 RID: 10755 RVA: 0x000C3358 File Offset: 0x000C1558
		public Uri Proxy { get; set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002A04 RID: 10756 RVA: 0x000C3364 File Offset: 0x000C1564
		// (set) Token: 0x06002A05 RID: 10757 RVA: 0x000C336C File Offset: 0x000C156C
		public string IpAddress { get; set; }

		// Token: 0x06002A06 RID: 10758 RVA: 0x000C3378 File Offset: 0x000C1578
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
