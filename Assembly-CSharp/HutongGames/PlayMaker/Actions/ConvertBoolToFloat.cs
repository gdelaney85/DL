using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000651 RID: 1617
	[Tooltip("Converts a Bool value to a Float value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertBoolToFloat : FsmStateAction
	{
		// Token: 0x0600351B RID: 13595 RVA: 0x000E801C File Offset: 0x000E621C
		public override void Reset()
		{
			this.boolVariable = null;
			this.floatVariable = null;
			this.falseValue = 0f;
			this.trueValue = 1f;
			this.everyFrame = false;
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x000E8054 File Offset: 0x000E6254
		public override void OnEnter()
		{
			this.DoConvertBoolToFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x000E8070 File Offset: 0x000E6270
		public override void OnUpdate()
		{
			this.DoConvertBoolToFloat();
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x000E8078 File Offset: 0x000E6278
		private void DoConvertBoolToFloat()
		{
			this.floatVariable.Value = ((!this.boolVariable.Value) ? this.falseValue.Value : this.trueValue.Value);
		}

		// Token: 0x04002625 RID: 9765
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Bool variable to test.")]
		public FsmBool boolVariable;

		// Token: 0x04002626 RID: 9766
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable to set based on the Bool variable value.")]
		public FsmFloat floatVariable;

		// Token: 0x04002627 RID: 9767
		[Tooltip("Float value if Bool variable is false.")]
		public FsmFloat falseValue;

		// Token: 0x04002628 RID: 9768
		[Tooltip("Float value if Bool variable is true.")]
		public FsmFloat trueValue;

		// Token: 0x04002629 RID: 9769
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
