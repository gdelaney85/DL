using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000740 RID: 1856
	[Tooltip("Get the number of hosts on the master server.\n\nUse MasterServer Get Host Data to get host data at a specific index.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerGetHostCount : FsmStateAction
	{
		// Token: 0x060038DC RID: 14556 RVA: 0x000F44E0 File Offset: 0x000F26E0
		public override void OnEnter()
		{
			this.count.Value = MasterServer.PollHostList().Length;
			base.Finish();
		}

		// Token: 0x04002A38 RID: 10808
		[RequiredField]
		[Tooltip("The number of hosts on the MasterServer.")]
		[UIHint(UIHint.Variable)]
		public FsmInt count;
	}
}
