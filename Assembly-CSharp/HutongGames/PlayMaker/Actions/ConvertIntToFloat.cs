using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000658 RID: 1624
	[Tooltip("Converts an Integer value to a Float value.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertIntToFloat : FsmStateAction
	{
		// Token: 0x06003539 RID: 13625 RVA: 0x000E8438 File Offset: 0x000E6638
		public override void Reset()
		{
			this.intVariable = null;
			this.floatVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000E8450 File Offset: 0x000E6650
		public override void OnEnter()
		{
			this.DoConvertIntToFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x000E846C File Offset: 0x000E666C
		public override void OnUpdate()
		{
			this.DoConvertIntToFloat();
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x000E8474 File Offset: 0x000E6674
		private void DoConvertIntToFloat()
		{
			this.floatVariable.Value = (float)this.intVariable.Value;
		}

		// Token: 0x04002643 RID: 9795
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Integer variable to convert to a float.")]
		public FsmInt intVariable;

		// Token: 0x04002644 RID: 9796
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Float variable.")]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x04002645 RID: 9797
		[Tooltip("Repeat every frame. Useful if the Integer variable is changing.")]
		public bool everyFrame;
	}
}
