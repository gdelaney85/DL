using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000664 RID: 1636
	[Tooltip("Logs the value of a Float Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugFloat : BaseLogAction
	{
		// Token: 0x06003566 RID: 13670 RVA: 0x000E8E00 File Offset: 0x000E7000
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.floatVariable = null;
			base.Reset();
		}

		// Token: 0x06003567 RID: 13671 RVA: 0x000E8E18 File Offset: 0x000E7018
		public override void OnEnter()
		{
			string text = "None";
			if (!this.floatVariable.IsNone)
			{
				text = this.floatVariable.Name + ": " + this.floatVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002672 RID: 9842
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002673 RID: 9843
		[Tooltip("The Float variable to debug.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;
	}
}
