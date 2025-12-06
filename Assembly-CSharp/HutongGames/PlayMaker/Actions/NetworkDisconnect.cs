using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074B RID: 1867
	[Tooltip("Disconnect from the server.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkDisconnect : FsmStateAction
	{
		// Token: 0x06003905 RID: 14597 RVA: 0x000F4D3C File Offset: 0x000F2F3C
		public override void OnEnter()
		{
			Network.Disconnect();
			base.Finish();
		}
	}
}
