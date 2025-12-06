using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085E RID: 2142
	[Tooltip("Logs the value of a Vector2 Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugVector2 : FsmStateAction
	{
		// Token: 0x06003DD3 RID: 15827 RVA: 0x001063E8 File Offset: 0x001045E8
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.vector2Variable = null;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x001063F8 File Offset: 0x001045F8
		public override void OnEnter()
		{
			string text = "None";
			if (!this.vector2Variable.IsNone)
			{
				text = this.vector2Variable.Name + ": " + this.vector2Variable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, false);
			base.Finish();
		}

		// Token: 0x04002F8A RID: 12170
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002F8B RID: 12171
		[Tooltip("Prints the value of a Vector2 variable in the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;
	}
}
