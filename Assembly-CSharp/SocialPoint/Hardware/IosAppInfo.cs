using System;
using SocialPoint.IosKeychain;

namespace SocialPoint.Hardware
{
	// Token: 0x020004F7 RID: 1271
	public class IosAppInfo : IAppInfo
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000C3728 File Offset: 0x000C1928
		public string SeedId
		{
			get
			{
				if (this._seedId == null)
				{
					this._seedId = KeychainItem.SeedId;
				}
				return this._seedId;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x000C3748 File Offset: 0x000C1948
		public string Id
		{
			get
			{
				if (this._id == null)
				{
					this._id = IosHardwareBridge.SPUnityHardwareGetAppId();
				}
				return this._id;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000C3768 File Offset: 0x000C1968
		public string Version
		{
			get
			{
				if (this._version == null)
				{
					this._version = IosHardwareBridge.SPUnityHardwareGetAppVersion();
				}
				return this._version;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000C3788 File Offset: 0x000C1988
		public string ShortVersion
		{
			get
			{
				if (this._shortVersion == null)
				{
					this._shortVersion = IosHardwareBridge.SPUnityHardwareGetAppShortVersion();
				}
				return this._shortVersion;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000C37A8 File Offset: 0x000C19A8
		public string Language
		{
			get
			{
				if (this._language == null)
				{
					this._language = IosHardwareBridge.SPUnityHardwareGetAppLanguage();
				}
				return this._language;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x000C37C8 File Offset: 0x000C19C8
		public string Country
		{
			get
			{
				if (this._country == null)
				{
					this._country = IosHardwareBridge.SPUnityHardwareGetAppCountry();
				}
				return this._country;
			}
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x000C37E8 File Offset: 0x000C19E8
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001E07 RID: 7687
		private string _seedId;

		// Token: 0x04001E08 RID: 7688
		private string _id;

		// Token: 0x04001E09 RID: 7689
		private string _version;

		// Token: 0x04001E0A RID: 7690
		private string _shortVersion;

		// Token: 0x04001E0B RID: 7691
		private string _language;

		// Token: 0x04001E0C RID: 7692
		private string _country;
	}
}
