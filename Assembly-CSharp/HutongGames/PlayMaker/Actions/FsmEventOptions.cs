using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000698 RID: 1688
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sets how subsequent events sent in this state are handled.")]
	public class FsmEventOptions : FsmStateAction
	{
		// Token: 0x06003633 RID: 13875 RVA: 0x000EB3A4 File Offset: 0x000E95A4
		public override void Reset()
		{
			this.sendToFsmComponent = null;
			this.sendToGameObject = null;
			this.fsmName = string.Empty;
			this.sendToChildren = false;
			this.broadcastToAll = false;
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x000EB3E8 File Offset: 0x000E95E8
		public override void OnUpdate()
		{
		}

		// Token: 0x0400272F RID: 10031
		public PlayMakerFSM sendToFsmComponent;

		// Token: 0x04002730 RID: 10032
		public FsmGameObject sendToGameObject;

		// Token: 0x04002731 RID: 10033
		public FsmString fsmName;

		// Token: 0x04002732 RID: 10034
		public FsmBool sendToChildren;

		// Token: 0x04002733 RID: 10035
		public FsmBool broadcastToAll;
	}
}
