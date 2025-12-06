using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000663 RID: 1635
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Logs the value of an Enum Variable in the PlayMaker Log Window.")]
	public class DebugEnum : BaseLogAction
	{
		// Token: 0x06003563 RID: 13667 RVA: 0x000E8D7C File Offset: 0x000E6F7C
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.enumVariable = null;
			base.Reset();
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x000E8D94 File Offset: 0x000E6F94
		public override void OnEnter()
		{
			string text = "None";
			if (!this.enumVariable.IsNone)
			{
				text = this.enumVariable.Name + ": " + this.enumVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002670 RID: 9840
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002671 RID: 9841
		[Tooltip("The Enum Variable to debug.")]
		[UIHint(UIHint.Variable)]
		public FsmEnum enumVariable;
	}
}
