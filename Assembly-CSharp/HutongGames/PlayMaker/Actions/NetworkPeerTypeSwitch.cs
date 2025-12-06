using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075F RID: 1887
	[Tooltip("Send Events based on the status of the network interface peer type: Disconneced, Server, Client, Connecting.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkPeerTypeSwitch : FsmStateAction
	{
		// Token: 0x0600394D RID: 14669 RVA: 0x000F5D48 File Offset: 0x000F3F48
		public override void Reset()
		{
			this.isDisconnected = null;
			this.isServer = null;
			this.isClient = null;
			this.isConnecting = null;
			this.everyFrame = false;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x000F5D70 File Offset: 0x000F3F70
		public override void OnEnter()
		{
			this.DoNetworkPeerTypeSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x000F5D8C File Offset: 0x000F3F8C
		public override void OnUpdate()
		{
			this.DoNetworkPeerTypeSwitch();
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x000F5D94 File Offset: 0x000F3F94
		private void DoNetworkPeerTypeSwitch()
		{
			switch (Network.peerType)
			{
			case NetworkPeerType.Disconnected:
				base.Fsm.Event(this.isDisconnected);
				break;
			case NetworkPeerType.Server:
				base.Fsm.Event(this.isServer);
				break;
			case NetworkPeerType.Client:
				base.Fsm.Event(this.isClient);
				break;
			case NetworkPeerType.Connecting:
				base.Fsm.Event(this.isConnecting);
				break;
			}
		}

		// Token: 0x04002AC4 RID: 10948
		[Tooltip("Event to send if no client connection running. Server not initialized.")]
		public FsmEvent isDisconnected;

		// Token: 0x04002AC5 RID: 10949
		[Tooltip("Event to send if running as server.")]
		public FsmEvent isServer;

		// Token: 0x04002AC6 RID: 10950
		[Tooltip("Event to send if running as client.")]
		public FsmEvent isClient;

		// Token: 0x04002AC7 RID: 10951
		[Tooltip("Event to send attempting to connect to a server.")]
		public FsmEvent isConnecting;

		// Token: 0x04002AC8 RID: 10952
		[Tooltip("Repeat every frame. Useful if you're waiting for a particular network state.")]
		public bool everyFrame;
	}
}
