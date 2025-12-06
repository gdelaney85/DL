using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000605 RID: 1541
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Sets the value of a float parameter")]
	public class SetAnimatorFloat : FsmStateActionAnimatorBase
	{
		// Token: 0x060033D1 RID: 13265 RVA: 0x000E2D70 File Offset: 0x000E0F70
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.parameter = null;
			this.dampTime = new FsmFloat
			{
				UseVariable = true
			};
			this.Value = null;
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x000E2DAC File Offset: 0x000E0FAC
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

		// Token: 0x060033D3 RID: 13267 RVA: 0x000E2E30 File Offset: 0x000E1030
		public override void OnActionUpdate()
		{
			this.SetParameter();
		}

		// Token: 0x060033D4 RID: 13268 RVA: 0x000E2E38 File Offset: 0x000E1038
		private void SetParameter()
		{
			if (this._animator == null)
			{
				return;
			}
			if (this.dampTime.Value > 0f)
			{
				this._animator.SetFloat(this._paramID, this.Value.Value, this.dampTime.Value, Time.deltaTime);
			}
			else
			{
				this._animator.SetFloat(this._paramID, this.Value.Value);
			}
		}

		// Token: 0x040024C7 RID: 9415
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024C8 RID: 9416
		[UIHint(UIHint.AnimatorFloat)]
		[Tooltip("The animator parameter")]
		[RequiredField]
		public FsmString parameter;

		// Token: 0x040024C9 RID: 9417
		[Tooltip("The float value to assign to the animator parameter")]
		public FsmFloat Value;

		// Token: 0x040024CA RID: 9418
		[Tooltip("Optional: The time allowed to parameter to reach the value. Requires everyFrame Checked on")]
		public FsmFloat dampTime;

		// Token: 0x040024CB RID: 9419
		private Animator _animator;

		// Token: 0x040024CC RID: 9420
		private int _paramID;
	}
}
