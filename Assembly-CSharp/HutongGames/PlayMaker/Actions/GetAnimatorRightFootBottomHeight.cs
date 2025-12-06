using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FB RID: 1531
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Get the right foot bottom height.")]
	public class GetAnimatorRightFootBottomHeight : FsmStateAction
	{
		// Token: 0x060033A1 RID: 13217 RVA: 0x000E231C File Offset: 0x000E051C
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.rightFootHeight = null;
			this.everyFrame = false;
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x000E233C File Offset: 0x000E053C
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
			this._getRightFootBottonHeight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x000E23AC File Offset: 0x000E05AC
		public override void OnLateUpdate()
		{
			this._getRightFootBottonHeight();
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x000E23B4 File Offset: 0x000E05B4
		private void _getRightFootBottonHeight()
		{
			if (this._animator != null)
			{
				this.rightFootHeight.Value = this._animator.rightFeetBottomHeight;
			}
		}

		// Token: 0x0400249B RID: 9371
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400249C RID: 9372
		[ActionSection("Result")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The right foot bottom height.")]
		public FsmFloat rightFootHeight;

		// Token: 0x0400249D RID: 9373
		[Tooltip("Repeat every frame during LateUpdate. Useful when value is subject to change over time.")]
		public bool everyFrame;

		// Token: 0x0400249E RID: 9374
		private Animator _animator;
	}
}
