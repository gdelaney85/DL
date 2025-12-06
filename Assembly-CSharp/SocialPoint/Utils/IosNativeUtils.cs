using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x0200059B RID: 1435
	public class IosNativeUtils : INativeUtils
	{
		// Token: 0x06003162 RID: 12642 RVA: 0x000D7854 File Offset: 0x000D5A54
		private static bool SPUnityNativeUtilsIsInstalled(string appId)
		{
			throw new NotImplementedException("Only iOS Supported");
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x000D7860 File Offset: 0x000D5A60
		public bool IsInstalled(string appId)
		{
			return IosNativeUtils.SPUnityNativeUtilsIsInstalled(appId);
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x000D7868 File Offset: 0x000D5A68
		public void OpenApp(string appId)
		{
			if (this.IsInstalled(appId))
			{
				this.OpenUrl(appId);
			}
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x000D7880 File Offset: 0x000D5A80
		public void OpenStore(string appId)
		{
			this.OpenUrl(string.Format("itms-apps://itunes.apple.com/app/id{0}", appId));
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x000D7894 File Offset: 0x000D5A94
		public void OpenUrl(string url)
		{
			Application.OpenURL(url);
		}
	}
}
