using System;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x020000BE RID: 190
	internal static class FacebookLogger
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00020728 File Offset: 0x0001E928
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00020730 File Offset: 0x0001E930
		internal static IFacebookLogger Instance { private get; set; } = new FacebookLogger.CustomLogger();

		// Token: 0x060006F5 RID: 1781 RVA: 0x00020738 File Offset: 0x0001E938
		public static void Log(string msg)
		{
			FacebookLogger.Instance.Log(msg);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00020748 File Offset: 0x0001E948
		public static void Log(string format, params string[] args)
		{
			FacebookLogger.Log(string.Format(format, args));
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00020758 File Offset: 0x0001E958
		public static void Info(string msg)
		{
			FacebookLogger.Instance.Info(msg);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00020768 File Offset: 0x0001E968
		public static void Info(string format, params string[] args)
		{
			FacebookLogger.Info(string.Format(format, args));
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00020778 File Offset: 0x0001E978
		public static void Warn(string msg)
		{
			FacebookLogger.Instance.Warn(msg);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00020788 File Offset: 0x0001E988
		public static void Warn(string format, params string[] args)
		{
			FacebookLogger.Warn(string.Format(format, args));
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00020798 File Offset: 0x0001E998
		public static void Error(string msg)
		{
			FacebookLogger.Instance.Error(msg);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000207A8 File Offset: 0x0001E9A8
		public static void Error(string format, params string[] args)
		{
			FacebookLogger.Error(string.Format(format, args));
		}

		// Token: 0x04000628 RID: 1576
		private const string UnityAndroidTag = "Facebook.Unity.FBDebug";

		// Token: 0x020000BF RID: 191
		private class CustomLogger : IFacebookLogger
		{
			// Token: 0x060006FD RID: 1789 RVA: 0x000207B8 File Offset: 0x0001E9B8
			public CustomLogger()
			{
				this.logger = new FacebookLogger.AndroidLogger();
			}

			// Token: 0x060006FE RID: 1790 RVA: 0x000207CC File Offset: 0x0001E9CC
			public void Log(string msg)
			{
				if (Debug.isDebugBuild)
				{
					Debug.Log(msg);
					this.logger.Log(msg);
				}
			}

			// Token: 0x060006FF RID: 1791 RVA: 0x000207EC File Offset: 0x0001E9EC
			public void Info(string msg)
			{
				Debug.Log(msg);
				this.logger.Info(msg);
			}

			// Token: 0x06000700 RID: 1792 RVA: 0x00020800 File Offset: 0x0001EA00
			public void Warn(string msg)
			{
				Debug.LogWarning(msg);
				this.logger.Warn(msg);
			}

			// Token: 0x06000701 RID: 1793 RVA: 0x00020814 File Offset: 0x0001EA14
			public void Error(string msg)
			{
				Debug.LogError(msg);
				this.logger.Error(msg);
			}

			// Token: 0x0400062A RID: 1578
			private IFacebookLogger logger;
		}

		// Token: 0x020000C0 RID: 192
		private class AndroidLogger : IFacebookLogger
		{
			// Token: 0x06000703 RID: 1795 RVA: 0x00020830 File Offset: 0x0001EA30
			public void Log(string msg)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.util.Log"))
				{
					androidJavaClass.CallStatic<int>("v", new object[]
					{
						"Facebook.Unity.FBDebug",
						msg
					});
				}
			}

			// Token: 0x06000704 RID: 1796 RVA: 0x00020894 File Offset: 0x0001EA94
			public void Info(string msg)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.util.Log"))
				{
					androidJavaClass.CallStatic<int>("i", new object[]
					{
						"Facebook.Unity.FBDebug",
						msg
					});
				}
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x000208F8 File Offset: 0x0001EAF8
			public void Warn(string msg)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.util.Log"))
				{
					androidJavaClass.CallStatic<int>("w", new object[]
					{
						"Facebook.Unity.FBDebug",
						msg
					});
				}
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x0002095C File Offset: 0x0001EB5C
			public void Error(string msg)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.util.Log"))
				{
					androidJavaClass.CallStatic<int>("e", new object[]
					{
						"Facebook.Unity.FBDebug",
						msg
					});
				}
			}
		}
	}
}
