using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200066E RID: 1646
	[Tooltip("Destroys the Owner of the Fsm! Useful for spawned Prefabs that need to kill themselves, e.g., a projectile that explodes on impact.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DestroySelf : FsmStateAction
	{
		// Token: 0x06003586 RID: 13702 RVA: 0x000E9390 File Offset: 0x000E7590
		public override void Reset()
		{
			this.detachChildren = false;
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x000E93A0 File Offset: 0x000E75A0
		public override void OnEnter()
		{
			if (base.Owner != null)
			{
				if (this.detachChildren.Value)
				{
					base.Owner.transform.DetachChildren();
				}
				UnityEngine.Object.Destroy(base.Owner);
			}
			base.Finish();
		}

		// Token: 0x04002689 RID: 9865
		[Tooltip("Detach children before destroying the Owner.")]
		public FsmBool detachChildren;
	}
}
