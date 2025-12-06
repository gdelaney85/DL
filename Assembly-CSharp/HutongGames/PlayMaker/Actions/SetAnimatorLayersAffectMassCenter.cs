using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000609 RID: 1545
	[Tooltip("If true, additionnal layers affects the mass center")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorLayersAffectMassCenter : FsmStateAction
	{
		// Token: 0x060033E5 RID: 13285 RVA: 0x000E3338 File Offset: 0x000E1538
		public override void Reset()
		{
			this.gameObject = null;
			this.affectMassCenter = null;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000E3348 File Offset: 0x000E1548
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
			this.SetAffectMassCenter();
			base.Finish();
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000E33AC File Offset: 0x000E15AC
		private void SetAffectMassCenter()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.layersAffectMassCenter = this.affectMassCenter.Value;
		}

		// Token: 0x040024E1 RID: 9441
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024E2 RID: 9442
		[Tooltip("If true, additionnal layers affects the mass center")]
		public FsmBool affectMassCenter;

		// Token: 0x040024E3 RID: 9443
		private Animator _animator;
	}
}
