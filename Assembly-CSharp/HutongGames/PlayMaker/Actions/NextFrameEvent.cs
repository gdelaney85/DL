using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076A RID: 1898
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends an Event in the next frame. Useful if you want to loop states every frame.")]
	public class NextFrameEvent : FsmStateAction
	{
		// Token: 0x06003975 RID: 14709 RVA: 0x000F6284 File Offset: 0x000F4484
		public override void Reset()
		{
			this.sendEvent = null;
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x000F6290 File Offset: 0x000F4490
		public override void OnEnter()
		{
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000F6294 File Offset: 0x000F4494
		public override void OnUpdate()
		{
			base.Finish();
			base.Fsm.Event(this.sendEvent);
		}

		// Token: 0x04002ADE RID: 10974
		[RequiredField]
		public FsmEvent sendEvent;
	}
}
