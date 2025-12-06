using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000613 RID: 1555
	[ActionCategory(ActionCategory.Application)]
	[Tooltip("Sets if the Application should play in the background. Useful for servers or testing network games on one machine.")]
	public class ApplicationRunInBackground : FsmStateAction
	{
		// Token: 0x06003410 RID: 13328 RVA: 0x000E3BF0 File Offset: 0x000E1DF0
		public override void Reset()
		{
			this.runInBackground = true;
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x000E3C00 File Offset: 0x000E1E00
		public override void OnEnter()
		{
			Application.runInBackground = this.runInBackground.Value;
			base.Finish();
		}

		// Token: 0x04002507 RID: 9479
		public FsmBool runInBackground;
	}
}
