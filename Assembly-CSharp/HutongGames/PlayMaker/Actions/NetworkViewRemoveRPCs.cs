using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000767 RID: 1895
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Remove the RPC function calls accociated with a Game Object.\n\nNOTE: The Game Object must have a NetworkView component attached.")]
	public class NetworkViewRemoveRPCs : ComponentAction<NetworkView>
	{
		// Token: 0x0600396B RID: 14699 RVA: 0x000F60B0 File Offset: 0x000F42B0
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x000F60BC File Offset: 0x000F42BC
		public override void OnEnter()
		{
			this.DoRemoveRPCsFromViewID();
			base.Finish();
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x000F60CC File Offset: 0x000F42CC
		private void DoRemoveRPCsFromViewID()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				Network.RemoveRPCs(base.networkView.viewID);
			}
		}

		// Token: 0x04002AD4 RID: 10964
		[RequiredField]
		[CheckForComponent(typeof(NetworkView))]
		[Tooltip("Remove the RPC function calls accociated with this Game Object.\n\nNOTE: The GameObject must have a NetworkView component attached.")]
		public FsmOwnerDefault gameObject;
	}
}
