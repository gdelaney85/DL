using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D7 RID: 2007
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends a Random Event picked from an array of Events. Optionally set the relative weight of each event.")]
	public class SendRandomEvent : FsmStateAction
	{
		// Token: 0x06003B83 RID: 15235 RVA: 0x000FE910 File Offset: 0x000FCB10
		public override void Reset()
		{
			this.events = new FsmEvent[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.delay = null;
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x000FE964 File Offset: 0x000FCB64
		public override void OnEnter()
		{
			if (this.events.Length > 0)
			{
				int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
				if (randomWeightedIndex != -1)
				{
					if (this.delay.Value < 0.001f)
					{
						base.Fsm.Event(this.events[randomWeightedIndex]);
						base.Finish();
					}
					else
					{
						this.delayedEvent = base.Fsm.DelayedEvent(this.events[randomWeightedIndex], this.delay.Value);
					}
					return;
				}
			}
			base.Finish();
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x000FE9F0 File Offset: 0x000FCBF0
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x04002D2E RID: 11566
		[CompoundArray("Events", "Event", "Weight")]
		public FsmEvent[] events;

		// Token: 0x04002D2F RID: 11567
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002D30 RID: 11568
		public FsmFloat delay;

		// Token: 0x04002D31 RID: 11569
		private DelayedEvent delayedEvent;
	}
}
