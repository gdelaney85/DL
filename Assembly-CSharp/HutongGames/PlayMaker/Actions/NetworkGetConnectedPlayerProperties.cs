using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074D RID: 1869
	[Tooltip("Get connected player properties.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetConnectedPlayerProperties : FsmStateAction
	{
		// Token: 0x0600390C RID: 14604 RVA: 0x000F4E9C File Offset: 0x000F309C
		public override void Reset()
		{
			this.index = null;
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x000F4ED4 File Offset: 0x000F30D4
		public override void OnEnter()
		{
			this.getPlayerProperties();
			base.Finish();
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x000F4EE4 File Offset: 0x000F30E4
		private void getPlayerProperties()
		{
			int value = this.index.Value;
			if (value < 0 || value >= Network.connections.Length)
			{
				this.LogError("Player index out of range");
				return;
			}
			NetworkPlayer networkPlayer = Network.connections[value];
			this.IpAddress.Value = networkPlayer.ipAddress;
			this.port.Value = networkPlayer.port;
			this.guid.Value = networkPlayer.guid;
			this.externalIPAddress.Value = networkPlayer.externalIP;
			this.externalPort.Value = networkPlayer.externalPort;
		}

		// Token: 0x04002A73 RID: 10867
		[Tooltip("The player connection index.")]
		[RequiredField]
		public FsmInt index;

		// Token: 0x04002A74 RID: 10868
		[Tooltip("Get the IP address of this player.")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmString IpAddress;

		// Token: 0x04002A75 RID: 10869
		[Tooltip("Get the port of this player.")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002A76 RID: 10870
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GUID for this player, used when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x04002A77 RID: 10871
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmString externalIPAddress;

		// Token: 0x04002A78 RID: 10872
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmInt externalPort;
	}
}
