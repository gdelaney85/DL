using System;
using SocialPoint.AppEvents;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	// Token: 0x0200053B RID: 1339
	[Obsolete("Use NotificationManager instead")]
	internal abstract class LocalNotificationManager : NotificationManager
	{
		// Token: 0x06002D69 RID: 11625 RVA: 0x000CE148 File Offset: 0x000CC348
		public LocalNotificationManager(MonoBehaviour behaviour, IAppEvents appEvents, ICommandQueue commandQueue) : base(behaviour, appEvents, commandQueue)
		{
		}
	}
}
