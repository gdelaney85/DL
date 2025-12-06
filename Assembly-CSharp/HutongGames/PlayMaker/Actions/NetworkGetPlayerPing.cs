using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074C RID: 1868
	[Tooltip("Get the last average ping time to the given player in milliseconds. \nIf the player can't be found -1 will be returned. Pings are automatically sent out every couple of seconds.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetPlayerPing : FsmStateAction
	{
		// Token: 0x06003907 RID: 14599 RVA: 0x000F4D5C File Offset: 0x000F2F5C
		public override void Reset()
		{
			this.playerIndex = null;
			this.averagePing = null;
			this.PlayerNotFoundEvent = null;
			this.PlayerFoundEvent = null;
			this.cachePlayerReference = true;
			this.everyFrame = false;
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x000F4D94 File Offset: 0x000F2F94
		public override void OnEnter()
		{
			if (this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			this.GetAveragePing();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x000F4DE4 File Offset: 0x000F2FE4
		public override void OnUpdate()
		{
			this.GetAveragePing();
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x000F4DEC File Offset: 0x000F2FEC
		private void GetAveragePing()
		{
			if (!this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			int num = Network.GetAveragePing(this._player);
			if (!this.averagePing.IsNone)
			{
				this.averagePing.Value = num;
			}
			if (num == -1 && this.PlayerNotFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerNotFoundEvent);
			}
			if (num != -1 && this.PlayerFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerFoundEvent);
			}
		}

		// Token: 0x04002A6C RID: 10860
		[RequiredField]
		[Tooltip("The Index of the player in the network connections list.")]
		[UIHint(UIHint.Variable)]
		[ActionSection("Setup")]
		public FsmInt playerIndex;

		// Token: 0x04002A6D RID: 10861
		[Tooltip("The player reference is cached, that is if the connections list changes, the player reference remains.")]
		public bool cachePlayerReference = true;

		// Token: 0x04002A6E RID: 10862
		public bool everyFrame;

		// Token: 0x04002A6F RID: 10863
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the last average ping time to the given player in milliseconds.")]
		[RequiredField]
		public FsmInt averagePing;

		// Token: 0x04002A70 RID: 10864
		[Tooltip("Event to send if the player can't be found. Average Ping is set to -1.")]
		public FsmEvent PlayerNotFoundEvent;

		// Token: 0x04002A71 RID: 10865
		[Tooltip("Event to send if the player is found (pings back).")]
		public FsmEvent PlayerFoundEvent;

		// Token: 0x04002A72 RID: 10866
		private NetworkPlayer _player;
	}
}
