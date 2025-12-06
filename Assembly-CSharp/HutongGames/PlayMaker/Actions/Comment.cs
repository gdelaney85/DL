using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200064A RID: 1610
	[Tooltip("Adds a text area to the action list. NOTE: Doesn't do anything, just for notes...")]
	[ActionCategory(ActionCategory.Debug)]
	public class Comment : FsmStateAction
	{
		// Token: 0x060034F7 RID: 13559 RVA: 0x000E78DC File Offset: 0x000E5ADC
		public override void Reset()
		{
			this.comment = string.Empty;
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000E78EC File Offset: 0x000E5AEC
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x04002600 RID: 9728
		[UIHint(UIHint.Comment)]
		public string comment;
	}
}
