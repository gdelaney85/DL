using System;
using UnityEngine;

namespace FyberPlugin
{
	// Token: 0x020000C8 RID: 200
	internal class PluginBridgeComponent : IPluginBridge
	{
		// Token: 0x06000732 RID: 1842 RVA: 0x000217DC File Offset: 0x0001F9DC
		static PluginBridgeComponent()
		{
			FyberGameObject.Init();
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000217E4 File Offset: 0x0001F9E4
		public void StartSDK(string json)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.fyber.mediation.MediationAdapterStarter"))
			{
				FyberSettings instance = FyberSettings.Instance;
				androidJavaClass.CallStatic("setup", new object[]
				{
					instance.BundlesInfoJson(),
					instance.BundlesCount()
				});
			}
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.fyber.mediation.MediationConfigProvider"))
			{
				FyberSettings instance2 = FyberSettings.Instance;
				androidJavaClass2.CallStatic("setup", new object[]
				{
					instance2.BundlesConfigJson()
				});
			}
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.FyberPlugin", new object[0]))
			{
				androidJavaObject.CallStatic("setPluginParameters", new object[]
				{
					"8.3.0",
					Application.unityVersion
				});
				androidJavaObject.CallStatic("start", new object[]
				{
					json
				});
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00021924 File Offset: 0x0001FB24
		public void Cache(string action)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.cache.CacheWrapper", new object[0]))
			{
				androidJavaObject.CallStatic(action, new object[0]);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00021980 File Offset: 0x0001FB80
		public void Request(string json)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.requesters.RequesterWrapper", new object[0]))
			{
				androidJavaObject.CallStatic("request", new object[]
				{
					json
				});
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000219E4 File Offset: 0x0001FBE4
		public void StartAd(string json)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.ads.AdWrapper", new object[0]))
			{
				androidJavaObject.CallStatic("start", new object[]
				{
					json
				});
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00021A48 File Offset: 0x0001FC48
		public bool Banner(string json)
		{
			bool result;
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.ads.AdWrapper", new object[0]))
			{
				result = androidJavaObject.CallStatic<bool>("performAdActions", new object[]
				{
					json
				});
			}
			return result;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00021AB0 File Offset: 0x0001FCB0
		public void Report(string json)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.reporters.ReporterWrapper", new object[0]))
			{
				androidJavaObject.CallStatic("report", new object[]
				{
					json
				});
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00021B14 File Offset: 0x0001FD14
		public void Settings(string json)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.unity.settings.SettingsWrapper", new object[0]))
			{
				androidJavaObject.CallStatic("perform", new object[]
				{
					json
				});
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00021B78 File Offset: 0x0001FD78
		public void EnableLogging(bool shouldLog)
		{
			using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.fyber.utils.FyberLogger", new object[0]))
			{
				androidJavaObject.CallStatic<bool>("enableLogging", new object[]
				{
					shouldLog
				});
			}
		}
	}
}
