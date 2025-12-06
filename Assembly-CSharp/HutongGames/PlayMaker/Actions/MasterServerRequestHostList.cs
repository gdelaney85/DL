using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000745 RID: 1861
	[Tooltip("Request a host list from the master server.\n\nUse MasterServer Get Host Data to get info on each host in the host list.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerRequestHostList : FsmStateAction
	{
		// Token: 0x060038EE RID: 14574 RVA: 0x000F49A4 File Offset: 0x000F2BA4
		public override void Reset()
		{
			this.gameTypeName = null;
			this.HostListArrivedEvent = null;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000F49B4 File Offset: 0x000F2BB4
		public override void OnEnter()
		{
			this.DoMasterServerRequestHost();
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000F49BC File Offset: 0x000F2BBC
		public override void OnUpdate()
		{
			this.WatchServerRequestHost();
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000F49C4 File Offset: 0x000F2BC4
		private void DoMasterServerRequestHost()
		{
			MasterServer.ClearHostList();
			MasterServer.RequestHostList(this.gameTypeName.Value);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000F49DC File Offset: 0x000F2BDC
		private void WatchServerRequestHost()
		{
			if (MasterServer.PollHostList().Length != 0)
			{
				base.Fsm.Event(this.HostListArrivedEvent);
				base.Finish();
			}
		}

		// Token: 0x04002A5C RID: 10844
		[Tooltip("The unique game type name.")]
		[RequiredField]
		public FsmString gameTypeName;

		// Token: 0x04002A5D RID: 10845
		[Tooltip("Event sent when the host list has arrived. NOTE: The action will not Finish until the host list arrives.")]
		public FsmEvent HostListArrivedEvent;
	}
}
