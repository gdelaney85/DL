using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000696 RID: 1686
	[Tooltip("Forwards all event received by this FSM to another target. Optionally specify a list of events to ignore.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class ForwardAllEvents : FsmStateAction
	{
		// Token: 0x0600362D RID: 13869 RVA: 0x000EB278 File Offset: 0x000E9478
		public override void Reset()
		{
			this.forwardTo = new FsmEventTarget
			{
				target = FsmEventTarget.EventTarget.FSMComponent
			};
			this.exceptThese = new FsmEvent[]
			{
				FsmEvent.Finished
			};
			this.eatEvents = true;
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x000EB2B4 File Offset: 0x000E94B4
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.exceptThese != null)
			{
				foreach (FsmEvent fsmEvent2 in this.exceptThese)
				{
					if (fsmEvent2 == fsmEvent)
					{
						return false;
					}
				}
			}
			base.Fsm.Event(this.forwardTo, fsmEvent);
			return this.eatEvents;
		}

		// Token: 0x04002729 RID: 10025
		[Tooltip("Forward to this target.")]
		public FsmEventTarget forwardTo;

		// Token: 0x0400272A RID: 10026
		[Tooltip("Don't forward these events.")]
		public FsmEvent[] exceptThese;

		// Token: 0x0400272B RID: 10027
		[Tooltip("Should this action eat the events or pass them on.")]
		public bool eatEvents;
	}
}
