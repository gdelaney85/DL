using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004FB RID: 1275
	public class IosNetworkInfo : INetworkInfo
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x000C3B00 File Offset: 0x000C1D00
		public INetworkInfoStatus Connectivity
		{
			get
			{
				string a = IosHardwareBridge.SPUnityHardwareGetNetworkConnectivity();
				if (a == "none")
				{
					return INetworkInfoStatus.NotReachable;
				}
				if (a == "wifi")
				{
					return INetworkInfoStatus.ReachableViaWiFi;
				}
				if (a == "wwan")
				{
					return INetworkInfoStatus.ReachableViaWWAN;
				}
				return INetworkInfoStatus.Unknown;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x000C3B4C File Offset: 0x000C1D4C
		public Uri Proxy
		{
			get
			{
				Uri result;
				try
				{
					result = new Uri("http://" + IosHardwareBridge.SPUnityHardwareGetNetworkProxy());
				}
				catch
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x000C3BA4 File Offset: 0x000C1DA4
		public string IpAddress
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetNetworkIpAddress();
			}
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000C3BAC File Offset: 0x000C1DAC
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
