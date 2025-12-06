using System;

namespace Facebook.Unity
{
	// Token: 0x020000C2 RID: 194
	internal interface IFacebookLogger
	{
		// Token: 0x06000707 RID: 1799
		void Log(string msg);

		// Token: 0x06000708 RID: 1800
		void Info(string msg);

		// Token: 0x06000709 RID: 1801
		void Warn(string msg);

		// Token: 0x0600070A RID: 1802
		void Error(string msg);
	}
}
