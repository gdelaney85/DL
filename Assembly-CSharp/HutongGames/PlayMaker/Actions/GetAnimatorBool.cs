using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005DF RID: 1503
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the value of a bool parameter")]
	public class GetAnimatorBool : FsmStateActionAnimatorBase
	{
		// Token: 0x0600331D RID: 13085 RVA: 0x000E0364 File Offset: 0x000DE564
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.result = null;
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x000E0384 File Offset: 0x000DE584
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

		// Token: 0x0600331F RID: 13087 RVA: 0x000E0408 File Offset: 0x000DE608
		public override void OnActionUpdate()
		{
			this.GetParameter();
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000E0410 File Offset: 0x000DE610
		private void GetParameter()
		{
			if (this._animator != null)
			{
				this.result.Value = this._animator.GetBool(this._paramID);
			}
		}

		// Token: 0x040023FC RID: 9212
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023FD RID: 9213
		[UIHint(UIHint.AnimatorBool)]
		[RequiredField]
		[Tooltip("The animator parameter")]
		public FsmString parameter;

		// Token: 0x040023FE RID: 9214
		[Tooltip("The bool value of the animator parameter")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[ActionSection("Results")]
		public FsmBool result;

		// Token: 0x040023FF RID: 9215
		private Animator _animator;

		// Token: 0x04002400 RID: 9216
		private int _paramID;
	}
}
