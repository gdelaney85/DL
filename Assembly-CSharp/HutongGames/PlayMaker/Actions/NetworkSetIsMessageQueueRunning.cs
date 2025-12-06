using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000760 RID: 1888
	[Tooltip("Enable or disable the processing of network messages.\n\nIf this is disabled no RPC call execution or network view synchronization takes place.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetIsMessageQueueRunning : FsmStateAction
	{
		// Token: 0x06003952 RID: 14674 RVA: 0x000F5E24 File Offset: 0x000F4024
		public override void Reset()
		{
			this.isMessageQueueRunning = null;
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x000F5E30 File Offset: 0x000F4030
		public override void OnEnter()
		{
			Network.isMessageQueueRunning = this.isMessageQueueRunning.Value;
			base.Finish();
		}

		// Token: 0x04002AC9 RID: 10953
		[Tooltip("Is Message Queue Running. If this is disabled no RPC call execution or network view synchronization takes place")]
		public FsmBool isMessageQueueRunning;
	}
}
