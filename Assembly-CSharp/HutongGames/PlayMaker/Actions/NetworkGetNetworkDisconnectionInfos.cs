using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000755 RID: 1877
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the network OnDisconnectedFromServer.")]
	public class NetworkGetNetworkDisconnectionInfos : FsmStateAction
	{
		// Token: 0x06003929 RID: 14633 RVA: 0x000F532C File Offset: 0x000F352C
		public override void Reset()
		{
			this.disconnectionLabel = null;
			this.lostConnectionEvent = null;
			this.disConnectedEvent = null;
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x000F5344 File Offset: 0x000F3544
		public override void OnEnter()
		{
			this.doGetNetworkDisconnectionInfo();
			base.Finish();
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x000F5354 File Offset: 0x000F3554
		private void doGetNetworkDisconnectionInfo()
		{
			NetworkDisconnection disconnectionInfo = Fsm.EventData.DisconnectionInfo;
			this.disconnectionLabel.Value = disconnectionInfo.ToString();
			NetworkDisconnection networkDisconnection = disconnectionInfo;
			if (networkDisconnection != NetworkDisconnection.Disconnected)
			{
				if (networkDisconnection == NetworkDisconnection.LostConnection)
				{
					if (this.lostConnectionEvent != null)
					{
						base.Fsm.Event(this.lostConnectionEvent);
					}
				}
			}
			else if (this.disConnectedEvent != null)
			{
				base.Fsm.Event(this.disConnectedEvent);
			}
		}

		// Token: 0x04002A8F RID: 10895
		[Tooltip("Disconnection label")]
		[UIHint(UIHint.Variable)]
		public FsmString disconnectionLabel;

		// Token: 0x04002A90 RID: 10896
		[Tooltip("The connection to the system has been lost, no reliable packets could be delivered.")]
		public FsmEvent lostConnectionEvent;

		// Token: 0x04002A91 RID: 10897
		[Tooltip("The connection to the system has been closed.")]
		public FsmEvent disConnectedEvent;
	}
}
