using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074E RID: 1870
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the number of connected players.\n\nOn a client this returns 1 (the server).")]
	public class NetworkGetConnectionsCount : FsmStateAction
	{
		// Token: 0x06003910 RID: 14608 RVA: 0x000F4F90 File Offset: 0x000F3190
		public override void Reset()
		{
			this.connectionsCount = null;
			this.everyFrame = true;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x000F4FA0 File Offset: 0x000F31A0
		public override void OnEnter()
		{
			this.connectionsCount.Value = Network.connections.Length;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x000F4FC8 File Offset: 0x000F31C8
		public override void OnUpdate()
		{
			this.connectionsCount.Value = Network.connections.Length;
		}

		// Token: 0x04002A79 RID: 10873
		[Tooltip("Number of connected players.")]
		[UIHint(UIHint.Variable)]
		public FsmInt connectionsCount;

		// Token: 0x04002A7A RID: 10874
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
