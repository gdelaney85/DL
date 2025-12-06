using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000746 RID: 1862
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Set the IP address, port, update rate and dedicated server flag of the master server.")]
	public class MasterServerSetProperties : FsmStateAction
	{
		// Token: 0x060038F4 RID: 14580 RVA: 0x000F4A0C File Offset: 0x000F2C0C
		public override void Reset()
		{
			this.ipAddress = "127.0.0.1";
			this.port = 10002;
			this.updateRate = 60;
			this.dedicatedServer = false;
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000F4A48 File Offset: 0x000F2C48
		public override void OnEnter()
		{
			this.SetMasterServerProperties();
			base.Finish();
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000F4A58 File Offset: 0x000F2C58
		private void SetMasterServerProperties()
		{
			MasterServer.ipAddress = this.ipAddress.Value;
			MasterServer.port = this.port.Value;
			MasterServer.updateRate = this.updateRate.Value;
			MasterServer.dedicatedServer = this.dedicatedServer.Value;
		}

		// Token: 0x04002A5E RID: 10846
		[Tooltip("Set the IP address of the master server.")]
		public FsmString ipAddress;

		// Token: 0x04002A5F RID: 10847
		[Tooltip("Set the connection port of the master server.")]
		public FsmInt port;

		// Token: 0x04002A60 RID: 10848
		[Tooltip("Set the minimum update rate for master server host information update. Default is 60 seconds.")]
		public FsmInt updateRate;

		// Token: 0x04002A61 RID: 10849
		[Tooltip("Set if this machine is a dedicated server.")]
		public FsmBool dedicatedServer;
	}
}
