using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000659 RID: 1625
	[Tooltip("Converts an Integer value to a String value with an optional format.")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertIntToString : FsmStateAction
	{
		// Token: 0x0600353E RID: 13630 RVA: 0x000E8498 File Offset: 0x000E6698
		public override void Reset()
		{
			this.intVariable = null;
			this.stringVariable = null;
			this.everyFrame = false;
			this.format = null;
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x000E84B8 File Offset: 0x000E66B8
		public override void OnEnter()
		{
			this.DoConvertIntToString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x000E84D4 File Offset: 0x000E66D4
		public override void OnUpdate()
		{
			this.DoConvertIntToString();
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x000E84DC File Offset: 0x000E66DC
		private void DoConvertIntToString()
		{
			if (this.format.IsNone || string.IsNullOrEmpty(this.format.Value))
			{
				this.stringVariable.Value = this.intVariable.Value.ToString();
			}
			else
			{
				this.stringVariable.Value = this.intVariable.Value.ToString(this.format.Value);
			}
		}

		// Token: 0x04002646 RID: 9798
		[Tooltip("The Int variable to convert.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x04002647 RID: 9799
		[Tooltip("A String variable to store the converted value.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002648 RID: 9800
		[Tooltip("Optional Format, allows for leading zeroes. E.g., 0000")]
		public FsmString format;

		// Token: 0x04002649 RID: 9801
		[Tooltip("Repeat every frame. Useful if the Int variable is changing.")]
		public bool everyFrame;
	}
}
