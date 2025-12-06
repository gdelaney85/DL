using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000749 RID: 1865
	[Tooltip("Connect to a server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkConnect : FsmStateAction
	{
		// Token: 0x060038FE RID: 14590 RVA: 0x000F4BE4 File Offset: 0x000F2DE4
		public override void Reset()
		{
			this.remoteIP = "127.0.0.1";
			this.remotePort = 25001;
			this.password = string.Empty;
			this.errorEvent = null;
			this.errorString = null;
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x000F4C30 File Offset: 0x000F2E30
		public override void OnEnter()
		{
			NetworkConnectionError networkConnectionError = Network.Connect(this.remoteIP.Value, this.remotePort.Value, this.password.Value);
			if (networkConnectionError != NetworkConnectionError.NoError)
			{
				this.errorString.Value = networkConnectionError.ToString();
				this.LogError(this.errorString.Value);
				base.Fsm.Event(this.errorEvent);
			}
			base.Finish();
		}

		// Token: 0x04002A65 RID: 10853
		[RequiredField]
		[Tooltip("IP address of the host. Either a dotted IP address or a domain name.")]
		public FsmString remoteIP;

		// Token: 0x04002A66 RID: 10854
		[RequiredField]
		[Tooltip("The port on the remote machine to connect to.")]
		public FsmInt remotePort;

		// Token: 0x04002A67 RID: 10855
		[Tooltip("Optional password for the server.")]
		public FsmString password;

		// Token: 0x04002A68 RID: 10856
		[Tooltip("Event to send in case of an error connecting to the server.")]
		[ActionSection("Errors")]
		public FsmEvent errorEvent;

		// Token: 0x04002A69 RID: 10857
		[Tooltip("Store the error string in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmString errorString;
	}
}
