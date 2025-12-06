using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Notifications
{
	// Token: 0x0200053A RID: 1338
	public abstract class NotificationManager : IDisposable
	{
		// Token: 0x06002D5B RID: 11611 RVA: 0x000CDE88 File Offset: 0x000CC088
		public NotificationManager(MonoBehaviour behaviour, IAppEvents appEvents, ICommandQueue commandQueue)
		{
			if (behaviour == null)
			{
				throw new ArgumentNullException("behaviour", "behaviour cannot be null or empty!");
			}
			if (appEvents == null)
			{
				throw new ArgumentNullException("appEvents", "appEvents cannot be null or empty!");
			}
			this._appEvents = appEvents;
			this.Services = new AndroidNotificationServices(behaviour, commandQueue);
			this.Init();
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000CDEF4 File Offset: 0x000CC0F4
		public NotificationManager(INotificationServices services, IAppEvents appEvents)
		{
			this._appEvents = appEvents;
			this.Services = services;
			this.Init();
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x000CDF28 File Offset: 0x000CC128
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x000CDF1C File Offset: 0x000CC11C
		public INotificationServices Services { get; private set; }

		// Token: 0x06002D5F RID: 11615 RVA: 0x000CDF30 File Offset: 0x000CC130
		private void Init()
		{
			if (this.Services == null)
			{
				throw new ArgumentNullException("services", "services cannot be null or empty!");
			}
			if (this._appEvents == null)
			{
				throw new ArgumentNullException("appEvents", "appEvents cannot be null or empty!");
			}
			this._appEvents.RegisterWillGoBackground(-50, new Action(this.OnGoToBackground));
			this._appEvents.WasOnBackground += this.OnComeFromBackground;
			this._appEvents.WasCovered += this.OnComeFromBackground;
			this._appEvents.ApplicationQuit += this.OnGoToBackground;
			this.Reset();
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000CDFD8 File Offset: 0x000CC1D8
		public virtual void Dispose()
		{
			this._appEvents.UnregisterWillGoBackground(new Action(this.OnGoToBackground));
			this._appEvents.WasOnBackground -= this.OnComeFromBackground;
			this._appEvents.WasCovered -= this.OnComeFromBackground;
			this._appEvents.ApplicationQuit -= this.OnGoToBackground;
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000CE044 File Offset: 0x000CC244
		protected virtual void AddGameNotifications()
		{
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x000CE048 File Offset: 0x000CC248
		[Obsolete("Use AddNotification(Notification notification)")]
		protected void AddNotification(string action, string message, DateTime dateTime, int numBadge = 0)
		{
			this.AddNotification(new Notification
			{
				Title = action,
				Message = message,
				FireDate = dateTime
			});
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000CE078 File Offset: 0x000CC278
		[Obsolete("Use AddNotification(Notification notification)")]
		protected void AddNotification(string action, string message, long timeStamp, int numBadge = 0)
		{
			this.AddNotification(action, message, timeStamp.ToDateTime(), numBadge);
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000CE08C File Offset: 0x000CC28C
		protected void AddNotification(Notification notification)
		{
			this._notifications.Add(notification);
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000CE09C File Offset: 0x000CC29C
		private void Reset()
		{
			this.Services.CancelPending();
			this.Services.ClearReceived();
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000CE0B4 File Offset: 0x000CC2B4
		public void RegisterForRemote()
		{
			this.Services.RegisterForRemote();
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000CE0C4 File Offset: 0x000CC2C4
		private void OnGoToBackground()
		{
			this.AddGameNotifications();
			foreach (Notification notif in this._notifications)
			{
				this.Services.Schedule(notif);
			}
			this._notifications.Clear();
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000CE140 File Offset: 0x000CC340
		private void OnComeFromBackground()
		{
			this.Reset();
		}

		// Token: 0x0400208B RID: 8331
		private IAppEvents _appEvents;

		// Token: 0x0400208C RID: 8332
		private List<Notification> _notifications = new List<Notification>();
	}
}
