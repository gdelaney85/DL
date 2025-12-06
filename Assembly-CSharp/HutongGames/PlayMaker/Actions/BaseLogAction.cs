using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000634 RID: 1588
	public abstract class BaseLogAction : FsmStateAction
	{
		// Token: 0x0600348C RID: 13452 RVA: 0x000E5930 File Offset: 0x000E3B30
		public override void Reset()
		{
			this.sendToUnityLog = false;
		}

		// Token: 0x0400258A RID: 9610
		public bool sendToUnityLog;
	}
}
