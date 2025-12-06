using System;

namespace SocialPoint.Utils
{
	// Token: 0x020005A5 RID: 1445
	public class NativeUtils
	{
		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x000D82E8 File Offset: 0x000D64E8
		private static INativeUtils Utils
		{
			get
			{
				if (NativeUtils._nativeUtils == null)
				{
					NativeUtils._nativeUtils = new AndroidNativeUtils();
				}
				return NativeUtils._nativeUtils;
			}
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x000D8304 File Offset: 0x000D6504
		public static bool IsInstalled(string appId)
		{
			return NativeUtils.Utils.IsInstalled(appId);
		}

		// Token: 0x060031A3 RID: 12707 RVA: 0x000D8314 File Offset: 0x000D6514
		public static void OpenApp(string appId)
		{
			NativeUtils.Utils.OpenApp(appId);
		}

		// Token: 0x060031A4 RID: 12708 RVA: 0x000D8324 File Offset: 0x000D6524
		public static void OpenStore(string appId)
		{
			NativeUtils.Utils.OpenStore(appId);
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x000D8334 File Offset: 0x000D6534
		public static void OpenUrl(string url)
		{
			NativeUtils.Utils.OpenUrl(url);
		}

		// Token: 0x04002288 RID: 8840
		private static INativeUtils _nativeUtils;
	}
}
