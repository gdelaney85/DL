using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F5 RID: 1525
	[Tooltip("Returns if additionnal layers affects the mass center")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorLayersAffectMassCenter : FsmStateAction
	{
		// Token: 0x06003384 RID: 13188 RVA: 0x000E1C40 File Offset: 0x000DFE40
		public override void Reset()
		{
			this.gameObject = null;
			this.affectMassCenter = null;
			this.affectMassCenterEvent = null;
			this.doNotAffectMassCenterEvent = null;
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000E1C60 File Offset: 0x000DFE60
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
			this.CheckAffectMassCenter();
			base.Finish();
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000E1CC4 File Offset: 0x000DFEC4
		private void CheckAffectMassCenter()
		{
			if (this._animator == null)
			{
				return;
			}
			bool layersAffectMassCenter = this._animator.layersAffectMassCenter;
			this.affectMassCenter.Value = layersAffectMassCenter;
			if (layersAffectMassCenter)
			{
				base.Fsm.Event(this.affectMassCenterEvent);
			}
			else
			{
				base.Fsm.Event(this.doNotAffectMassCenterEvent);
			}
		}

		// Token: 0x04002479 RID: 9337
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400247A RID: 9338
		[Tooltip("If true, additionnal layers affects the mass center")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		public FsmBool affectMassCenter;

		// Token: 0x0400247B RID: 9339
		[Tooltip("Event send if additionnal layers affects the mass center")]
		public FsmEvent affectMassCenterEvent;

		// Token: 0x0400247C RID: 9340
		[Tooltip("Event send if additionnal layers do no affects the mass center")]
		public FsmEvent doNotAffectMassCenterEvent;

		// Token: 0x0400247D RID: 9341
		private Animator _animator;
	}
}
