using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005C6 RID: 1478
	[ActionCategory(ActionCategory.AnimateVariables)]
	[Tooltip("Animates the value of a Float Variable FROM-TO with assistance of Deformation Curve.")]
	public class CurveFloat : CurveFsmAction
	{
		// Token: 0x0600329C RID: 12956 RVA: 0x000DC474 File Offset: 0x000DA674
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = new FsmFloat
			{
				UseVariable = true
			};
			this.toValue = new FsmFloat
			{
				UseVariable = true
			};
			this.fromValue = new FsmFloat
			{
				UseVariable = true
			};
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x000DC4C4 File Offset: 0x000DA6C4
		public override void OnEnter()
		{
			base.OnEnter();
			this.finishInNextStep = false;
			this.resultFloats = new float[1];
			this.fromFloats = new float[1];
			this.fromFloats[0] = ((!this.fromValue.IsNone) ? this.fromValue.Value : 0f);
			this.toFloats = new float[1];
			this.toFloats[0] = ((!this.toValue.IsNone) ? this.toValue.Value : 0f);
			this.calculations = new CurveFsmAction.Calculation[1];
			this.calculations[0] = this.calculation;
			this.curves = new AnimationCurve[1];
			this.curves[0] = this.animCurve.curve;
			base.Init();
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x000DC59C File Offset: 0x000DA79C
		public override void OnExit()
		{
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000DC5A0 File Offset: 0x000DA7A0
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.floatVariable.IsNone && this.isRunning)
			{
				this.floatVariable.Value = this.resultFloats[0];
			}
			if (this.finishInNextStep && !this.looping)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
			if (this.finishAction && !this.finishInNextStep)
			{
				if (!this.floatVariable.IsNone)
				{
					this.floatVariable.Value = this.resultFloats[0];
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x0400233C RID: 9020
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x0400233D RID: 9021
		[RequiredField]
		public FsmFloat fromValue;

		// Token: 0x0400233E RID: 9022
		[RequiredField]
		public FsmFloat toValue;

		// Token: 0x0400233F RID: 9023
		[RequiredField]
		public FsmAnimationCurve animCurve;

		// Token: 0x04002340 RID: 9024
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue and toValue.")]
		public CurveFsmAction.Calculation calculation;

		// Token: 0x04002341 RID: 9025
		private bool finishInNextStep;
	}
}
