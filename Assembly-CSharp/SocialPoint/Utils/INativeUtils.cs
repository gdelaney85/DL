using System;

namespace SocialPoint.Utils
{
	// Token: 0x02000599 RID: 1433
	public interface INativeUtils
	{
		// Token: 0x0600315A RID: 12634
		bool IsInstalled(string appId);

		// Token: 0x0600315B RID: 12635
		void OpenApp(string appId);

		// Token: 0x0600315C RID: 12636
		void OpenStore(string appId);

		// Token: 0x0600315D RID: 12637
		void OpenUrl(string url);
	}
}
