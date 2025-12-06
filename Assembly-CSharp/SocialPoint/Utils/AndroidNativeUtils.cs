using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x0200058F RID: 1423
	public class AndroidNativeUtils : INativeUtils
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x000D7228 File Offset: 0x000D5428
		private static AndroidJavaObject PackageManager
		{
			get
			{
				return AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getPackageManager", new object[0]);
			}
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000D7240 File Offset: 0x000D5440
		private static AndroidJavaObject GetLaunchIntentForPackage(string packageName)
		{
			return AndroidNativeUtils.PackageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[]
			{
				packageName
			});
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000D725C File Offset: 0x000D545C
		public bool IsInstalled(string appId)
		{
			bool result;
			try
			{
				result = (AndroidNativeUtils.GetLaunchIntentForPackage(appId) != null);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x000D72AC File Offset: 0x000D54AC
		public void OpenApp(string appId)
		{
			try
			{
				AndroidJavaObject launchIntentForPackage = AndroidNativeUtils.GetLaunchIntentForPackage(appId);
				if (launchIntentForPackage != null)
				{
					AndroidContext.CurrentActivity.Call("startActivity", new object[]
					{
						launchIntentForPackage
					});
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600312B RID: 12587 RVA: 0x000D7308 File Offset: 0x000D5508
		public void OpenStore(string appId)
		{
			this.OpenUrl(string.Format("market://details?id={0}", appId));
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x000D731C File Offset: 0x000D551C
		public void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}
	}
}
