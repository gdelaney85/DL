using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000752 RID: 1874
	[Tooltip("Get the maximum amount of connections/players allowed.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetMaximumConnections : FsmStateAction
	{
		// Token: 0x0600391F RID: 14623 RVA: 0x000F5204 File Offset: 0x000F3404
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x000F5210 File Offset: 0x000F3410
		public override void OnEnter()
		{
			this.result.Value = Network.maxConnections;
			base.Finish();
		}

		// Token: 0x04002A88 RID: 10888
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the maximum amount of connections/players allowed.")]
		public FsmInt result;
	}
}
