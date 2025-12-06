using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000757 RID: 1879
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the next connected player properties. \nEach time this action is called it gets the next child of a GameObject.This lets you quickly loop through all the connected player to perform actions on them.")]
	public class NetworkGetNextConnectedPlayerProperties : FsmStateAction
	{
		// Token: 0x06003931 RID: 14641 RVA: 0x000F570C File Offset: 0x000F390C
		public override void Reset()
		{
			this.finishedEvent = null;
			this.loopEvent = null;
			this.index = null;
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x000F5754 File Offset: 0x000F3954
		public override void OnEnter()
		{
			this.DoGetNextPlayerProperties();
			base.Finish();
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x000F5764 File Offset: 0x000F3964
		private void DoGetNextPlayerProperties()
		{
			if (this.nextItemIndex >= Network.connections.Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			NetworkPlayer networkPlayer = Network.connections[this.nextItemIndex];
			this.index.Value = this.nextItemIndex;
			this.IpAddress.Value = networkPlayer.ipAddress;
			this.port.Value = networkPlayer.port;
			this.guid.Value = networkPlayer.guid;
			this.externalIPAddress.Value = networkPlayer.externalIP;
			this.externalPort.Value = networkPlayer.externalPort;
			if (this.nextItemIndex >= Network.connections.Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			this.nextItemIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x04002AA2 RID: 10914
		[Tooltip("Event to send for looping.")]
		[ActionSection("Set up")]
		public FsmEvent loopEvent;

		// Token: 0x04002AA3 RID: 10915
		[Tooltip("Event to send when there are no more children.")]
		public FsmEvent finishedEvent;

		// Token: 0x04002AA4 RID: 10916
		[ActionSection("Result")]
		[Tooltip("The player connection index.")]
		[UIHint(UIHint.Variable)]
		public FsmInt index;

		// Token: 0x04002AA5 RID: 10917
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the IP address of this player.")]
		public FsmString IpAddress;

		// Token: 0x04002AA6 RID: 10918
		[Tooltip("Get the port of this player.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002AA7 RID: 10919
		[Tooltip("Get the GUID for this player, used when connecting with NAT punchthrough.")]
		[UIHint(UIHint.Variable)]
		public FsmString guid;

		// Token: 0x04002AA8 RID: 10920
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		public FsmString externalIPAddress;

		// Token: 0x04002AA9 RID: 10921
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		public FsmInt externalPort;

		// Token: 0x04002AAA RID: 10922
		private int nextItemIndex;
	}
}
