using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000741 RID: 1857
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get host data from the master server.")]
	public class MasterServerGetHostData : FsmStateAction
	{
		// Token: 0x060038DE RID: 14558 RVA: 0x000F4504 File Offset: 0x000F2704
		public override void Reset()
		{
			this.hostIndex = null;
			this.useNat = null;
			this.gameType = null;
			this.gameName = null;
			this.connectedPlayers = null;
			this.playerLimit = null;
			this.ipAddress = null;
			this.port = null;
			this.passwordProtected = null;
			this.comment = null;
			this.guid = null;
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x000F4560 File Offset: 0x000F2760
		public override void OnEnter()
		{
			this.GetHostData();
			base.Finish();
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000F4570 File Offset: 0x000F2770
		private void GetHostData()
		{
			int num = MasterServer.PollHostList().Length;
			int value = this.hostIndex.Value;
			if (value < 0 || value >= num)
			{
				this.LogError("MasterServer Host index out of range!");
				return;
			}
			HostData hostData = MasterServer.PollHostList()[value];
			if (hostData == null)
			{
				this.LogError("MasterServer HostData could not found at index " + value);
				return;
			}
			this.useNat.Value = hostData.useNat;
			this.gameType.Value = hostData.gameType;
			this.gameName.Value = hostData.gameName;
			this.connectedPlayers.Value = hostData.connectedPlayers;
			this.playerLimit.Value = hostData.playerLimit;
			this.ipAddress.Value = hostData.ip[0];
			this.port.Value = hostData.port;
			this.passwordProtected.Value = hostData.passwordProtected;
			this.comment.Value = hostData.comment;
			this.guid.Value = hostData.guid;
		}

		// Token: 0x04002A39 RID: 10809
		[RequiredField]
		[Tooltip("The index into the MasterServer Host List")]
		public FsmInt hostIndex;

		// Token: 0x04002A3A RID: 10810
		[UIHint(UIHint.Variable)]
		[Tooltip("Does this server require NAT punchthrough?")]
		public FsmBool useNat;

		// Token: 0x04002A3B RID: 10811
		[Tooltip("The type of the game (e.g., 'MyUniqueGameType')")]
		[UIHint(UIHint.Variable)]
		public FsmString gameType;

		// Token: 0x04002A3C RID: 10812
		[Tooltip("The name of the game (e.g., 'John Does's Game')")]
		[UIHint(UIHint.Variable)]
		public FsmString gameName;

		// Token: 0x04002A3D RID: 10813
		[UIHint(UIHint.Variable)]
		[Tooltip("Currently connected players")]
		public FsmInt connectedPlayers;

		// Token: 0x04002A3E RID: 10814
		[Tooltip("Maximum players limit")]
		[UIHint(UIHint.Variable)]
		public FsmInt playerLimit;

		// Token: 0x04002A3F RID: 10815
		[Tooltip("Server IP address.")]
		[UIHint(UIHint.Variable)]
		public FsmString ipAddress;

		// Token: 0x04002A40 RID: 10816
		[Tooltip("Server port")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002A41 RID: 10817
		[UIHint(UIHint.Variable)]
		[Tooltip("Does the server require a password?")]
		public FsmBool passwordProtected;

		// Token: 0x04002A42 RID: 10818
		[UIHint(UIHint.Variable)]
		[Tooltip("A miscellaneous comment (can hold data)")]
		public FsmString comment;

		// Token: 0x04002A43 RID: 10819
		[UIHint(UIHint.Variable)]
		[Tooltip("The GUID of the host, needed when connecting with NAT punchthrough.")]
		public FsmString guid;
	}
}
