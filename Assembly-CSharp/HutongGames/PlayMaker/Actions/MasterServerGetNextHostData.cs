using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000742 RID: 1858
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the next host data from the master server. \nEach time this action is called it gets the next connected host.This lets you quickly loop through all the connected hosts to get information on each one.")]
	public class MasterServerGetNextHostData : FsmStateAction
	{
		// Token: 0x060038E2 RID: 14562 RVA: 0x000F4684 File Offset: 0x000F2884
		public override void Reset()
		{
			this.finishedEvent = null;
			this.loopEvent = null;
			this.index = null;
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

		// Token: 0x060038E3 RID: 14563 RVA: 0x000F46EC File Offset: 0x000F28EC
		public override void OnEnter()
		{
			this.DoGetNextHostData();
			base.Finish();
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000F46FC File Offset: 0x000F28FC
		private void DoGetNextHostData()
		{
			if (this.nextItemIndex >= MasterServer.PollHostList().Length)
			{
				this.nextItemIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			HostData hostData = MasterServer.PollHostList()[this.nextItemIndex];
			this.index.Value = this.nextItemIndex;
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
			if (this.nextItemIndex >= MasterServer.PollHostList().Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			this.nextItemIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x04002A44 RID: 10820
		[ActionSection("Set up")]
		[Tooltip("Event to send for looping.")]
		public FsmEvent loopEvent;

		// Token: 0x04002A45 RID: 10821
		[Tooltip("Event to send when there are no more hosts.")]
		public FsmEvent finishedEvent;

		// Token: 0x04002A46 RID: 10822
		[Tooltip("The index into the MasterServer Host List")]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		public FsmInt index;

		// Token: 0x04002A47 RID: 10823
		[Tooltip("Does this server require NAT punchthrough?")]
		[UIHint(UIHint.Variable)]
		public FsmBool useNat;

		// Token: 0x04002A48 RID: 10824
		[UIHint(UIHint.Variable)]
		[Tooltip("The type of the game (e.g., 'MyUniqueGameType')")]
		public FsmString gameType;

		// Token: 0x04002A49 RID: 10825
		[UIHint(UIHint.Variable)]
		[Tooltip("The name of the game (e.g., 'John Does's Game')")]
		public FsmString gameName;

		// Token: 0x04002A4A RID: 10826
		[UIHint(UIHint.Variable)]
		[Tooltip("Currently connected players")]
		public FsmInt connectedPlayers;

		// Token: 0x04002A4B RID: 10827
		[Tooltip("Maximum players limit")]
		[UIHint(UIHint.Variable)]
		public FsmInt playerLimit;

		// Token: 0x04002A4C RID: 10828
		[Tooltip("Server IP address.")]
		[UIHint(UIHint.Variable)]
		public FsmString ipAddress;

		// Token: 0x04002A4D RID: 10829
		[Tooltip("Server port")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x04002A4E RID: 10830
		[Tooltip("Does the server require a password?")]
		[UIHint(UIHint.Variable)]
		public FsmBool passwordProtected;

		// Token: 0x04002A4F RID: 10831
		[Tooltip("A miscellaneous comment (can hold data)")]
		[UIHint(UIHint.Variable)]
		public FsmString comment;

		// Token: 0x04002A50 RID: 10832
		[UIHint(UIHint.Variable)]
		[Tooltip("The GUID of the host, needed when connecting with NAT punchthrough.")]
		public FsmString guid;

		// Token: 0x04002A51 RID: 10833
		private int nextItemIndex;

		// Token: 0x04002A52 RID: 10834
		private bool noMoreItems;
	}
}
