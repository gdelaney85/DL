using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F0 RID: 1520
	[Tooltip("Returns true if automatic matching is active. Can also send events")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorIsMatchingTarget : FsmStateActionAnimatorBase
	{
		// Token: 0x0600336E RID: 13166 RVA: 0x000E17D8 File Offset: 0x000DF9D8
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.isMatchingActive = null;
			this.matchingActivatedEvent = null;
			this.matchingDeactivedEvent = null;
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x000E1808 File Offset: 0x000DFA08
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
			this.DoCheckIsMatchingActive();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x000E1878 File Offset: 0x000DFA78
		public override void OnActionUpdate()
		{
			this.DoCheckIsMatchingActive();
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x000E1880 File Offset: 0x000DFA80
		private void DoCheckIsMatchingActive()
		{
			if (this._animator == null)
			{
				return;
			}
			bool isMatchingTarget = this._animator.isMatchingTarget;
			this.isMatchingActive.Value = isMatchingTarget;
			if (isMatchingTarget)
			{
				base.Fsm.Event(this.matchingActivatedEvent);
			}
			else
			{
				base.Fsm.Event(this.matchingDeactivedEvent);
			}
		}

		// Token: 0x04002463 RID: 9315
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002464 RID: 9316
		[Tooltip("True if automatic matching is active")]
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		public FsmBool isMatchingActive;

		// Token: 0x04002465 RID: 9317
		[Tooltip("Event send if automatic matching is active")]
		public FsmEvent matchingActivatedEvent;

		// Token: 0x04002466 RID: 9318
		[Tooltip("Event send if automatic matching is not active")]
		public FsmEvent matchingDeactivedEvent;

		// Token: 0x04002467 RID: 9319
		private Animator _animator;
	}
}
