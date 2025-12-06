using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B8 RID: 1976
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends a Random State Event after an optional delay. Use this to transition to a random state from the current state.")]
	public class RandomEvent : FsmStateAction
	{
		// Token: 0x06003AF5 RID: 15093 RVA: 0x000FC2BC File Offset: 0x000FA4BC
		public override void Reset()
		{
			this.delay = null;
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x000FC2C8 File Offset: 0x000FA4C8
		public override void OnEnter()
		{
			if (base.State.Transitions.Length == 0)
			{
				return;
			}
			if (this.lastEventIndex == -1)
			{
				this.lastEventIndex = UnityEngine.Random.Range(0, base.State.Transitions.Length);
			}
			if (this.delay.Value < 0.001f)
			{
				base.Fsm.Event(this.GetRandomEvent());
				base.Finish();
			}
			else
			{
				this.delayedEvent = base.Fsm.DelayedEvent(this.GetRandomEvent(), this.delay.Value);
			}
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x000FC360 File Offset: 0x000FA560
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x000FC378 File Offset: 0x000FA578
		private FsmEvent GetRandomEvent()
		{
			do
			{
				this.randomEventIndex = UnityEngine.Random.Range(0, base.State.Transitions.Length);
			}
			while (this.noRepeat.Value && base.State.Transitions.Length > 1 && this.randomEventIndex == this.lastEventIndex);
			this.lastEventIndex = this.randomEventIndex;
			return base.State.Transitions[this.randomEventIndex].FsmEvent;
		}

		// Token: 0x04002C86 RID: 11398
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Delay before sending the event.")]
		public FsmFloat delay;

		// Token: 0x04002C87 RID: 11399
		[Tooltip("Don't repeat the same event twice in a row.")]
		public FsmBool noRepeat;

		// Token: 0x04002C88 RID: 11400
		private DelayedEvent delayedEvent;

		// Token: 0x04002C89 RID: 11401
		private int randomEventIndex;

		// Token: 0x04002C8A RID: 11402
		private int lastEventIndex = -1;
	}
}
