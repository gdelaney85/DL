using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000610 RID: 1552
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Sets a trigger parameter to active. Triggers are parameters that act mostly like booleans, but get reset to inactive when they are used in a transition.")]
	public class SetAnimatorTrigger : FsmStateAction
	{
		// Token: 0x06003406 RID: 13318 RVA: 0x000E3AF8 File Offset: 0x000E1CF8
		public override void Reset()
		{
			this.gameObject = null;
			this.trigger = null;
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x000E3B08 File Offset: 0x000E1D08
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator == null)
			{
				base.Finish();
				return;
			}
			this.SetTrigger();
			base.Finish();
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x000E3B6C File Offset: 0x000E1D6C
		private void SetTrigger()
		{
			if (this._animator != null)
			{
				this._animator.SetTrigger(this.trigger.Value);
			}
		}

		// Token: 0x04002503 RID: 9475
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002504 RID: 9476
		[Tooltip("The trigger name")]
		[RequiredField]
		[UIHint(UIHint.AnimatorTrigger)]
		public FsmString trigger;

		// Token: 0x04002505 RID: 9477
		private Animator _animator;
	}
}
