using System;

namespace SocialPoint.Crash
{
	// Token: 0x020004D2 RID: 1234
	public class EmptyCrashReporter : IDisposable, ICrashReporter
	{
		// Token: 0x0600288E RID: 10382 RVA: 0x000BF508 File Offset: 0x000BD708
		public void ForceCrash()
		{
			string text = null;
			text.Clone();
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x000BF520 File Offset: 0x000BD720
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x000BF528 File Offset: 0x000BD728
		public bool ErrorLogActive { get; set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x000BF534 File Offset: 0x000BD734
		// (set) Token: 0x06002892 RID: 10386 RVA: 0x000BF53C File Offset: 0x000BD73C
		public bool ExceptionLogActive { get; set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x000BF548 File Offset: 0x000BD748
		// (set) Token: 0x06002894 RID: 10388 RVA: 0x000BF550 File Offset: 0x000BD750
		public bool WasEnabled { get; private set; }

		// Token: 0x06002895 RID: 10389 RVA: 0x000BF55C File Offset: 0x000BD75C
		public void Enable()
		{
			this.WasEnabled = true;
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x000BF568 File Offset: 0x000BD768
		public void Disable()
		{
			this.WasEnabled = false;
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000BF574 File Offset: 0x000BD774
		public void Dispose()
		{
			this.Disable();
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000BF57C File Offset: 0x000BD77C
		public void ClearUniqueExceptions()
		{
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000BF580 File Offset: 0x000BD780
		public void ReportHandledException(Exception e)
		{
		}
	}
}
