using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005C5 RID: 1477
	[ActionCategory(ActionCategory.AnimateVariables)]
	[Tooltip("Animates the value of a Color Variable FROM-TO with assistance of Deformation Curves.")]
	public class CurveColor : CurveFsmAction
	{
		// Token: 0x06003297 RID: 12951 RVA: 0x000DC080 File Offset: 0x000DA280
		public override void Reset()
		{
			base.Reset();
			this.colorVariable = new FsmColor
			{
				UseVariable = true
			};
			this.toValue = new FsmColor
			{
				UseVariable = true
			};
			this.fromValue = new FsmColor
			{
				UseVariable = true
			};
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x000DC0D0 File Offset: 0x000DA2D0
		public override void OnEnter()
		{
			base.OnEnter();
			this.finishInNextStep = false;
			this.resultFloats = new float[4];
			this.fromFloats = new float[4];
			this.fromFloats[0] = ((!this.fromValue.IsNone) ? this.fromValue.Value.r : 0f);
			this.fromFloats[1] = ((!this.fromValue.IsNone) ? this.fromValue.Value.g : 0f);
			this.fromFloats[2] = ((!this.fromValue.IsNone) ? this.fromValue.Value.b : 0f);
			this.fromFloats[3] = ((!this.fromValue.IsNone) ? this.fromValue.Value.a : 0f);
			this.toFloats = new float[4];
			this.toFloats[0] = ((!this.toValue.IsNone) ? this.toValue.Value.r : 0f);
			this.toFloats[1] = ((!this.toValue.IsNone) ? this.toValue.Value.g : 0f);
			this.toFloats[2] = ((!this.toValue.IsNone) ? this.toValue.Value.b : 0f);
			this.toFloats[3] = ((!this.toValue.IsNone) ? this.toValue.Value.a : 0f);
			this.curves = new AnimationCurve[4];
			this.curves[0] = this.curveR.curve;
			this.curves[1] = this.curveG.curve;
			this.curves[2] = this.curveB.curve;
			this.curves[3] = this.curveA.curve;
			this.calculations = new CurveFsmAction.Calculation[4];
			this.calculations[0] = this.calculationR;
			this.calculations[1] = this.calculationG;
			this.calculations[2] = this.calculationB;
			this.calculations[3] = this.calculationA;
			base.Init();
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x000DC35C File Offset: 0x000DA55C
		public override void OnExit()
		{
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x000DC360 File Offset: 0x000DA560
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.colorVariable.IsNone && this.isRunning)
			{
				this.clr = new Color(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
				this.colorVariable.Value = this.clr;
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
				if (!this.colorVariable.IsNone)
				{
					this.clr = new Color(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
					this.colorVariable.Value = this.clr;
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x0400232F RID: 9007
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor colorVariable;

		// Token: 0x04002330 RID: 9008
		[RequiredField]
		public FsmColor fromValue;

		// Token: 0x04002331 RID: 9009
		[RequiredField]
		public FsmColor toValue;

		// Token: 0x04002332 RID: 9010
		[RequiredField]
		public FsmAnimationCurve curveR;

		// Token: 0x04002333 RID: 9011
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Red and toValue.Rec.")]
		public CurveFsmAction.Calculation calculationR;

		// Token: 0x04002334 RID: 9012
		[RequiredField]
		public FsmAnimationCurve curveG;

		// Token: 0x04002335 RID: 9013
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Green and toValue.Green.")]
		public CurveFsmAction.Calculation calculationG;

		// Token: 0x04002336 RID: 9014
		[RequiredField]
		public FsmAnimationCurve curveB;

		// Token: 0x04002337 RID: 9015
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Blue and toValue.Blue.")]
		public CurveFsmAction.Calculation calculationB;

		// Token: 0x04002338 RID: 9016
		[RequiredField]
		public FsmAnimationCurve curveA;

		// Token: 0x04002339 RID: 9017
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Alpha and toValue.Alpha.")]
		public CurveFsmAction.Calculation calculationA;

		// Token: 0x0400233A RID: 9018
		private Color clr;

		// Token: 0x0400233B RID: 9019
		private bool finishInNextStep;
	}
}
