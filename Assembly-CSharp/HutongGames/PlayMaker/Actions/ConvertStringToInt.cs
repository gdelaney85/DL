using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200065C RID: 1628
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts an String value to an Int value.")]
	public class ConvertStringToInt : FsmStateAction
	{
		// Token: 0x0600354D RID: 13645 RVA: 0x000E8718 File Offset: 0x000E6918
		public override void Reset()
		{
			this.intVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000E8730 File Offset: 0x000E6930
		public override void OnEnter()
		{
			this.DoConvertStringToInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x000E874C File Offset: 0x000E694C
		public override void OnUpdate()
		{
			this.DoConvertStringToInt();
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x000E8754 File Offset: 0x000E6954
		private void DoConvertStringToInt()
		{
			this.intVariable.Value = int.Parse(this.stringVariable.Value);
		}

		// Token: 0x04002651 RID: 9809
		[RequiredField]
		[Tooltip("The String variable to convert to an integer.")]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002652 RID: 9810
		[RequiredField]
		[Tooltip("Store the result in an Int variable.")]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x04002653 RID: 9811
		[Tooltip("Repeat every frame. Useful if the String variable is changing.")]
		public bool everyFrame;
	}
}
