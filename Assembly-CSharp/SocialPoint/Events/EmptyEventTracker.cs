using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;

namespace SocialPoint.Events
{
	// Token: 0x020004DF RID: 1247
	public class EmptyEventTracker : IDisposable, IEventTracker
	{
		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002935 RID: 10549 RVA: 0x000C13A8 File Offset: 0x000BF5A8
		// (remove) Token: 0x06002936 RID: 10550 RVA: 0x000C13AC File Offset: 0x000BF5AC
		public event EventTrackerErrorDelegate GeneralError
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002937 RID: 10551 RVA: 0x000C13B0 File Offset: 0x000BF5B0
		// (remove) Token: 0x06002938 RID: 10552 RVA: 0x000C13B4 File Offset: 0x000BF5B4
		public event EventDataSetupDelegate DataSetup
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000C13B8 File Offset: 0x000BF5B8
		public void Start()
		{
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000C13BC File Offset: 0x000BF5BC
		public void Stop()
		{
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000C13C0 File Offset: 0x000BF5C0
		public void Reset()
		{
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000C13C4 File Offset: 0x000BF5C4
		public void Dispose()
		{
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000C13C8 File Offset: 0x000BF5C8
		public bool Send()
		{
			return true;
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000C13CC File Offset: 0x000BF5CC
		public void TrackSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000C13D0 File Offset: 0x000BF5D0
		public void TrackUrgentSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000C13D4 File Offset: 0x000BF5D4
		public void TrackEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000C13D8 File Offset: 0x000BF5D8
		public void TrackFunnel(FunnelOperation op)
		{
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000C13DC File Offset: 0x000BF5DC
		public void TrackLevelUp(int lvl, AttrDic data = null)
		{
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000C13E0 File Offset: 0x000BF5E0
		public void TrackResource(ResourceOperation op)
		{
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000C13E4 File Offset: 0x000BF5E4
		public void TrackGameLoaded()
		{
		}
	}
}
