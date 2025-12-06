using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D8 RID: 2008
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends the next event on the state each time the state is entered.")]
	public class SequenceEvent : FsmStateAction
	{
		// Token: 0x06003B87 RID: 15239 RVA: 0x000FEA10 File Offset: 0x000FCC10
		public override void Reset()
		{
			this.delay = null;
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x000FEA1C File Offset: 0x000FCC1C
		public override void OnEnter()
		{
			int num = base.State.Transitions.Length;
			if (num > 0)
			{
				FsmEvent fsmEvent = base.State.Transitions[this.eventIndex].FsmEvent;
				if (this.delay.Value < 0.001f)
				{
					base.Fsm.Event(fsmEvent);
					base.Finish();
				}
				else
				{
					this.delayedEvent = base.Fsm.DelayedEvent(fsmEvent, this.delay.Value);
				}
				this.eventIndex++;
				if (this.eventIndex == num)
				{
					this.eventIndex = 0;
				}
			}
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000FEAC0 File Offset: 0x000FCCC0
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x04002D32 RID: 11570
		[HasFloatSlider(0f, 10f)]
		public FsmFloat delay;

		// Token: 0x04002D33 RID: 11571
		private DelayedEvent delayedEvent;

		// Token: 0x04002D34 RID: 11572
		private int eventIndex;
	}
}
