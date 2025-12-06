using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074F RID: 1871
	[Tooltip("Get if network messages are enabled or disabled.\n\nIf disabled no RPC call execution or network view synchronization takes place")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetIsMessageQueueRunning : FsmStateAction
	{
		// Token: 0x06003914 RID: 14612 RVA: 0x000F4FE4 File Offset: 0x000F31E4
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x000F4FF0 File Offset: 0x000F31F0
		public override void OnEnter()
		{
			this.result.Value = Network.isMessageQueueRunning;
			base.Finish();
		}

		// Token: 0x04002A7B RID: 10875
		[UIHint(UIHint.Variable)]
		[Tooltip("Is Message Queue Running. If this is disabled no RPC call execution or network view synchronization takes place")]
		public FsmBool result;
	}
}
