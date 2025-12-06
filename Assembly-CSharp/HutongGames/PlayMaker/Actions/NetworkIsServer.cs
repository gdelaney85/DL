using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075E RID: 1886
	[Tooltip("Test if your peer type is server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkIsServer : FsmStateAction
	{
		// Token: 0x06003949 RID: 14665 RVA: 0x000F5CB4 File Offset: 0x000F3EB4
		public override void Reset()
		{
			this.isServer = null;
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x000F5CC0 File Offset: 0x000F3EC0
		public override void OnEnter()
		{
			this.DoCheckIsServer();
			base.Finish();
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x000F5CD0 File Offset: 0x000F3ED0
		private void DoCheckIsServer()
		{
			this.isServer.Value = Network.isServer;
			if (Network.isServer && this.isServerEvent != null)
			{
				base.Fsm.Event(this.isServerEvent);
			}
			else if (!Network.isServer && this.isNotServerEvent != null)
			{
				base.Fsm.Event(this.isNotServerEvent);
			}
		}

		// Token: 0x04002AC1 RID: 10945
		[UIHint(UIHint.Variable)]
		[Tooltip("True if running as server.")]
		public FsmBool isServer;

		// Token: 0x04002AC2 RID: 10946
		[Tooltip("Event to send if running as server.")]
		public FsmEvent isServerEvent;

		// Token: 0x04002AC3 RID: 10947
		[Tooltip("Event to send if not running as server.")]
		public FsmEvent isNotServerEvent;
	}
}
