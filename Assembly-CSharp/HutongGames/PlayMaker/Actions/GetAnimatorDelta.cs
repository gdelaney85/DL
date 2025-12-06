using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005E7 RID: 1511
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the avatar delta position and rotation for the last evaluated frame.")]
	public class GetAnimatorDelta : FsmStateActionAnimatorBase
	{
		// Token: 0x06003344 RID: 13124 RVA: 0x000E0EB0 File Offset: 0x000DF0B0
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.deltaPosition = null;
			this.deltaRotation = null;
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x000E0ED0 File Offset: 0x000DF0D0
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
			this.DoGetDeltaPosition();
			base.Finish();
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x000E0F34 File Offset: 0x000DF134
		public override void OnActionUpdate()
		{
			this.DoGetDeltaPosition();
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000E0F3C File Offset: 0x000DF13C
		private void DoGetDeltaPosition()
		{
			if (this._animator == null)
			{
				return;
			}
			this.deltaPosition.Value = this._animator.deltaPosition;
			this.deltaRotation.Value = this._animator.deltaRotation;
		}

		// Token: 0x04002436 RID: 9270
		[RequiredField]
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002437 RID: 9271
		[Tooltip("The avatar delta position for the last evaluated frame")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 deltaPosition;

		// Token: 0x04002438 RID: 9272
		[UIHint(UIHint.Variable)]
		[Tooltip("The avatar delta position for the last evaluated frame")]
		public FsmQuaternion deltaRotation;

		// Token: 0x04002439 RID: 9273
		private Transform _transform;

		// Token: 0x0400243A RID: 9274
		private Animator _animator;
	}
}
