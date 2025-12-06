using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083F RID: 2111
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Splits a string into substrings using separator characters.")]
	public class StringSplit : FsmStateAction
	{
		// Token: 0x06003D4F RID: 15695 RVA: 0x00104660 File Offset: 0x00102860
		public override void Reset()
		{
			this.stringToSplit = null;
			this.separators = null;
			this.trimStrings = false;
			this.trimChars = null;
			this.stringArray = null;
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x00104698 File Offset: 0x00102898
		public override void OnEnter()
		{
			char[] array = this.trimChars.Value.ToCharArray();
			if (!this.stringToSplit.IsNone && !this.stringArray.IsNone)
			{
				this.stringArray.Values = this.stringToSplit.Value.Split(this.separators.Value.ToCharArray());
				if (this.trimStrings.Value)
				{
					for (int i = 0; i < this.stringArray.Values.Length; i++)
					{
						string text = this.stringArray.Values[i] as string;
						if (text != null)
						{
							if (!this.trimChars.IsNone && array.Length > 0)
							{
								this.stringArray.Set(i, text.Trim(array));
							}
							else
							{
								this.stringArray.Set(i, text.Trim());
							}
						}
					}
				}
				this.stringArray.SaveChanges();
			}
			base.Finish();
		}

		// Token: 0x04002EED RID: 12013
		[Tooltip("String to split.")]
		[UIHint(UIHint.Variable)]
		public FsmString stringToSplit;

		// Token: 0x04002EEE RID: 12014
		[Tooltip("Characters used to split the string.\nUse '\\n' for newline\nUse '\\t' for tab")]
		public FsmString separators;

		// Token: 0x04002EEF RID: 12015
		[Tooltip("Remove all leading and trailing white-space characters from each seperated string.")]
		public FsmBool trimStrings;

		// Token: 0x04002EF0 RID: 12016
		[Tooltip("Optional characters used to trim each seperated string.")]
		public FsmString trimChars;

		// Token: 0x04002EF1 RID: 12017
		[ArrayEditor(VariableType.String, "", 0, 0, 65536)]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the split strings in a String Array.")]
		public FsmArray stringArray;
	}
}
