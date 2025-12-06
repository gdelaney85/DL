using System;
using System.IO;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004E7 RID: 1255
	public class AndroidDeviceInfo : IDeviceInfo
	{
		// Token: 0x060029A2 RID: 10658 RVA: 0x000C2818 File Offset: 0x000C0A18
		public AndroidDeviceInfo()
		{
			this._memoryInfo = new AndroidMemoryInfo();
			this._storageInfo = new AndroidStorageInfo();
			this._appInfo = new AndroidAppInfo();
			this._networkInfo = new AndroidNetworkInfo();
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000C2858 File Offset: 0x000C0A58
		public static AndroidJavaObject GetSystemService(string name)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.content.Context");
			string @static = androidJavaClass.GetStatic<string>(name);
			return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getSystemService", new object[]
			{
				@static
			});
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x000C2894 File Offset: 0x000C0A94
		public static AndroidJavaObject ActivityManager
		{
			get
			{
				return AndroidDeviceInfo.GetSystemService("ACTIVITY_SERVICE");
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000C28A0 File Offset: 0x000C0AA0
		public static AndroidJavaObject AdvertisingIdClient
		{
			get
			{
				return new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient");
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x000C28AC File Offset: 0x000C0AAC
		public string String
		{
			get
			{
				if (this._string == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build");
					string @static = androidJavaClass.GetStatic<string>("MANUFACTURER");
					string static2 = androidJavaClass.GetStatic<string>("MODEL");
					if (static2.StartsWith(@static))
					{
						this._string = static2;
					}
					else
					{
						this._string = @static + " " + static2;
					}
				}
				return this._string;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000C2918 File Offset: 0x000C0B18
		public string Uid
		{
			get
			{
				if (this._uid == null)
				{
					AndroidJavaObject contentResolver = AndroidContext.ContentResolver;
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.provider.Settings$Secure");
					this._uid = androidJavaClass.CallStatic<string>("getString", new object[]
					{
						contentResolver,
						"android_id"
					});
				}
				return this._uid;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060029A8 RID: 10664 RVA: 0x000C296C File Offset: 0x000C0B6C
		public string Platform
		{
			get
			{
				return this._platform;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x000C2974 File Offset: 0x000C0B74
		public string PlatformVersion
		{
			get
			{
				if (this._platformVersion == null)
				{
					this._platformVersion = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<string>("RELEASE");
				}
				return this._platformVersion;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060029AA RID: 10666 RVA: 0x000C29A4 File Offset: 0x000C0BA4
		public bool IsGooglePlayServicesAvailable
		{
			get
			{
				if (this._isGooglePlayServicesAvailable == null)
				{
					try
					{
						try
						{
							AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.common.GoogleApiAvailability");
							int num = androidJavaClass.CallStatic<int>("isGooglePlayServicesAvailable", new object[]
							{
								AndroidContext.CurrentActivity
							});
							this._isGooglePlayServicesAvailable = new bool?(num == 0);
						}
						catch (AndroidJavaException)
						{
							AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.google.android.gms.common.GooglePlayServicesUtil");
							int num2 = androidJavaClass2.CallStatic<int>("isGooglePlayServicesAvailable", new object[]
							{
								AndroidContext.CurrentActivity
							});
							this._isGooglePlayServicesAvailable = new bool?(num2 == 0);
						}
					}
					catch
					{
						this._isGooglePlayServicesAvailable = new bool?(false);
						Debug.LogError("Error retrieving Google Play Services data");
					}
				}
				bool result;
				if (this._isGooglePlayServicesAvailable != null)
				{
					bool? isGooglePlayServicesAvailable = this._isGooglePlayServicesAvailable;
					result = isGooglePlayServicesAvailable.Value;
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x000C2AAC File Offset: 0x000C0CAC
		public string AdvertisingId
		{
			get
			{
				if (this._advertisingId == null)
				{
					if (this.IsGooglePlayServicesAvailable)
					{
						try
						{
							AndroidJavaObject androidJavaObject = AndroidDeviceInfo.AdvertisingIdClient.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", new object[]
							{
								AndroidContext.CurrentActivity
							});
							this._advertisingId = androidJavaObject.Call<string>("getId", new object[0]).ToString();
						}
						catch (AndroidJavaException)
						{
							this._advertisingId = string.Empty;
						}
					}
					else
					{
						this._advertisingId = string.Empty;
					}
				}
				return this._advertisingId;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060029AC RID: 10668 RVA: 0x000C2B54 File Offset: 0x000C0D54
		public string Model
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x000C2B5C File Offset: 0x000C0D5C
		public string Language
		{
			get
			{
				return Application.systemLanguage.ToString();
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060029AE RID: 10670 RVA: 0x000C2B70 File Offset: 0x000C0D70
		public string IDFA
		{
			get
			{
				return this.AdvertisingId;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x000C2B78 File Offset: 0x000C0D78
		public bool AdvertisingIdEnabled
		{
			get
			{
				if (!this._advertisingIdEnabledLoaded)
				{
					if (this.IsGooglePlayServicesAvailable)
					{
						try
						{
							AndroidJavaObject androidJavaObject = AndroidDeviceInfo.AdvertisingIdClient.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", new object[]
							{
								AndroidContext.CurrentActivity
							});
							this._advertisingIdEnabled = !androidJavaObject.Call<bool>("isLimitAdTrackingEnabled", new object[0]);
						}
						catch (AndroidJavaException)
						{
							this._advertisingIdEnabled = false;
						}
					}
					else
					{
						this._advertisingIdEnabled = false;
					}
					this._advertisingIdEnabledLoaded = true;
				}
				return this._advertisingIdEnabled;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060029B0 RID: 10672 RVA: 0x000C2C1C File Offset: 0x000C0E1C
		public bool Rooted
		{
			get
			{
				if (!this._rootedLoaded)
				{
					string[] array = new string[]
					{
						"/sbin/su",
						"/system/bin/su",
						"/system/xbin/su",
						"/data/local/xbin/su",
						"/data/local/bin/su",
						"/system/sd/xbin/su",
						"/system/bin/failsafe/su",
						"/data/local/su"
					};
					foreach (string path in array)
					{
						if (File.Exists(path))
						{
							this._rooted = true;
							break;
						}
					}
					this._rootedLoaded = true;
				}
				return this._rooted;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060029B1 RID: 10673 RVA: 0x000C2CBC File Offset: 0x000C0EBC
		public IMemoryInfo MemoryInfo
		{
			get
			{
				return this._memoryInfo;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060029B2 RID: 10674 RVA: 0x000C2CC4 File Offset: 0x000C0EC4
		public IStorageInfo StorageInfo
		{
			get
			{
				return this._storageInfo;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x000C2CCC File Offset: 0x000C0ECC
		public IAppInfo AppInfo
		{
			get
			{
				return this._appInfo;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x000C2CD4 File Offset: 0x000C0ED4
		public INetworkInfo NetworkInfo
		{
			get
			{
				return this._networkInfo;
			}
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000C2CDC File Offset: 0x000C0EDC
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DCE RID: 7630
		private AndroidMemoryInfo _memoryInfo;

		// Token: 0x04001DCF RID: 7631
		private AndroidStorageInfo _storageInfo;

		// Token: 0x04001DD0 RID: 7632
		private AndroidAppInfo _appInfo;

		// Token: 0x04001DD1 RID: 7633
		private AndroidNetworkInfo _networkInfo;

		// Token: 0x04001DD2 RID: 7634
		private string _keychainAccessGroup;

		// Token: 0x04001DD3 RID: 7635
		private string _string;

		// Token: 0x04001DD4 RID: 7636
		private string _uid;

		// Token: 0x04001DD5 RID: 7637
		private readonly string _platform = "android";

		// Token: 0x04001DD6 RID: 7638
		private string _platformVersion;

		// Token: 0x04001DD7 RID: 7639
		private bool? _isGooglePlayServicesAvailable;

		// Token: 0x04001DD8 RID: 7640
		private string _advertisingId;

		// Token: 0x04001DD9 RID: 7641
		private bool _advertisingIdEnabled;

		// Token: 0x04001DDA RID: 7642
		private bool _advertisingIdEnabledLoaded;

		// Token: 0x04001DDB RID: 7643
		private bool _rooted;

		// Token: 0x04001DDC RID: 7644
		private bool _rootedLoaded;
	}
}
