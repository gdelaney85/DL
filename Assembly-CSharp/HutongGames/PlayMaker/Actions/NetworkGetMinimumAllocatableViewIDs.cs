using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000754 RID: 1876
	[Tooltip("Get the minimum number of ViewID numbers in the ViewID pool given to clients by the server. The default value is 100.\n\nThe ViewID pools are given to each player as he connects and are refreshed with new numbers if the player runs out. The server and clients should be in sync regarding this value.\n\nSetting this higher only on the server has the effect that he sends more view ID numbers to clients, than they really want.\n\nSetting this higher only on clients means they request more view IDs more often, for example twice in a row, as the pools received from the server don't contain enough numbers. ")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetMinimumAllocatableViewIDs : FsmStateAction
	{
		// Token: 0x06003926 RID: 14630 RVA: 0x000F5300 File Offset: 0x000F3500
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x000F530C File Offset: 0x000F350C
		public override void OnEnter()
		{
			this.result.Value = Network.minimumAllocatableViewIDs;
			base.Finish();
		}

		// Token: 0x04002A8E RID: 10894
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the minimum number of ViewID numbers in the ViewID pool given to clients by the server. The default value is 100.")]
		public FsmInt result;
	}
}
