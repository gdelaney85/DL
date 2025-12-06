using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060E RID: 1550
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("If true, automaticaly stabilize feet during transition and blending")]
	public class SetAnimatorStabilizeFeet : FsmStateAction
	{
		// Token: 0x060033FD RID: 13309 RVA: 0x000E3974 File Offset: 0x000E1B74
		public override void Reset()
		{
			this.gameObject = null;
			this.stabilizeFeet = null;
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000E3984 File Offset: 0x000E1B84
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
			this.DoStabilizeFeet();
			base.Finish();
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000E39E8 File Offset: 0x000E1BE8
		private void DoStabilizeFeet()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.stabilizeFeet = this.stabilizeFeet.Value;
		}

		// Token: 0x040024FB RID: 9467
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024FC RID: 9468
		[Tooltip("If true, automaticaly stabilize feet during transition and blending")]
		public FsmBool stabilizeFeet;

		// Token: 0x040024FD RID: 9469
		private Animator _animator;
	}
}
