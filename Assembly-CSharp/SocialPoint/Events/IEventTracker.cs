using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;

namespace SocialPoint.Events
{
	// Token: 0x020004E4 RID: 1252
	public interface IEventTracker : IDisposable
	{
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600294F RID: 10575
		// (remove) Token: 0x06002950 RID: 10576
		event EventDataSetupDelegate DataSetup;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002951 RID: 10577
		// (remove) Token: 0x06002952 RID: 10578
		event EventTrackerErrorDelegate GeneralError;

		// Token: 0x06002953 RID: 10579
		void Start();

		// Token: 0x06002954 RID: 10580
		void Stop();

		// Token: 0x06002955 RID: 10581
		void Reset();

		// Token: 0x06002956 RID: 10582
		bool Send();

		// Token: 0x06002957 RID: 10583
		void TrackSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x06002958 RID: 10584
		void TrackUrgentSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x06002959 RID: 10585
		void TrackEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x0600295A RID: 10586
		void TrackFunnel(FunnelOperation op);

		// Token: 0x0600295B RID: 10587
		void TrackLevelUp(int lvl, AttrDic data = null);

		// Token: 0x0600295C RID: 10588
		void TrackResource(ResourceOperation op);
	}
}
