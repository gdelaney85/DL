using System;

namespace SocialPoint.Notifications
{
	// Token: 0x02000536 RID: 1334
	public class EmptyNotificationServices : INotificationServices
	{
		// Token: 0x06002D48 RID: 11592 RVA: 0x000CDDA4 File Offset: 0x000CBFA4
		public void Schedule(Notification notif)
		{
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000CDDA8 File Offset: 0x000CBFA8
		public void ClearReceived()
		{
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000CDDAC File Offset: 0x000CBFAC
		public void CancelPending()
		{
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x000CDDB0 File Offset: 0x000CBFB0
		public void RegisterForRemote()
		{
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x000CDDB4 File Offset: 0x000CBFB4
		public void RegisterPushToken(Action<string> action)
		{
		}
	}
}
