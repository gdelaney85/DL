using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000607 RID: 1543
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Sets the value of a int parameter")]
	public class SetAnimatorInt : FsmStateActionAnimatorBase
	{
		// Token: 0x060033DB RID: 13275 RVA: 0x000E3174 File Offset: 0x000E1374
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.Value = null;
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000E3194 File Offset: 0x000E1394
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

		// Token: 0x060033DD RID: 13277 RVA: 0x000E3218 File Offset: 0x000E1418
		public override void OnActionUpdate()
		{
			this.SetParameter();
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x000E3220 File Offset: 0x000E1420
		private void SetParameter()
		{
			if (this._animator != null)
			{
				this._animator.SetInteger(this._paramID, this.Value.Value);
			}
		}

		// Token: 0x040024D7 RID: 9431
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024D8 RID: 9432
		[Tooltip("The animator parameter")]
		[UIHint(UIHint.AnimatorInt)]
		[RequiredField]
		public FsmString parameter;

		// Token: 0x040024D9 RID: 9433
		[Tooltip("The Int value to assign to the animator parameter")]
		public FsmInt Value;

		// Token: 0x040024DA RID: 9434
		private Animator _animator;

		// Token: 0x040024DB RID: 9435
		private int _paramID;
	}
}
