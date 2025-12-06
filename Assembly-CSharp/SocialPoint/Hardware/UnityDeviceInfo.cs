using System;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004FF RID: 1279
	public class UnityDeviceInfo : IDeviceInfo
	{
		// Token: 0x06002A7E RID: 10878 RVA: 0x000C3FFC File Offset: 0x000C21FC
		public UnityDeviceInfo()
		{
			this.MemoryInfo = new EmptyMemoryInfo();
			this.StorageInfo = new EmptyStorageInfo();
			this.AppInfo = new UnityAppInfo();
			this.NetworkInfo = new UnityNetworkInfo();
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002A7F RID: 10879 RVA: 0x000C403C File Offset: 0x000C223C
		public string String
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x000C4044 File Offset: 0x000C2244
		public string Uid
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000C404C File Offset: 0x000C224C
		// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000C4054 File Offset: 0x000C2254
		public IMemoryInfo MemoryInfo { get; set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002A83 RID: 10883 RVA: 0x000C4060 File Offset: 0x000C2260
		// (set) Token: 0x06002A84 RID: 10884 RVA: 0x000C4068 File Offset: 0x000C2268
		public IStorageInfo StorageInfo { get; set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000C4074 File Offset: 0x000C2274
		// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000C407C File Offset: 0x000C227C
		public IAppInfo AppInfo { get; set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000C4088 File Offset: 0x000C2288
		// (set) Token: 0x06002A88 RID: 10888 RVA: 0x000C4090 File Offset: 0x000C2290
		public INetworkInfo NetworkInfo { get; set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000C409C File Offset: 0x000C229C
		// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000C40F0 File Offset: 0x000C22F0
		public string Platform
		{
			get
			{
				if (this._platform != null)
				{
					return this._platform;
				}
				switch (Application.platform)
				{
				case RuntimePlatform.IPhonePlayer:
					return "ios";
				case RuntimePlatform.Android:
					return "android";
				}
				return "unity";
			}
			set
			{
				this._platform = value;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002A8B RID: 10891 RVA: 0x000C40FC File Offset: 0x000C22FC
		public string PlatformVersion
		{
			get
			{
				return SystemInfo.operatingSystem;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002A8C RID: 10892 RVA: 0x000C4104 File Offset: 0x000C2304
		public string Model
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000C410C File Offset: 0x000C230C
		public string Language
		{
			get
			{
				return Application.systemLanguage.ToString();
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000C4120 File Offset: 0x000C2320
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x000C4128 File Offset: 0x000C2328
		public string AdvertisingId { get; set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x000C4134 File Offset: 0x000C2334
		public string IDFA
		{
			get
			{
				return this.AdvertisingId;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000C413C File Offset: 0x000C233C
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x000C4144 File Offset: 0x000C2344
		public bool AdvertisingIdEnabled { get; set; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000C4150 File Offset: 0x000C2350
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x000C4158 File Offset: 0x000C2358
		public bool Rooted { get; set; }

		// Token: 0x06002A95 RID: 10901 RVA: 0x000C4164 File Offset: 0x000C2364
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001E20 RID: 7712
		private EmptyMemoryInfo _memoryInfo;

		// Token: 0x04001E21 RID: 7713
		private EmptyStorageInfo _storageInfo;

		// Token: 0x04001E22 RID: 7714
		private EmptyAppInfo _appInfo;

		// Token: 0x04001E23 RID: 7715
		private EmptyNetworkInfo _networkInfo;

		// Token: 0x04001E24 RID: 7716
		private string _platform;
	}
}
