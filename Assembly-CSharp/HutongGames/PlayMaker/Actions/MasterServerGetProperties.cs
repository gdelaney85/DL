using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000743 RID: 1859
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the IP address, port, update rate and dedicated server flag of the master server and store in variables.")]
	public class MasterServerGetProperties : FsmStateAction
	{
		// Token: 0x060038E6 RID: 14566 RVA: 0x000F485C File Offset: 0x000F2A5C
		public override void Reset()
		{
			this.ipAddress = null;
			this.port = null;
			this.updateRate = null;
			this.dedicatedServer = null;
			this.isDedicatedServerEvent = null;
			this.isNotDedicatedServerEvent = null;
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000F4894 File Offset: 0x000F2A94
		public override void OnEnter()
		{
			this.GetMasterServerProperties();
			base.Finish();
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x000F48A4 File Offset: 0x000F2AA4
		private void GetMasterServerProperties()
		{
			this.ipAddress.Value = MasterServer.ipAddress;
			this.port.Value = MasterServer.port;
			this.updateRate.Value = MasterServer.updateRate;
			bool flag = MasterServer.dedicatedServer;
			this.dedicatedServer.Value = flag;
			if (flag && this.isDedicatedServerEvent != null)
			{
				base.Fsm.Event(this.isDedicatedServerEvent);
			}
			if (!flag && this.isNotDedicatedServerEvent != null)
			{
				base.Fsm.Event(this.isNotDedicatedServerEvent);
			}
		}

		// Token: 0x04002A53 RID: 10835
		[UIHint(UIHint.Variable)]
		[Tooltip("The IP address of the master server.")]
		public FsmString ipAddress;

		// Token: 0x04002A54 RID: 10836
		[UIHint(UIHint.Variable)]
		[Tooltip("The connection port of the master server.")]
		public FsmInt port;

		// Token: 0x04002A55 RID: 10837
		[Tooltip("The minimum update rate for master server host information update. Default is 60 seconds")]
		[UIHint(UIHint.Variable)]
		public FsmInt updateRate;

		// Token: 0x04002A56 RID: 10838
		[UIHint(UIHint.Variable)]
		[Tooltip("Flag to report if this machine is a dedicated server.")]
		public FsmBool dedicatedServer;

		// Token: 0x04002A57 RID: 10839
		[Tooltip("Event sent if this machine is a dedicated server")]
		public FsmEvent isDedicatedServerEvent;

		// Token: 0x04002A58 RID: 10840
		[Tooltip("Event sent if this machine is not a dedicated server")]
		public FsmEvent isNotDedicatedServerEvent;
	}
}
