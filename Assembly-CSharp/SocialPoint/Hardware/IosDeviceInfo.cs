using System;
using SocialPoint.IosKeychain;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F8 RID: 1272
	public class IosDeviceInfo : IDeviceInfo
	{
		// Token: 0x06002A3A RID: 10810 RVA: 0x000C37F0 File Offset: 0x000C19F0
		public IosDeviceInfo(string keychainAccessGroup = null)
		{
			this._keychainAccessGroup = keychainAccessGroup;
			this._memoryInfo = new IosMemoryInfo();
			this._storageInfo = new IosStorageInfo();
			this._appInfo = new IosAppInfo();
			this._networkInfo = new IosNetworkInfo();
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000C3850 File Offset: 0x000C1A50
		public string String
		{
			get
			{
				if (this._string == null)
				{
					this._string = IosHardwareBridge.SPUnityHardwareGetDeviceString();
				}
				return this._string;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000C3870 File Offset: 0x000C1A70
		public string Uid
		{
			get
			{
				if (this._uid == null)
				{
					KeychainItem keychainItem = new KeychainItem(IosDeviceInfo.kUidKeychainItemId, this._keychainAccessGroup, null);
					this._uid = keychainItem.Value;
					if (string.IsNullOrEmpty(this._uid))
					{
						this._uid = Guid.NewGuid().ToString();
						try
						{
							keychainItem.Value = this._uid;
						}
						catch (KeychainItemException arg)
						{
							Debug.LogError("Could not write IosDeviceInfo.Uid to ios keychain: " + arg);
						}
					}
				}
				return this._uid;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x000C3914 File Offset: 0x000C1B14
		public string Platform
		{
			get
			{
				return this._platform;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000C391C File Offset: 0x000C1B1C
		public string PlatformVersion
		{
			get
			{
				if (this._platformVersion == null)
				{
					this._platformVersion = IosHardwareBridge.SPUnityHardwareGetDevicePlatformVersion();
				}
				return this._platformVersion;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002A40 RID: 10816 RVA: 0x000C393C File Offset: 0x000C1B3C
		public string AdvertisingId
		{
			get
			{
				if (this._advertisingId == null)
				{
					this._advertisingId = IosHardwareBridge.SPUnityHardwareGetDeviceAdvertisingId();
				}
				return this._advertisingId;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000C395C File Offset: 0x000C1B5C
		public string Model
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002A42 RID: 10818 RVA: 0x000C3964 File Offset: 0x000C1B64
		public string Language
		{
			get
			{
				return Application.systemLanguage.ToString();
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000C3978 File Offset: 0x000C1B78
		public string IDFA
		{
			get
			{
				return this.AdvertisingId;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06002A44 RID: 10820 RVA: 0x000C3980 File Offset: 0x000C1B80
		public bool AdvertisingIdEnabled
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetDeviceAdvertisingIdEnabled();
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000C3988 File Offset: 0x000C1B88
		public bool Rooted
		{
			get
			{
				if (!this._rootedLoaded)
				{
					this._rooted = IosHardwareBridge.SPUnityHardwareGetDeviceRooted();
					this._rootedLoaded = true;
				}
				return this._rooted;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x000C39B0 File Offset: 0x000C1BB0
		public IMemoryInfo MemoryInfo
		{
			get
			{
				return this._memoryInfo;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000C39B8 File Offset: 0x000C1BB8
		public IStorageInfo StorageInfo
		{
			get
			{
				return this._storageInfo;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x000C39C0 File Offset: 0x000C1BC0
		public IAppInfo AppInfo
		{
			get
			{
				return this._appInfo;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x000C39C8 File Offset: 0x000C1BC8
		public INetworkInfo NetworkInfo
		{
			get
			{
				return this._networkInfo;
			}
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000C39D0 File Offset: 0x000C1BD0
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001E0D RID: 7693
		private static readonly string kUidKeychainItemId = "SPDeviceID";

		// Token: 0x04001E0E RID: 7694
		private IosMemoryInfo _memoryInfo;

		// Token: 0x04001E0F RID: 7695
		private IosStorageInfo _storageInfo;

		// Token: 0x04001E10 RID: 7696
		private IosAppInfo _appInfo;

		// Token: 0x04001E11 RID: 7697
		private IosNetworkInfo _networkInfo;

		// Token: 0x04001E12 RID: 7698
		private string _keychainAccessGroup;

		// Token: 0x04001E13 RID: 7699
		private string _string;

		// Token: 0x04001E14 RID: 7700
		private string _uid;

		// Token: 0x04001E15 RID: 7701
		private readonly string _platform = "ios";

		// Token: 0x04001E16 RID: 7702
		private string _platformVersion;

		// Token: 0x04001E17 RID: 7703
		private string _advertisingId;

		// Token: 0x04001E18 RID: 7704
		private bool _rooted;

		// Token: 0x04001E19 RID: 7705
		private bool _rootedLoaded;
	}
}
