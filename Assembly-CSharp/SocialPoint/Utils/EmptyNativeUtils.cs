using System;

namespace SocialPoint.Utils
{
	// Token: 0x02000598 RID: 1432
	public class EmptyNativeUtils : INativeUtils
	{
		// Token: 0x06003156 RID: 12630 RVA: 0x000D7798 File Offset: 0x000D5998
		public bool IsInstalled(string appId)
		{
			return false;
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x000D779C File Offset: 0x000D599C
		public void OpenApp(string appId)
		{
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x000D77A0 File Offset: 0x000D59A0
		public void OpenStore(string appId)
		{
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x000D77A4 File Offset: 0x000D59A4
		public void OpenUrl(string url)
		{
		}
	}
}
