using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074A RID: 1866
	[Tooltip("Destroy the object across the network.\n\nThe object is destroyed locally and remotely.\n\nOptionally remove any RPCs accociated with the object.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkDestroy : ComponentAction<NetworkView>
	{
		// Token: 0x06003901 RID: 14593 RVA: 0x000F4CB0 File Offset: 0x000F2EB0
		public override void Reset()
		{
			this.gameObject = null;
			this.removeRPCs = true;
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x000F4CC8 File Offset: 0x000F2EC8
		public override void OnEnter()
		{
			this.DoDestroy();
			base.Finish();
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x000F4CD8 File Offset: 0x000F2ED8
		private void DoDestroy()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			if (this.removeRPCs.Value)
			{
				Network.RemoveRPCs(base.networkView.owner);
			}
			Network.DestroyPlayerObjects(base.networkView.owner);
		}

		// Token: 0x04002A6A RID: 10858
		[Tooltip("The Game Object to destroy.\nNOTE: The Game Object must have a NetworkView attached.")]
		[RequiredField]
		[CheckForComponent(typeof(NetworkView))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002A6B RID: 10859
		[Tooltip("Remove all RPC calls associated with the Game Object.")]
		public FsmBool removeRPCs;
	}
}
