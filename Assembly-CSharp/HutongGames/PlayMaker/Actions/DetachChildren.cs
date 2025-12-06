using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200066F RID: 1647
	[Tooltip("Unparents all children from the Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DetachChildren : FsmStateAction
	{
		// Token: 0x06003589 RID: 13705 RVA: 0x000E93F8 File Offset: 0x000E75F8
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x000E9404 File Offset: 0x000E7604
		public override void OnEnter()
		{
			DetachChildren.DoDetachChildren(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000E9424 File Offset: 0x000E7624
		private static void DoDetachChildren(GameObject go)
		{
			if (go != null)
			{
				go.transform.DetachChildren();
			}
		}

		// Token: 0x0400268A RID: 9866
		[RequiredField]
		[Tooltip("GameObject to unparent children from.")]
		public FsmOwnerDefault gameObject;
	}
}
