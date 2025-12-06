using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000654 RID: 1620
	[ActionCategory(ActionCategory.Convert)]
	[Tooltip("Converts an Enum value to a String value.")]
	public class ConvertEnumToString : FsmStateAction
	{
		// Token: 0x0600352A RID: 13610 RVA: 0x000E820C File Offset: 0x000E640C
		public override void Reset()
		{
			this.enumVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x000E8224 File Offset: 0x000E6424
		public override void OnEnter()
		{
			this.DoConvertEnumToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x000E8240 File Offset: 0x000E6440
		public override void OnUpdate()
		{
			this.DoConvertEnumToString();
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x000E8248 File Offset: 0x000E6448
		private void DoConvertEnumToString()
		{
			this.stringVariable.Value = ((this.enumVariable.Value == null) ? string.Empty : this.enumVariable.Value.ToString());
		}

		// Token: 0x04002634 RID: 9780
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Enum variable to convert.")]
		public FsmEnum enumVariable;

		// Token: 0x04002635 RID: 9781
		[Tooltip("The String variable to store the converted value.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002636 RID: 9782
		[Tooltip("Repeat every frame. Useful if the Enum variable is changing.")]
		public bool everyFrame;
	}
}
