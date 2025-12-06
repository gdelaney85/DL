using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075D RID: 1885
	[Tooltip("Test if your peer type is client.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkIsClient : FsmStateAction
	{
		// Token: 0x06003945 RID: 14661 RVA: 0x000F5C20 File Offset: 0x000F3E20
		public override void Reset()
		{
			this.isClient = null;
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x000F5C2C File Offset: 0x000F3E2C
		public override void OnEnter()
		{
			this.DoCheckIsClient();
			base.Finish();
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x000F5C3C File Offset: 0x000F3E3C
		private void DoCheckIsClient()
		{
			this.isClient.Value = Network.isClient;
			if (Network.isClient && this.isClientEvent != null)
			{
				base.Fsm.Event(this.isClientEvent);
			}
			else if (!Network.isClient && this.isNotClientEvent != null)
			{
				base.Fsm.Event(this.isNotClientEvent);
			}
		}

		// Token: 0x04002ABE RID: 10942
		[Tooltip("True if running as client.")]
		[UIHint(UIHint.Variable)]
		public FsmBool isClient;

		// Token: 0x04002ABF RID: 10943
		[Tooltip("Event to send if running as client.")]
		public FsmEvent isClientEvent;

		// Token: 0x04002AC0 RID: 10944
		[Tooltip("Event to send if not running as client.")]
		public FsmEvent isNotClientEvent;
	}
}
