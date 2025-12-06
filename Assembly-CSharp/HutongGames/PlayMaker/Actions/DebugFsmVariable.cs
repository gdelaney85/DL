using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000665 RID: 1637
	[Tooltip("Print the value of any FSM Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugFsmVariable : BaseLogAction
	{
		// Token: 0x06003569 RID: 13673 RVA: 0x000E8E88 File Offset: 0x000E7088
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.variable = null;
			base.Reset();
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x000E8EA0 File Offset: 0x000E70A0
		public override void OnEnter()
		{
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, this.variable.DebugString(), this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002674 RID: 9844
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002675 RID: 9845
		[Tooltip("The variable to debug.")]
		[HideTypeFilter]
		[UIHint(UIHint.Variable)]
		public FsmVar variable;
	}
}
