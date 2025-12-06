using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200066A RID: 1642
	[Tooltip("Logs the value of a Vector3 Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugVector3 : BaseLogAction
	{
		// Token: 0x06003578 RID: 13688 RVA: 0x000E90D4 File Offset: 0x000E72D4
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.vector3Variable = null;
			base.Reset();
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x000E90EC File Offset: 0x000E72EC
		public override void OnEnter()
		{
			string text = "None";
			if (!this.vector3Variable.IsNone)
			{
				text = this.vector3Variable.Name + ": " + this.vector3Variable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text, this.sendToUnityLog);
			base.Finish();
		}

		// Token: 0x0400267E RID: 9854
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400267F RID: 9855
		[Tooltip("The Vector3 variable to debug.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;
	}
}
