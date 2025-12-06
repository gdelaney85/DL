using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000759 RID: 1881
	[Tooltip("Get the current network time (seconds).")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetTime : FsmStateAction
	{
		// Token: 0x06003939 RID: 14649 RVA: 0x000F58B4 File Offset: 0x000F3AB4
		public override void Reset()
		{
			this.time = null;
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x000F58C0 File Offset: 0x000F3AC0
		public override void OnEnter()
		{
			this.time.Value = (float)Network.time;
			base.Finish();
		}

		// Token: 0x04002AAC RID: 10924
		[Tooltip("The network time.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat time;
	}
}
