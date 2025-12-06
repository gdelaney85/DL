using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004E6 RID: 1254
	public class AndroidAppInfo : IAppInfo
	{
		// Token: 0x06002996 RID: 10646 RVA: 0x000C2658 File Offset: 0x000C0858
		public AndroidAppInfo()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				throw new Exception("Only android platform supported.");
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x000C2678 File Offset: 0x000C0878
		public static AndroidJavaObject PackageManager
		{
			get
			{
				return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getPackageManager", new object[0]);
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06002998 RID: 10648 RVA: 0x000C2690 File Offset: 0x000C0890
		public static AndroidJavaObject PackageInfo
		{
			get
			{
				return AndroidAppInfo.PackageManager.Call<AndroidJavaObject>("getPackageInfo", new object[]
				{
					AndroidAppInfo.PackageName,
					0
				});
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002999 RID: 10649 RVA: 0x000C26C4 File Offset: 0x000C08C4
		public static AndroidJavaObject Locale
		{
			get
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale");
				return androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]);
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600299A RID: 10650 RVA: 0x000C26F0 File Offset: 0x000C08F0
		public static string PackageName
		{
			get
			{
				if (AndroidAppInfo._packageName == null)
				{
					AndroidAppInfo._packageName = AndroidContext.CurrentActivity.Call<string>("getPackageName", new object[0]);
				}
				return AndroidAppInfo._packageName;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000C271C File Offset: 0x000C091C
		public string SeedId
		{
			get
			{
				return AndroidAppInfo.PackageName;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000C2724 File Offset: 0x000C0924
		public string Id
		{
			get
			{
				return AndroidAppInfo.PackageName;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x000C272C File Offset: 0x000C092C
		public string Version
		{
			get
			{
				if (this._version == null)
				{
					this._version = string.Empty + AndroidAppInfo.PackageInfo.Get<int>("versionCode");
				}
				return this._version;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600299E RID: 10654 RVA: 0x000C2764 File Offset: 0x000C0964
		public string ShortVersion
		{
			get
			{
				if (this._shortVersion == null)
				{
					this._shortVersion = AndroidAppInfo.PackageInfo.Get<string>("versionName");
				}
				return this._shortVersion;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600299F RID: 10655 RVA: 0x000C2798 File Offset: 0x000C0998
		public string Language
		{
			get
			{
				if (this._language == null)
				{
					this._language = AndroidAppInfo.Locale.Call<string>("getLanguage", new object[0]);
				}
				return this._language;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060029A0 RID: 10656 RVA: 0x000C27D4 File Offset: 0x000C09D4
		public string Country
		{
			get
			{
				if (this._country == null)
				{
					this._country = AndroidAppInfo.Locale.Call<string>("getCountry", new object[0]);
				}
				return this._country;
			}
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000C2810 File Offset: 0x000C0A10
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DC9 RID: 7625
		private static string _packageName;

		// Token: 0x04001DCA RID: 7626
		private string _version;

		// Token: 0x04001DCB RID: 7627
		private string _shortVersion;

		// Token: 0x04001DCC RID: 7628
		private string _language;

		// Token: 0x04001DCD RID: 7629
		private string _country;
	}
}
