using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E9 RID: 1513
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the value of a float parameter")]
	public class GetAnimatorFloat : FsmStateActionAnimatorBase
	{
		// Token: 0x0600334D RID: 13133 RVA: 0x000E1044 File Offset: 0x000DF244
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.result = null;
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000E1064 File Offset: 0x000DF264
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

		// Token: 0x0600334F RID: 13135 RVA: 0x000E10E8 File Offset: 0x000DF2E8
		public override void OnActionUpdate()
		{
			this.GetParameter();
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x000E10F0 File Offset: 0x000DF2F0
		private void GetParameter()
		{
			if (this._animator != null)
			{
				this.result.Value = this._animator.GetFloat(this._paramID);
			}
		}

		// Token: 0x0400243E RID: 9278
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400243F RID: 9279
		[UIHint(UIHint.AnimatorFloat)]
		[Tooltip("The animator parameter")]
		[RequiredField]
		public FsmString parameter;

		// Token: 0x04002440 RID: 9280
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		[RequiredField]
		[Tooltip("The float value of the animator parameter")]
		public FsmFloat result;

		// Token: 0x04002441 RID: 9281
		private Animator _animator;

		// Token: 0x04002442 RID: 9282
		private int _paramID;
	}
}
