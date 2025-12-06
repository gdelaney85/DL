using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000669 RID: 1641
	[Tooltip("Logs the value of an Object Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugObject : BaseLogAction
	{
		// Token: 0x06003575 RID: 13685 RVA: 0x000E9054 File Offset: 0x000E7254
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.fsmObject = null;
			base.Reset();
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x000E906C File Offset: 0x000E726C
		public override void OnEnter()
		{
			string text = "None";
			if (!this.fsmObject.IsNone)
			{
				text = this.fsmObject.Name + ": " + this.fsmObject;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x0400267C RID: 9852
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400267D RID: 9853
		[UIHint(UIHint.Variable)]
		[Tooltip("The Object variable to debug.")]
		public FsmObject fsmObject;
	}
}
