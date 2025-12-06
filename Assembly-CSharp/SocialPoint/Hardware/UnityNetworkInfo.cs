using System;
using System.Net;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x02000500 RID: 1280
	public class UnityNetworkInfo : INetworkInfo
	{
		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x000C4174 File Offset: 0x000C2374
		public INetworkInfoStatus Connectivity
		{
			get
			{
				switch (Application.internetReachability)
				{
				case NetworkReachability.NotReachable:
					return INetworkInfoStatus.NotReachable;
				case NetworkReachability.ReachableViaCarrierDataNetwork:
					return INetworkInfoStatus.ReachableViaWWAN;
				case NetworkReachability.ReachableViaLocalAreaNetwork:
					return INetworkInfoStatus.ReachableViaWiFi;
				default:
					return INetworkInfoStatus.Unknown;
				}
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x000C41A8 File Offset: 0x000C23A8
		public Uri Proxy
		{
			get
			{
				return WebRequest.DefaultWebProxy.GetProxy(new Uri("http://socialpoint.es"));
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000C41C0 File Offset: 0x000C23C0
		public string IpAddress
		{
			get
			{
				string hostName = Dns.GetHostName();
				IPHostEntry hostEntry = Dns.GetHostEntry(hostName);
				if (hostEntry.AddressList.Length > 0)
				{
					return hostEntry.AddressList[0].ToString();
				}
				return null;
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000C41F8 File Offset: 0x000C23F8
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
