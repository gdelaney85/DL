using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FE RID: 1534
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the position and rotation of the target specified by SetTarget(AvatarTarget targetIndex, float targetNormalizedTime)).\nThe position and rotation are only valid when a frame has being evaluated after the SetTarget call")]
	public class GetAnimatorTarget : FsmStateActionAnimatorBase
	{
		// Token: 0x060033B0 RID: 13232 RVA: 0x000E2610 File Offset: 0x000E0810
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.targetPosition = null;
			this.targetRotation = null;
			this.targetGameObject = null;
			this.everyFrame = false;
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x000E263C File Offset: 0x000E083C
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
			GameObject value = this.targetGameObject.Value;
			if (value != null)
			{
				this._transform = value.transform;
			}
			this.DoGetTarget();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x000E26D0 File Offset: 0x000E08D0
		public override void OnActionUpdate()
		{
			this.DoGetTarget();
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x000E26D8 File Offset: 0x000E08D8
		private void DoGetTarget()
		{
			if (this._animator == null)
			{
				return;
			}
			this.targetPosition.Value = this._animator.targetPosition;
			this.targetRotation.Value = this._animator.targetRotation;
			if (this._transform != null)
			{
				this._transform.position = this._animator.targetPosition;
				this._transform.rotation = this._animator.targetRotation;
			}
		}

		// Token: 0x040024A8 RID: 9384
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024A9 RID: 9385
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		[Tooltip("The target position")]
		public FsmVector3 targetPosition;

		// Token: 0x040024AA RID: 9386
		[Tooltip("The target rotation")]
		[UIHint(UIHint.Variable)]
		public FsmQuaternion targetRotation;

		// Token: 0x040024AB RID: 9387
		[Tooltip("If set, apply the position and rotation to this gameObject")]
		public FsmGameObject targetGameObject;

		// Token: 0x040024AC RID: 9388
		private Animator _animator;

		// Token: 0x040024AD RID: 9389
		private Transform _transform;
	}
}
