using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060F RID: 1551
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Sets an AvatarTarget and a targetNormalizedTime for the current state")]
	public class SetAnimatorTarget : FsmStateAction
	{
		// Token: 0x06003401 RID: 13313 RVA: 0x000E3A28 File Offset: 0x000E1C28
		public override void Reset()
		{
			this.gameObject = null;
			this.avatarTarget = AvatarTarget.Body;
			this.targetNormalizedTime = null;
			this.everyFrame = false;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x000E3A48 File Offset: 0x000E1C48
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
			this.SetTarget();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x000E3AB8 File Offset: 0x000E1CB8
		public override void DoAnimatorMove()
		{
			this.SetTarget();
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x000E3AC0 File Offset: 0x000E1CC0
		private void SetTarget()
		{
			if (this._animator != null)
			{
				this._animator.SetTarget(this.avatarTarget, this.targetNormalizedTime.Value);
			}
		}

		// Token: 0x040024FE RID: 9470
		[Tooltip("The target.")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024FF RID: 9471
		[Tooltip("The avatar target")]
		public AvatarTarget avatarTarget;

		// Token: 0x04002500 RID: 9472
		[Tooltip("The current state Time that is queried")]
		public FsmFloat targetNormalizedTime;

		// Token: 0x04002501 RID: 9473
		[Tooltip("Repeat every frame during OnAnimatorMove. Useful when changing over time.")]
		public bool everyFrame;

		// Token: 0x04002502 RID: 9474
		private Animator _animator;
	}
}
