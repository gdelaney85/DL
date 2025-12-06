using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000747 RID: 1863
	[Tooltip("Unregister this server from the master server.\n\nDoes nothing if the server is not registered or has already unregistered.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerUnregisterHost : FsmStateAction
	{
		// Token: 0x060038F8 RID: 14584 RVA: 0x000F4AB0 File Offset: 0x000F2CB0
		public override void OnEnter()
		{
			MasterServer.UnregisterHost();
			base.Finish();
		}
	}
}
