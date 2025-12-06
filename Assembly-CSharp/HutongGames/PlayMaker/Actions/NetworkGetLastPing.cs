using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000750 RID: 1872
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the last ping time to the given player in milliseconds. \nIf the player can't be found -1 will be returned. Pings are automatically sent out every couple of seconds.")]
	public class NetworkGetLastPing : FsmStateAction
	{
		// Token: 0x06003917 RID: 14615 RVA: 0x000F5018 File Offset: 0x000F3218
		public override void Reset()
		{
			this.playerIndex = null;
			this.lastPing = null;
			this.PlayerNotFoundEvent = null;
			this.PlayerFoundEvent = null;
			this.cachePlayerReference = true;
			this.everyFrame = false;
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x000F5050 File Offset: 0x000F3250
		public override void OnEnter()
		{
			if (this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			this.GetLastPing();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x000F50A0 File Offset: 0x000F32A0
		public override void OnUpdate()
		{
			this.GetLastPing();
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x000F50A8 File Offset: 0x000F32A8
		private void GetLastPing()
		{
			if (!this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			int num = Network.GetLastPing(this._player);
			this.lastPing.Value = num;
			if (num == -1 && this.PlayerNotFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerNotFoundEvent);
			}
			if (num != -1 && this.PlayerFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerFoundEvent);
			}
		}

		// Token: 0x04002A7C RID: 10876
		[Tooltip("The Index of the player in the network connections list.")]
		[ActionSection("Setup")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt playerIndex;

		// Token: 0x04002A7D RID: 10877
		[Tooltip("The player reference is cached, that is if the connections list changes, the player reference remains.")]
		public bool cachePlayerReference = true;

		// Token: 0x04002A7E RID: 10878
		public bool everyFrame;

		// Token: 0x04002A7F RID: 10879
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the last ping time to the given player in milliseconds.")]
		[ActionSection("Result")]
		public FsmInt lastPing;

		// Token: 0x04002A80 RID: 10880
		[Tooltip("Event to send if the player can't be found. Average Ping is set to -1.")]
		public FsmEvent PlayerNotFoundEvent;

		// Token: 0x04002A81 RID: 10881
		[Tooltip("Event to send if the player is found (pings back).")]
		public FsmEvent PlayerFoundEvent;

		// Token: 0x04002A82 RID: 10882
		private NetworkPlayer _player;
	}
}
