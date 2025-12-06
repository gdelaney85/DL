using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000602 RID: 1538
	[Tooltip("Sets the value of a bool parameter")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorBool : FsmStateActionAnimatorBase
	{
		// Token: 0x060033C4 RID: 13252 RVA: 0x000E2B18 File Offset: 0x000E0D18
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.Value = null;
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x000E2B38 File Offset: 0x000E0D38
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
			this.SetParameter();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000E2BBC File Offset: 0x000E0DBC
		public override void OnActionUpdate()
		{
			this.SetParameter();
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000E2BC4 File Offset: 0x000E0DC4
		private void SetParameter()
		{
			if (this._animator != null)
			{
				this._animator.SetBool(this._paramID, this.Value.Value);
			}
		}

		// Token: 0x040024BC RID: 9404
		[RequiredField]
		[Tooltip("The target")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024BD RID: 9405
		[RequiredField]
		[Tooltip("The animator parameter")]
		[UIHint(UIHint.AnimatorBool)]
		public FsmString parameter;

		// Token: 0x040024BE RID: 9406
		[Tooltip("The Bool value to assign to the animator parameter")]
		public FsmBool Value;

		// Token: 0x040024BF RID: 9407
		private Animator _animator;

		// Token: 0x040024C0 RID: 9408
		private int _paramID;
	}
}
