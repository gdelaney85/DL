using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C9 RID: 1993
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Gets the value of a curve at a given time and stores it in a Float Variable. NOTE: This can be used for more than just animation! It's a general way to transform an input number into an output number using a curve (e.g., linear input -> bell curve).")]
	public class SampleCurve : FsmStateAction
	{
		// Token: 0x06003B4B RID: 15179 RVA: 0x000FD7FC File Offset: 0x000FB9FC
		public override void Reset()
		{
			this.curve = null;
			this.sampleAt = null;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003B4C RID: 15180 RVA: 0x000FD81C File Offset: 0x000FBA1C
		public override void OnEnter()
		{
			this.DoSampleCurve();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x000FD838 File Offset: 0x000FBA38
		public override void OnUpdate()
		{
			this.DoSampleCurve();
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x000FD840 File Offset: 0x000FBA40
		private void DoSampleCurve()
		{
			if (this.curve == null || this.curve.curve == null || this.storeValue == null)
			{
				return;
			}
			this.storeValue.Value = this.curve.curve.Evaluate(this.sampleAt.Value);
		}

		// Token: 0x04002CE3 RID: 11491
		[RequiredField]
		public FsmAnimationCurve curve;

		// Token: 0x04002CE4 RID: 11492
		[RequiredField]
		public FsmFloat sampleAt;

		// Token: 0x04002CE5 RID: 11493
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeValue;

		// Token: 0x04002CE6 RID: 11494
		public bool everyFrame;
	}
}
