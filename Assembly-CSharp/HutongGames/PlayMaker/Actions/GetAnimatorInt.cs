using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005ED RID: 1517
	[Tooltip("Gets the value of an int parameter")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorInt : FsmStateActionAnimatorBase
	{
		// Token: 0x06003360 RID: 13152 RVA: 0x000E14C4 File Offset: 0x000DF6C4
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.result = null;
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x000E14E4 File Offset: 0x000DF6E4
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
			this._paramID = Animator.StringToHash(this.parameter.Value);
			this.GetParameter();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x000E1568 File Offset: 0x000DF768
		public override void OnActionUpdate()
		{
			this.GetParameter();
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x000E1570 File Offset: 0x000DF770
		private void GetParameter()
		{
			if (this._animator != null)
			{
				this.result.Value = this._animator.GetInteger(this._paramID);
			}
		}

		// Token: 0x04002453 RID: 9299
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002454 RID: 9300
		[Tooltip("The animator parameter")]
		[RequiredField]
		[UIHint(UIHint.AnimatorInt)]
		public FsmString parameter;

		// Token: 0x04002455 RID: 9301
		[ActionSection("Results")]
		[Tooltip("The int value of the animator parameter")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt result;

		// Token: 0x04002456 RID: 9302
		private Animator _animator;

		// Token: 0x04002457 RID: 9303
		private int _paramID;
	}
}
