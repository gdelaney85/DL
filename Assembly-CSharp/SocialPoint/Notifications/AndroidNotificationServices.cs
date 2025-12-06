using System;
using System.Collections.Generic;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	// Token: 0x02000534 RID: 1332
	public class AndroidNotificationServices : BaseNotificationServices
	{
		// Token: 0x06002D36 RID: 11574 RVA: 0x000CDB08 File Offset: 0x000CBD08
		public AndroidNotificationServices(MonoBehaviour behaviour, ICommandQueue commandqueue) : base(behaviour, commandqueue)
		{
			this._notifClass = new AndroidJavaClass("es.socialpoint.unity.notification.NotificationBridge");
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000CDB30 File Offset: 0x000CBD30
		private int ColorToInt(Color c)
		{
			return ((int)(c.r * 255f) << 16) + ((int)(c.g * 255f) << 8) + (int)(c.b * 255f);
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000CDB64 File Offset: 0x000CBD64
		public override void Schedule(Notification notif)
		{
			if (this._notifClass != null)
			{
				this._notifClass.CallStatic("schedule", new object[]
				{
					0,
					notif.FireDelay,
					notif.Title,
					notif.Message
				});
			}
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000CDBBC File Offset: 0x000CBDBC
		public override void ClearReceived()
		{
			this._notifications.Clear();
			if (this._notifClass != null)
			{
				this._notifClass.CallStatic("clearReceived", new object[0]);
			}
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000CDBF8 File Offset: 0x000CBDF8
		public override void CancelPending()
		{
			if (this._notifClass != null)
			{
				this._notifClass.CallStatic("cancelPending", new object[0]);
			}
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000CDC1C File Offset: 0x000CBE1C
		public override void RegisterForRemote()
		{
			if (this._notifClass != null)
			{
				this._notifClass.CallStatic("registerForRemote", new object[0]);
				base.WaitForRemoteToken(() => this._notifClass.CallStatic<string>("getNotificationToken", new object[0]));
			}
		}

		// Token: 0x0400207D RID: 8317
		private const string PlayerPrefsIdsKey = "AndroidNotificationScheduledList";

		// Token: 0x0400207E RID: 8318
		private const string FullClassName = "es.socialpoint.unity.notification.NotificationBridge";

		// Token: 0x0400207F RID: 8319
		private List<int> _notifications = new List<int>();

		// Token: 0x04002080 RID: 8320
		private AndroidJavaClass _notifClass;
	}
}
