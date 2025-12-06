using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005EB RID: 1515
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns the scale of the current Avatar for a humanoid rig, (1 by default if the rig is generic).\n The scale is relative to Unity's Default Avatar")]
	public class GetAnimatorHumanScale : FsmStateAction
	{
		// Token: 0x06003357 RID: 13143 RVA: 0x000E1200 File Offset: 0x000DF400
		public override void Reset()
		{
			this.gameObject = null;
			this.humanScale = null;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x000E1210 File Offset: 0x000DF410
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
			this.DoGetHumanScale();
			base.Finish();
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x000E1274 File Offset: 0x000DF474
		private void DoGetHumanScale()
		{
			if (this._animator == null)
			{
				return;
			}
			this.humanScale.Value = this._animator.humanScale;
		}

		// Token: 0x04002446 RID: 9286
		[Tooltip("The Target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002447 RID: 9287
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		[Tooltip("the scale of the current Avatar")]
		public FsmFloat humanScale;

		// Token: 0x04002448 RID: 9288
		private Animator _animator;
	}
}
