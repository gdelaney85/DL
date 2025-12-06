using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000660 RID: 1632
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Logs the value of a Bool Variable in the PlayMaker Log Window.")]
	public class DebugBool : BaseLogAction
	{
		// Token: 0x0600355D RID: 13661 RVA: 0x000E8BBC File Offset: 0x000E6DBC
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.boolVariable = null;
			base.Reset();
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x000E8BD4 File Offset: 0x000E6DD4
		public override void OnEnter()
		{
			string text = "None";
			if (!this.boolVariable.IsNone)
			{
				text = this.boolVariable.Name + ": " + this.boolVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002664 RID: 9828
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002665 RID: 9829
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to debug.")]
		public FsmBool boolVariable;
	}
}
