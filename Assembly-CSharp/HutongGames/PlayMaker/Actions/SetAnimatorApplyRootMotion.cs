using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000600 RID: 1536
	[Tooltip("Set Apply Root Motion: If true, Root is controlled by animations")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorApplyRootMotion : FsmStateAction
	{
		// Token: 0x060033BA RID: 13242 RVA: 0x000E2840 File Offset: 0x000E0A40
		public override void Reset()
		{
			this.gameObject = null;
			this.applyRootMotion = null;
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x000E2850 File Offset: 0x000E0A50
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
			this.DoApplyRootMotion();
			base.Finish();
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x000E28B4 File Offset: 0x000E0AB4
		private void DoApplyRootMotion()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.applyRootMotion = this.applyRootMotion.Value;
		}

		// Token: 0x040024B2 RID: 9394
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024B3 RID: 9395
		[Tooltip("If true, Root is controlled by animations")]
		public FsmBool applyRootMotion;

		// Token: 0x040024B4 RID: 9396
		private Animator _animator;
	}
}
