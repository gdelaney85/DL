using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E9 RID: 2025
	[ActionCategory(ActionCategory.Enum)]
	[Tooltip("Sets the value of an Enum Variable.")]
	public class SetEnumValue : FsmStateAction
	{
		// Token: 0x06003BD5 RID: 15317 RVA: 0x000FF5C4 File Offset: 0x000FD7C4
		public override void Reset()
		{
			this.enumVariable = null;
			this.enumValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x000FF5DC File Offset: 0x000FD7DC
		public override void OnEnter()
		{
			this.DoSetEnumValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x000FF5F8 File Offset: 0x000FD7F8
		public override void OnUpdate()
		{
			this.DoSetEnumValue();
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x000FF600 File Offset: 0x000FD800
		private void DoSetEnumValue()
		{
			this.enumVariable.Value = this.enumValue.Value;
		}

		// Token: 0x04002D69 RID: 11625
		[UIHint(UIHint.Variable)]
		[Tooltip("The Enum Variable to set.")]
		public FsmEnum enumVariable;

		// Token: 0x04002D6A RID: 11626
		[MatchFieldType("enumVariable")]
		[Tooltip("The Enum value to set the variable to.")]
		public FsmEnum enumValue;

		// Token: 0x04002D6B RID: 11627
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
