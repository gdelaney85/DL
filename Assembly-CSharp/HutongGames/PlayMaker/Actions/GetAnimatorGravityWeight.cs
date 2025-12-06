using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005EA RID: 1514
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns The current gravity weight based on current animations that are played")]
	public class GetAnimatorGravityWeight : FsmStateActionAnimatorBase
	{
		// Token: 0x06003352 RID: 13138 RVA: 0x000E1128 File Offset: 0x000DF328
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.gravityWeight = null;
			this.everyFrame = false;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x000E1148 File Offset: 0x000DF348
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
			this.DoGetGravityWeight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x000E11B8 File Offset: 0x000DF3B8
		public override void OnActionUpdate()
		{
			this.DoGetGravityWeight();
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x000E11C0 File Offset: 0x000DF3C0
		private void DoGetGravityWeight()
		{
			if (this._animator == null)
			{
				return;
			}
			this.gravityWeight.Value = this._animator.gravityWeight;
		}

		// Token: 0x04002443 RID: 9283
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002444 RID: 9284
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		[Tooltip("The current gravity weight based on current animations that are played")]
		public FsmFloat gravityWeight;

		// Token: 0x04002445 RID: 9285
		private Animator _animator;
	}
}
