using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000667 RID: 1639
	[Tooltip("Logs the value of an Integer Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugInt : BaseLogAction
	{
		// Token: 0x0600356F RID: 13679 RVA: 0x000E8F60 File Offset: 0x000E7160
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.intVariable = null;
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x000E8F70 File Offset: 0x000E7170
		public override void OnEnter()
		{
			string text = "None";
			if (!this.intVariable.IsNone)
			{
				text = this.intVariable.Name + ": " + this.intVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002678 RID: 9848
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002679 RID: 9849
		[UIHint(UIHint.Variable)]
		[Tooltip("The Int variable to debug.")]
		public FsmInt intVariable;
	}
}
