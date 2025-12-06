using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000668 RID: 1640
	[Tooltip("Sends a log message to the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugLog : BaseLogAction
	{
		// Token: 0x06003572 RID: 13682 RVA: 0x000E8FE0 File Offset: 0x000E71E0
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.text = string.Empty;
			base.Reset();
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x000E9000 File Offset: 0x000E7200
		public override void OnEnter()
		{
			if (!string.IsNullOrEmpty(this.text.Value))
			{
				ActionHelpers.DebugLog(base.Fsm, this.logLevel, this.text.Value, this.sendToUnityLog);
			}
			base.Finish();
		}

		// Token: 0x0400267A RID: 9850
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400267B RID: 9851
		[Tooltip("Text to send to the log.")]
		public FsmString text;
	}
}
