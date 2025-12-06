using System;

namespace SocialPoint.Base
{
	// Token: 0x020004A5 RID: 1189
	public interface IDebugLogger
	{
		// Token: 0x060026E0 RID: 9952
		void Log(string message);

		// Token: 0x060026E1 RID: 9953
		void LogWarning(string message);

		// Token: 0x060026E2 RID: 9954
		void LogError(string message);

		// Token: 0x060026E3 RID: 9955
		void LogException(Exception exception);
	}
}
