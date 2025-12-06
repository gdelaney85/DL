using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D2 RID: 2002
	[Tooltip("Sends an Event after an optional delay. NOTE: To send events between FSMs they must be marked as Global in the Events Browser.")]
	[ActionTarget(typeof(GameObject), "eventTarget", false)]
	[ActionTarget(typeof(PlayMakerFSM), "eventTarget", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SendEvent : FsmStateAction
	{
		// Token: 0x06003B73 RID: 15219 RVA: 0x000FE244 File Offset: 0x000FC444
		public override void Reset()
		{
			this.eventTarget = null;
			this.sendEvent = null;
			this.delay = null;
			this.everyFrame = false;
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x000FE264 File Offset: 0x000FC464
		public override void OnEnter()
		{
			if (this.delay.Value < 0.001f)
			{
				base.Fsm.Event(this.eventTarget, this.sendEvent);
				if (!this.everyFrame)
				{
					base.Finish();
				}
			}
			else
			{
				this.delayedEvent = base.Fsm.DelayedEvent(this.eventTarget, this.sendEvent, this.delay.Value);
			}
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x000FE2DC File Offset: 0x000FC4DC
		public override void OnUpdate()
		{
			if (!this.everyFrame)
			{
				if (DelayedEvent.WasSent(this.delayedEvent))
				{
					base.Finish();
				}
			}
			else
			{
				base.Fsm.Event(this.eventTarget, this.sendEvent);
			}
		}

		// Token: 0x04002D14 RID: 11540
		[Tooltip("Where to send the event.")]
		public FsmEventTarget eventTarget;

		// Token: 0x04002D15 RID: 11541
		[RequiredField]
		[Tooltip("The event to send. NOTE: Events must be marked Global to send between FSMs.")]
		public FsmEvent sendEvent;

		// Token: 0x04002D16 RID: 11542
		[HasFloatSlider(0f, 10f)]
		[Tooltip("Optional delay in seconds.")]
		public FsmFloat delay;

		// Token: 0x04002D17 RID: 11543
		[Tooltip("Repeat every frame. Rarely needed, but can be useful when sending events to other FSMs.")]
		public bool everyFrame;

		// Token: 0x04002D18 RID: 11544
		private DelayedEvent delayedEvent;
	}
}
