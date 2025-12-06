using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000769 RID: 1897
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Start a server.")]
	public class StartServer : FsmStateAction
	{
		// Token: 0x06003972 RID: 14706 RVA: 0x000F615C File Offset: 0x000F435C
		public override void Reset()
		{
			this.connections = 32;
			this.listenPort = 25001;
			this.incomingPassword = string.Empty;
			this.errorEvent = null;
			this.errorString = null;
			this.useNAT = false;
			this.useSecurityLayer = false;
			this.runInBackground = true;
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000F61C8 File Offset: 0x000F43C8
		public override void OnEnter()
		{
			Network.incomingPassword = this.incomingPassword.Value;
			if (this.useSecurityLayer.Value)
			{
				Network.InitializeSecurity();
			}
			if (this.runInBackground.Value)
			{
				Application.runInBackground = true;
			}
			NetworkConnectionError networkConnectionError = Network.InitializeServer(this.connections.Value, this.listenPort.Value, this.useNAT.Value);
			if (networkConnectionError != NetworkConnectionError.NoError)
			{
				this.errorString.Value = networkConnectionError.ToString();
				this.LogError(this.errorString.Value);
				base.Fsm.Event(this.errorEvent);
			}
			base.Finish();
		}

		// Token: 0x04002AD6 RID: 10966
		[Tooltip("The number of allowed incoming connections/number of players allowed in the game.")]
		[RequiredField]
		public FsmInt connections;

		// Token: 0x04002AD7 RID: 10967
		[Tooltip("The port number we want to listen to.")]
		[RequiredField]
		public FsmInt listenPort;

		// Token: 0x04002AD8 RID: 10968
		[Tooltip("Sets the password for the server. This must be matched in the NetworkConnect action.")]
		public FsmString incomingPassword;

		// Token: 0x04002AD9 RID: 10969
		[Tooltip("Sets the NAT punchthrough functionality.")]
		public FsmBool useNAT;

		// Token: 0x04002ADA RID: 10970
		[Tooltip("Unity handles the network layer by providing secure connections if you wish to use them. \nMost games will want to use secure connections. However, they add up to 15 bytes per packet and take time to compute so you may wish to limit usage to deployed games only.")]
		public FsmBool useSecurityLayer;

		// Token: 0x04002ADB RID: 10971
		[Tooltip("Run the server in the background, even if it doesn't have focus.")]
		public FsmBool runInBackground;

		// Token: 0x04002ADC RID: 10972
		[ActionSection("Errors")]
		[Tooltip("Event to send in case of an error creating the server.")]
		public FsmEvent errorEvent;

		// Token: 0x04002ADD RID: 10973
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the error string in a variable.")]
		public FsmString errorString;
	}
}
