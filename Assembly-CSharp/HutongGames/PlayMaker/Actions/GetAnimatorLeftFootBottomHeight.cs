using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F6 RID: 1526
	[Tooltip("Get the left foot bottom height.")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorLeftFootBottomHeight : FsmStateAction
	{
		// Token: 0x06003388 RID: 13192 RVA: 0x000E1D30 File Offset: 0x000DFF30
		public override void Reset()
		{
			this.gameObject = null;
			this.leftFootHeight = null;
			this.everyFrame = false;
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000E1D48 File Offset: 0x000DFF48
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
			this._getLeftFootBottonHeight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000E1DB8 File Offset: 0x000DFFB8
		public override void OnLateUpdate()
		{
			this._getLeftFootBottonHeight();
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x000E1DC0 File Offset: 0x000DFFC0
		private void _getLeftFootBottonHeight()
		{
			if (this._animator != null)
			{
				this.leftFootHeight.Value = this._animator.leftFeetBottomHeight;
			}
		}

		// Token: 0x0400247E RID: 9342
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400247F RID: 9343
		[RequiredField]
		[Tooltip("the left foot bottom height.")]
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		public FsmFloat leftFootHeight;

		// Token: 0x04002480 RID: 9344
		[Tooltip("Repeat every frame. Useful when value is subject to change over time.")]
		public bool everyFrame;

		// Token: 0x04002481 RID: 9345
		private Animator _animator;
	}
}
