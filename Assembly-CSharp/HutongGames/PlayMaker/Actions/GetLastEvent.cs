using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F4 RID: 1780
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Gets the event that caused the transition to the current state, and stores it in a String Variable.")]
	public class GetLastEvent : FsmStateAction
	{
		// Token: 0x06003793 RID: 14227 RVA: 0x000F04D0 File Offset: 0x000EE6D0
		public override void Reset()
		{
			this.storeEvent = null;
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x000F04DC File Offset: 0x000EE6DC
		public override void OnEnter()
		{
			this.storeEvent.Value = ((base.Fsm.LastTransition != null) ? base.Fsm.LastTransition.EventName : "START");
			base.Finish();
		}

		// Token: 0x040028ED RID: 10477
		[UIHint(UIHint.Variable)]
		public FsmString storeEvent;
	}
}
