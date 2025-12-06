using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000666 RID: 1638
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Logs the value of a Game Object Variable in the PlayMaker Log Window.")]
	public class DebugGameObject : BaseLogAction
	{
		// Token: 0x0600356C RID: 13676 RVA: 0x000E8EE0 File Offset: 0x000E70E0
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.gameObject = null;
			base.Reset();
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x000E8EF8 File Offset: 0x000E70F8
		public override void OnEnter()
		{
			string text = "None";
			if (!this.gameObject.IsNone)
			{
				text = this.gameObject.Name + ": " + this.gameObject;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x04002676 RID: 9846
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002677 RID: 9847
		[UIHint(UIHint.Variable)]
		[Tooltip("The GameObject variable to debug.")]
		public FsmGameObject gameObject;
	}
}
