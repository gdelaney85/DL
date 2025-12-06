using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000652 RID: 1618
	[Tooltip("Converts a Bool value to an Integer value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertBoolToInt : FsmStateAction
	{
		// Token: 0x06003520 RID: 13600 RVA: 0x000E80C4 File Offset: 0x000E62C4
		public override void Reset()
		{
			this.boolVariable = null;
			this.intVariable = null;
			this.falseValue = 0;
			this.trueValue = 1;
			this.everyFrame = false;
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x000E80F4 File Offset: 0x000E62F4
		public override void OnEnter()
		{
			this.DoConvertBoolToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x000E8110 File Offset: 0x000E6310
		public override void OnUpdate()
		{
			this.DoConvertBoolToInt();
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x000E8118 File Offset: 0x000E6318
		private void DoConvertBoolToInt()
		{
			this.intVariable.Value = ((!this.boolVariable.Value) ? this.falseValue.Value : this.trueValue.Value);
		}

		// Token: 0x0400262A RID: 9770
		[Tooltip("The Bool variable to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x0400262B RID: 9771
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Integer variable to set based on the Bool variable value.")]
		public FsmInt intVariable;

		// Token: 0x0400262C RID: 9772
		[Tooltip("Integer value if Bool variable is false.")]
		public FsmInt falseValue;

		// Token: 0x0400262D RID: 9773
		[Tooltip("Integer value if Bool variable is false.")]
		public FsmInt trueValue;

		// Token: 0x0400262E RID: 9774
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
