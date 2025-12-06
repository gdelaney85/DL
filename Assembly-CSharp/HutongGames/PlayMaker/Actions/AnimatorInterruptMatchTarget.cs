using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D3 RID: 1491
	[Tooltip("Interrupts the automatic target matching. CompleteMatch will make the gameobject match the target completely at the next frame.")]
	[ActionCategory(ActionCategory.Animator)]
	public class AnimatorInterruptMatchTarget : FsmStateAction
	{
		// Token: 0x060032F0 RID: 13040 RVA: 0x000DF9DC File Offset: 0x000DDBDC
		public override void Reset()
		{
			this.gameObject = null;
			this.completeMatch = true;
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x000DF9F4 File Offset: 0x000DDBF4
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			Animator component = ownerDefaultTarget.GetComponent<Animator>();
			if (component != null)
			{
				component.InterruptMatchTarget(this.completeMatch.Value);
			}
			base.Finish();
		}

		// Token: 0x040023CA RID: 9162
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023CB RID: 9163
		[Tooltip("Will make the gameobject match the target completely at the next frame")]
		public FsmBool completeMatch;
	}
}
