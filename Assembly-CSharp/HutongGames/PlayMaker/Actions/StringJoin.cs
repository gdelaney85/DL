using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083E RID: 2110
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Join an array of strings into a single string.")]
	public class StringJoin : FsmStateAction
	{
		// Token: 0x06003D4D RID: 15693 RVA: 0x001045FC File Offset: 0x001027FC
		public override void OnEnter()
		{
			if (!this.stringArray.IsNone && !this.storeResult.IsNone)
			{
				this.storeResult.Value = string.Join(this.separator.Value, this.stringArray.stringValues);
			}
			base.Finish();
		}

		// Token: 0x04002EEA RID: 12010
		[ArrayEditor(VariableType.String, "", 0, 0, 65536)]
		[Tooltip("Array of string to join into a single string.")]
		[UIHint(UIHint.Variable)]
		public FsmArray stringArray;

		// Token: 0x04002EEB RID: 12011
		[Tooltip("Seperator to add between each string.")]
		public FsmString separator;

		// Token: 0x04002EEC RID: 12012
		[Tooltip("Store the joined string in string variable.")]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;
	}
}
