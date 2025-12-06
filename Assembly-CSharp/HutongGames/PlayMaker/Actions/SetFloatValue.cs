using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007ED RID: 2029
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets the value of a Float Variable.")]
	public class SetFloatValue : FsmStateAction
	{
		// Token: 0x06003BE5 RID: 15333 RVA: 0x000FF8FC File Offset: 0x000FDAFC
		public override void Reset()
		{
			this.floatVariable = null;
			this.floatValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x000FF914 File Offset: 0x000FDB14
		public override void OnEnter()
		{
			this.floatVariable.Value = this.floatValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x000FF940 File Offset: 0x000FDB40
		public override void OnUpdate()
		{
			this.floatVariable.Value = this.floatValue.Value;
		}

		// Token: 0x04002D7C RID: 11644
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x04002D7D RID: 11645
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002D7E RID: 11646
		public bool everyFrame;
	}
}
