using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073F RID: 1855
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Clear the host list which was received by MasterServer Request Host List")]
	public class MasterServerClearHostList : FsmStateAction
	{
		// Token: 0x060038DA RID: 14554 RVA: 0x000F44C8 File Offset: 0x000F26C8
		public override void OnEnter()
		{
			MasterServer.ClearHostList();
			base.Finish();
		}
	}
}
