using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000751 RID: 1873
	[Tooltip("Get the local network player properties")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetLocalPlayerProperties : FsmStateAction
	{
		// Token: 0x0600391C RID: 14620 RVA: 0x000F5148 File Offset: 0x000F3348
		public override void Reset()
		{
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x000F5170 File Offset: 0x000F3370
		public override void OnEnter()
		{
			this.IpAddress.Value = Network.player.ipAddress;
			this.port.Value = Network.player.port;
			this.guid.Value = Network.player.guid;
			this.externalIPAddress.Value = Network.player.externalIP;
			this.externalPort.Value = Network.player.externalPort;
			base.Finish();
		}

		// Token: 0x04002A83 RID: 10883
		[UIHint(UIHint.Variable)]
		[Tooltip("The IP address of this player.")]
		public FsmString IpAddress;

		// Token: 0x04002A84 RID: 10884
		[UIHint(UIHint.Variable)]
		[Tooltip("The port of this player.")]
		public FsmInt port;

		// Token: 0x04002A85 RID: 10885
		[UIHint(UIHint.Variable)]
		[Tooltip("The GUID for this player, used when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x04002A86 RID: 10886
		[Tooltip("The external IP address of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmString externalIPAddress;

		// Token: 0x04002A87 RID: 10887
		[Tooltip("Returns the external port of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmInt externalPort;
	}
}
