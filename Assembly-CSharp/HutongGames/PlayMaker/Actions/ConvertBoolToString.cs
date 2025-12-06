using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000653 RID: 1619
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts a Bool value to a String value.")]
	public class ConvertBoolToString : FsmStateAction
	{
		// Token: 0x06003525 RID: 13605 RVA: 0x000E8164 File Offset: 0x000E6364
		public override void Reset()
		{
			this.boolVariable = null;
			this.stringVariable = null;
			this.falseString = "False";
			this.trueString = "True";
			this.everyFrame = false;
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x000E819C File Offset: 0x000E639C
		public override void OnEnter()
		{
			this.DoConvertBoolToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000E81B8 File Offset: 0x000E63B8
		public override void OnUpdate()
		{
			this.DoConvertBoolToString();
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x000E81C0 File Offset: 0x000E63C0
		private void DoConvertBoolToString()
		{
			this.stringVariable.Value = ((!this.boolVariable.Value) ? this.falseString.Value : this.trueString.Value);
		}

		// Token: 0x0400262F RID: 9775
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to test.")]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x04002630 RID: 9776
		[Tooltip("The String variable to set based on the Bool variable value.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002631 RID: 9777
		[Tooltip("String value if Bool variable is false.")]
		public FsmString falseString;

		// Token: 0x04002632 RID: 9778
		[Tooltip("String value if Bool variable is true.")]
		public FsmString trueString;

		// Token: 0x04002633 RID: 9779
		[Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
		public bool everyFrame;
	}
}
