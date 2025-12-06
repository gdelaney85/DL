using System;

namespace SocialPoint.Crash
{
	// Token: 0x020004D3 RID: 1235
	public interface ICrashReporter : IDisposable
	{
		// Token: 0x0600289A RID: 10394
		void ForceCrash();

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600289B RID: 10395
		// (set) Token: 0x0600289C RID: 10396
		bool ErrorLogActive { get; set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600289D RID: 10397
		// (set) Token: 0x0600289E RID: 10398
		bool ExceptionLogActive { get; set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600289F RID: 10399
		bool WasEnabled { get; }

		// Token: 0x060028A0 RID: 10400
		void Enable();

		// Token: 0x060028A1 RID: 10401
		void Disable();

		// Token: 0x060028A2 RID: 10402
		void ClearUniqueExceptions();

		// Token: 0x060028A3 RID: 10403
		void ReportHandledException(Exception e);
	}
}
