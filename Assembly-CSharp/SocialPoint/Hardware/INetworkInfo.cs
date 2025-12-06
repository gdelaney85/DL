using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F4 RID: 1268
	public interface INetworkInfo
	{
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002A27 RID: 10791
		INetworkInfoStatus Connectivity { get; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002A28 RID: 10792
		Uri Proxy { get; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002A29 RID: 10793
		string IpAddress { get; }
	}
}
