using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000695 RID: 1685
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Replaces each format item in a specified string with the text equivalent of variable's value. Stores the result in a string variable.")]
	public class FormatString : FsmStateAction
	{
		// Token: 0x06003628 RID: 13864 RVA: 0x000EB16C File Offset: 0x000E936C
		public override void Reset()
		{
			this.format = null;
			this.variables = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000EB18C File Offset: 0x000E938C
		public override void OnEnter()
		{
			this.objectArray = new object[this.variables.Length];
			this.DoFormatString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x000EB1C4 File Offset: 0x000E93C4
		public override void OnUpdate()
		{
			this.DoFormatString();
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000EB1CC File Offset: 0x000E93CC
		private void DoFormatString()
		{
			for (int i = 0; i < this.variables.Length; i++)
			{
				this.variables[i].UpdateValue();
				this.objectArray[i] = this.variables[i].GetValue();
			}
			try
			{
				this.storeResult.Value = string.Format(this.format.Value, this.objectArray);
			}
			catch (FormatException ex)
			{
				this.LogError(ex.Message);
				base.Finish();
			}
		}

		// Token: 0x04002724 RID: 10020
		[RequiredField]
		[Tooltip("E.g. Hello {0} and {1}\nWith 2 variables that replace {0} and {1}\nSee C# string.Format docs.")]
		public FsmString format;

		// Token: 0x04002725 RID: 10021
		[Tooltip("Variables to use for each formatting item.")]
		public FsmVar[] variables;

		// Token: 0x04002726 RID: 10022
		[Tooltip("Store the formatted result in a string variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002727 RID: 10023
		[Tooltip("Repeat every frame. This is useful if the variables are changing.")]
		public bool everyFrame;

		// Token: 0x04002728 RID: 10024
		private object[] objectArray;
	}
}
