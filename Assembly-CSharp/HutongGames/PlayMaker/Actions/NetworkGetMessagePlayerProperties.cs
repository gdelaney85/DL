using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000753 RID: 1875
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the network OnPlayerConnected or OnPlayerDisConnected message player info.")]
	public class NetworkGetMessagePlayerProperties : FsmStateAction
	{
		// Token: 0x06003922 RID: 14626 RVA: 0x000F5230 File Offset: 0x000F3430
		public override void Reset()
		{
			this.IpAddress = null;
			this.port = null;
			this.guid = null;
			this.externalIPAddress = null;
			this.externalPort = null;
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x000F5258 File Offset: 0x000F3458
		public override void OnEnter()
		{
			this.doGetOnPLayerConnectedProperties();
			base.Finish();
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x000F5268 File Offset: 0x000F3468
		private void doGetOnPLayerConnectedProperties()
		{
			NetworkPlayer player = Fsm.EventData.Player;
			Debug.Log("hello " + player.ipAddress);
			this.IpAddress.Value = player.ipAddress;
			this.port.Value = player.port;
			this.guid.Value = player.guid;
			this.externalIPAddress.Value = player.externalIP;
			this.externalPort.Value = player.externalPort;
			base.Finish();
		}

		// Token: 0x04002A89 RID: 10889
		[Tooltip("Get the IP address of this connected player.")]
		[UIHint(UIHint.Variable)]
		public FsmString IpAddress;

		// Token: 0x04002A8A RID: 10890
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the port of this connected player.")]
		public FsmInt port;

		// Token: 0x04002A8B RID: 10891
		[Tooltip("Get the GUID for this connected player, used when connecting with NAT punchthrough.")]
		[UIHint(UIHint.Variable)]
		public FsmString guid;

		// Token: 0x04002A8C RID: 10892
		[Tooltip("Get the external IP address of the network interface. This will only be populated after some external connection has been made.")]
		[UIHint(UIHint.Variable)]
		public FsmString externalIPAddress;

		// Token: 0x04002A8D RID: 10893
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the external port of the network interface. This will only be populated after some external connection has been made.")]
		public FsmInt externalPort;
	}
}
