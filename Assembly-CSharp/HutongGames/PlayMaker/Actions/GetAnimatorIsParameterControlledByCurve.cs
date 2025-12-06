using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005F1 RID: 1521
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Returns true if a parameter is controlled by an additional curve on an animation")]
	public class GetAnimatorIsParameterControlledByCurve : FsmStateAction
	{
		// Token: 0x06003373 RID: 13171 RVA: 0x000E18EC File Offset: 0x000DFAEC
		public override void Reset()
		{
			this.gameObject = null;
			this.parameterName = null;
			this.isControlledByCurve = null;
			this.isControlledByCurveEvent = null;
			this.isNotControlledByCurveEvent = null;
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x000E1914 File Offset: 0x000DFB14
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
			this.DoCheckIsParameterControlledByCurve();
			base.Finish();
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000E1978 File Offset: 0x000DFB78
		private void DoCheckIsParameterControlledByCurve()
		{
			if (this._animator == null)
			{
				return;
			}
			bool flag = this._animator.IsParameterControlledByCurve(this.parameterName.Value);
			this.isControlledByCurve.Value = flag;
			if (flag)
			{
				base.Fsm.Event(this.isControlledByCurveEvent);
			}
			else
			{
				base.Fsm.Event(this.isNotControlledByCurveEvent);
			}
		}

		// Token: 0x04002468 RID: 9320
		[Tooltip("The target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002469 RID: 9321
		[Tooltip("The parameter's name")]
		public FsmString parameterName;

		// Token: 0x0400246A RID: 9322
		[ActionSection("Results")]
		[Tooltip("True if controlled by curve")]
		[UIHint(UIHint.Variable)]
		public FsmBool isControlledByCurve;

		// Token: 0x0400246B RID: 9323
		[Tooltip("Event send if controlled by curve")]
		public FsmEvent isControlledByCurveEvent;

		// Token: 0x0400246C RID: 9324
		[Tooltip("Event send if not controlled by curve")]
		public FsmEvent isNotControlledByCurveEvent;

		// Token: 0x0400246D RID: 9325
		private Animator _animator;
	}
}
