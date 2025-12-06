using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000697 RID: 1687
	[Tooltip("Forward an event received by this FSM to another target.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class ForwardEvent : FsmStateAction
	{
		// Token: 0x06003630 RID: 13872 RVA: 0x000EB314 File Offset: 0x000E9514
		public override void Reset()
		{
			this.forwardTo = new FsmEventTarget
			{
				target = FsmEventTarget.EventTarget.FSMComponent
			};
			this.eventsToForward = null;
			this.eatEvents = true;
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x000EB344 File Offset: 0x000E9544
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.eventsToForward != null)
			{
				foreach (FsmEvent fsmEvent2 in this.eventsToForward)
				{
					if (fsmEvent2 == fsmEvent)
					{
						base.Fsm.Event(this.forwardTo, fsmEvent);
						return this.eatEvents;
					}
				}
			}
			return false;
		}

		// Token: 0x0400272C RID: 10028
		[Tooltip("Forward to this target.")]
		public FsmEventTarget forwardTo;

		// Token: 0x0400272D RID: 10029
		[Tooltip("The events to forward.")]
		public FsmEvent[] eventsToForward;

		// Token: 0x0400272E RID: 10030
		[Tooltip("Should this action eat the events or pass them on.")]
		public bool eatEvents;
	}
}
