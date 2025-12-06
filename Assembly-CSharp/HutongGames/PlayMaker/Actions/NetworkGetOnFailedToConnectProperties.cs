using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000756 RID: 1878
	[Tooltip("Get the network OnFailedToConnect or MasterServer OnFailedToConnectToMasterServer connection error message.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetOnFailedToConnectProperties : FsmStateAction
	{
		// Token: 0x0600392D RID: 14637 RVA: 0x000F53E4 File Offset: 0x000F35E4
		public override void Reset()
		{
			this.errorLabel = null;
			this.NoErrorEvent = null;
			this.RSAPublicKeyMismatchEvent = null;
			this.InvalidPasswordEvent = null;
			this.ConnectionFailedEvent = null;
			this.TooManyConnectedPlayersEvent = null;
			this.ConnectionBannedEvent = null;
			this.AlreadyConnectedToServerEvent = null;
			this.AlreadyConnectedToAnotherServerEvent = null;
			this.CreateSocketOrThreadFailureEvent = null;
			this.IncorrectParametersEvent = null;
			this.EmptyConnectTargetEvent = null;
			this.InternalDirectConnectFailedEvent = null;
			this.NATTargetNotConnectedEvent = null;
			this.NATTargetConnectionLostEvent = null;
			this.NATPunchthroughFailedEvent = null;
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x000F5464 File Offset: 0x000F3664
		public override void OnEnter()
		{
			this.doGetNetworkErrorInfo();
			base.Finish();
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x000F5474 File Offset: 0x000F3674
		private void doGetNetworkErrorInfo()
		{
			NetworkConnectionError connectionError = Fsm.EventData.ConnectionError;
			this.errorLabel.Value = connectionError.ToString();
			NetworkConnectionError networkConnectionError = connectionError;
			switch (networkConnectionError)
			{
			case NetworkConnectionError.ConnectionFailed:
				if (this.ConnectionFailedEvent != null)
				{
					base.Fsm.Event(this.ConnectionFailedEvent);
				}
				break;
			case NetworkConnectionError.AlreadyConnectedToServer:
				if (this.AlreadyConnectedToServerEvent != null)
				{
					base.Fsm.Event(this.AlreadyConnectedToServerEvent);
				}
				break;
			default:
				switch (networkConnectionError + 5)
				{
				case NetworkConnectionError.NoError:
					if (this.InternalDirectConnectFailedEvent != null)
					{
						base.Fsm.Event(this.InternalDirectConnectFailedEvent);
					}
					break;
				case (NetworkConnectionError)1:
					if (this.EmptyConnectTargetEvent != null)
					{
						base.Fsm.Event(this.EmptyConnectTargetEvent);
					}
					break;
				case (NetworkConnectionError)2:
					if (this.IncorrectParametersEvent != null)
					{
						base.Fsm.Event(this.IncorrectParametersEvent);
					}
					break;
				case (NetworkConnectionError)3:
					if (this.CreateSocketOrThreadFailureEvent != null)
					{
						base.Fsm.Event(this.CreateSocketOrThreadFailureEvent);
					}
					break;
				case (NetworkConnectionError)4:
					if (this.AlreadyConnectedToAnotherServerEvent != null)
					{
						base.Fsm.Event(this.AlreadyConnectedToAnotherServerEvent);
					}
					break;
				case (NetworkConnectionError)5:
					if (this.NoErrorEvent != null)
					{
						base.Fsm.Event(this.NoErrorEvent);
					}
					break;
				default:
					switch (networkConnectionError)
					{
					case NetworkConnectionError.NATTargetNotConnected:
						if (this.NATTargetNotConnectedEvent != null)
						{
							base.Fsm.Event(this.NATTargetNotConnectedEvent);
						}
						break;
					case NetworkConnectionError.NATTargetConnectionLost:
						if (this.NATTargetConnectionLostEvent != null)
						{
							base.Fsm.Event(this.NATTargetConnectionLostEvent);
						}
						break;
					case NetworkConnectionError.NATPunchthroughFailed:
						if (this.NATPunchthroughFailedEvent != null)
						{
							base.Fsm.Event(this.NoErrorEvent);
						}
						break;
					}
					break;
				}
				break;
			case NetworkConnectionError.TooManyConnectedPlayers:
				if (this.TooManyConnectedPlayersEvent != null)
				{
					base.Fsm.Event(this.TooManyConnectedPlayersEvent);
				}
				break;
			case NetworkConnectionError.RSAPublicKeyMismatch:
				if (this.RSAPublicKeyMismatchEvent != null)
				{
					base.Fsm.Event(this.RSAPublicKeyMismatchEvent);
				}
				break;
			case NetworkConnectionError.ConnectionBanned:
				if (this.ConnectionBannedEvent != null)
				{
					base.Fsm.Event(this.ConnectionBannedEvent);
				}
				break;
			case NetworkConnectionError.InvalidPassword:
				if (this.InvalidPasswordEvent != null)
				{
					base.Fsm.Event(this.InvalidPasswordEvent);
				}
				break;
			}
		}

		// Token: 0x04002A92 RID: 10898
		[UIHint(UIHint.Variable)]
		[Tooltip("Error label")]
		public FsmString errorLabel;

		// Token: 0x04002A93 RID: 10899
		[Tooltip("No error occurred.")]
		public FsmEvent NoErrorEvent;

		// Token: 0x04002A94 RID: 10900
		[Tooltip("We presented an RSA public key which does not match what the system we connected to is using.")]
		public FsmEvent RSAPublicKeyMismatchEvent;

		// Token: 0x04002A95 RID: 10901
		[Tooltip("The server is using a password and has refused our connection because we did not set the correct password.")]
		public FsmEvent InvalidPasswordEvent;

		// Token: 0x04002A96 RID: 10902
		[Tooltip("onnection attempt failed, possibly because of internal connectivity problems.")]
		public FsmEvent ConnectionFailedEvent;

		// Token: 0x04002A97 RID: 10903
		[Tooltip("The server is at full capacity, failed to connect.")]
		public FsmEvent TooManyConnectedPlayersEvent;

		// Token: 0x04002A98 RID: 10904
		[Tooltip("We are banned from the system we attempted to connect to (likely temporarily).")]
		public FsmEvent ConnectionBannedEvent;

		// Token: 0x04002A99 RID: 10905
		[Tooltip("We are already connected to this particular server (can happen after fast disconnect/reconnect).")]
		public FsmEvent AlreadyConnectedToServerEvent;

		// Token: 0x04002A9A RID: 10906
		[Tooltip("Cannot connect to two servers at once. Close the connection before connecting again.")]
		public FsmEvent AlreadyConnectedToAnotherServerEvent;

		// Token: 0x04002A9B RID: 10907
		[Tooltip("Internal error while attempting to initialize network interface. Socket possibly already in use.")]
		public FsmEvent CreateSocketOrThreadFailureEvent;

		// Token: 0x04002A9C RID: 10908
		[Tooltip("Incorrect parameters given to Connect function.")]
		public FsmEvent IncorrectParametersEvent;

		// Token: 0x04002A9D RID: 10909
		[Tooltip("No host target given in Connect.")]
		public FsmEvent EmptyConnectTargetEvent;

		// Token: 0x04002A9E RID: 10910
		[Tooltip("Client could not connect internally to same network NAT enabled server.")]
		public FsmEvent InternalDirectConnectFailedEvent;

		// Token: 0x04002A9F RID: 10911
		[Tooltip("The NAT target we are trying to connect to is not connected to the facilitator server.")]
		public FsmEvent NATTargetNotConnectedEvent;

		// Token: 0x04002AA0 RID: 10912
		[Tooltip("Connection lost while attempting to connect to NAT target.")]
		public FsmEvent NATTargetConnectionLostEvent;

		// Token: 0x04002AA1 RID: 10913
		[Tooltip("NAT punchthrough attempt has failed. The cause could be a too restrictive NAT implementation on either endpoints.")]
		public FsmEvent NATPunchthroughFailedEvent;
	}
}
