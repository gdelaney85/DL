using System;

namespace SocialPoint.Notifications
{
	// Token: 0x02000537 RID: 1335
	public interface INotificationServices
	{
		// Token: 0x06002D4D RID: 11597
		void Schedule(Notification notif);

		// Token: 0x06002D4E RID: 11598
		void ClearReceived();

		// Token: 0x06002D4F RID: 11599
		void CancelPending();

		// Token: 0x06002D50 RID: 11600
		void RegisterForRemote();

		// Token: 0x06002D51 RID: 11601
		void RegisterPushToken(Action<string> action);
	}
}
