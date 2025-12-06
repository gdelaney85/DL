using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005EF RID: 1519
	[Tooltip("Returns true if the specified layer is in a transition. Can also send events")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorIsLayerInTransition : FsmStateActionAnimatorBase
	{
		// Token: 0x06003369 RID: 13161 RVA: 0x000E16A8 File Offset: 0x000DF8A8
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.isInTransition = null;
			this.isInTransitionEvent = null;
			this.isNotInTransitionEvent = null;
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x000E16D8 File Offset: 0x000DF8D8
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
			this.DoCheckIsInTransition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x000E1748 File Offset: 0x000DF948
		public override void OnActionUpdate()
		{
			this.DoCheckIsInTransition();
		}

		// Token: 0x0600336C RID: 13164 RVA: 0x000E1750 File Offset: 0x000DF950
		private void DoCheckIsInTransition()
		{
			if (this._animator == null)
			{
				return;
			}
			bool flag = this._animator.IsInTransition(this.layerIndex.Value);
			if (!this.isInTransition.IsNone)
			{
				this.isInTransition.Value = flag;
			}
			if (flag)
			{
				base.Fsm.Event(this.isInTransitionEvent);
			}
			else
			{
				base.Fsm.Event(this.isNotInTransitionEvent);
			}
		}

		// Token: 0x0400245D RID: 9309
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400245E RID: 9310
		[Tooltip("The layer's index")]
		[RequiredField]
		public FsmInt layerIndex;

		// Token: 0x0400245F RID: 9311
		[Tooltip("True if automatic matching is active")]
		[ActionSection("Results")]
		[UIHint(UIHint.Variable)]
		public FsmBool isInTransition;

		// Token: 0x04002460 RID: 9312
		[Tooltip("Event send if automatic matching is active")]
		public FsmEvent isInTransitionEvent;

		// Token: 0x04002461 RID: 9313
		[Tooltip("Event send if automatic matching is not active")]
		public FsmEvent isNotInTransitionEvent;

		// Token: 0x04002462 RID: 9314
		private Animator _animator;
	}
}
