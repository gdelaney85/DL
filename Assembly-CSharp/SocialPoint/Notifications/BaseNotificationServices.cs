using System;
using System.Collections;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	// Token: 0x02000535 RID: 1333
	public abstract class BaseNotificationServices : INotificationServices
	{
		// Token: 0x06002D3D RID: 11581 RVA: 0x000CDC6C File Offset: 0x000CBE6C
		public BaseNotificationServices(MonoBehaviour behaviour, ICommandQueue commandqueue = null)
		{
			if (behaviour == null)
			{
				throw new ArgumentNullException("behaviour", "behaviour cannot be null or empty!");
			}
			this._behaviour = behaviour;
			this._commandQueue = commandqueue;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000CDCAC File Offset: 0x000CBEAC
		protected void WaitForRemoteToken(BaseNotificationServices.PollPushNotificationToken pollDelegate)
		{
			this._behaviour.StartCoroutine(this.CheckPushNotificationToken(pollDelegate));
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000CDCC4 File Offset: 0x000CBEC4
		private IEnumerator CheckPushNotificationToken(BaseNotificationServices.PollPushNotificationToken pollDelegate)
		{
			while (this._pushToken == null)
			{
				this._pushToken = pollDelegate();
				yield return null;
			}
			this.SendPushToken(this._pushToken);
			this.SendDeviceToken(this._pushToken);
			yield break;
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x000CDCF0 File Offset: 0x000CBEF0
		private void SendPushToken(string pushToken)
		{
			string @string = PlayerPrefs.GetString("notifications_push_token");
			if (this._commandQueue != null && !string.IsNullOrEmpty(pushToken) && pushToken != @string)
			{
				this._commandQueue.Add(new PushEnabledCommand(pushToken), delegate(Command cmd, Error err, Attr attr)
				{
					if (Error.IsNullOrEmpty(err))
					{
						PlayerPrefs.SetString("notifications_push_token", pushToken);
					}
				});
			}
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x000CDD64 File Offset: 0x000CBF64
		public void RegisterPushToken(Action<string> action)
		{
			this._onDeviceTokenSend = (Action<string>)Delegate.Combine(this._onDeviceTokenSend, action);
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000CDD80 File Offset: 0x000CBF80
		public void SendDeviceToken(string token)
		{
			if (this._onDeviceTokenSend != null)
			{
				this._onDeviceTokenSend(token);
			}
		}

		// Token: 0x06002D43 RID: 11587
		public abstract void Schedule(Notification notif);

		// Token: 0x06002D44 RID: 11588
		public abstract void ClearReceived();

		// Token: 0x06002D45 RID: 11589
		public abstract void CancelPending();

		// Token: 0x06002D46 RID: 11590
		public abstract void RegisterForRemote();

		// Token: 0x04002081 RID: 8321
		private const string kPushTokenKey = "notifications_push_token";

		// Token: 0x04002082 RID: 8322
		private Action<string> _onDeviceTokenSend;

		// Token: 0x04002083 RID: 8323
		private MonoBehaviour _behaviour;

		// Token: 0x04002084 RID: 8324
		private ICommandQueue _commandQueue;

		// Token: 0x04002085 RID: 8325
		private string _pushToken;

		// Token: 0x02000E62 RID: 3682
		// (Invoke) Token: 0x06006F46 RID: 28486
		protected delegate string PollPushNotificationToken();
	}
}
