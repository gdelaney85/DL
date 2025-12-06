using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D4 RID: 2004
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sends an Event to another Fsm after an optional delay. Specify an Fsm Name or use the first Fsm on the object.")]
	[Obsolete("This action is obsolete; use Send Event with Event Target instead.")]
	public class SendEventToFsm : FsmStateAction
	{
		// Token: 0x06003B7B RID: 15227 RVA: 0x000FE430 File Offset: 0x000FC630
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = null;
			this.sendEvent = null;
			this.delay = null;
			this.requireReceiver = false;
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x000FE458 File Offset: 0x000FC658
		public override void OnEnter()
		{
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			PlayMakerFSM gameObjectFsm = ActionHelpers.GetGameObjectFsm(this.go, this.fsmName.Value);
			if (gameObjectFsm == null)
			{
				if (this.requireReceiver)
				{
					this.LogError("GameObject doesn't have FsmComponent: " + this.go.name + " " + this.fsmName.Value);
				}
				return;
			}
			if ((double)this.delay.Value < 0.001)
			{
				gameObjectFsm.Fsm.Event(this.sendEvent.Value);
				base.Finish();
			}
			else
			{
				this.delayedEvent = gameObjectFsm.Fsm.DelayedEvent(FsmEvent.GetFsmEvent(this.sendEvent.Value), this.delay.Value);
			}
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x000FE558 File Offset: 0x000FC758
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x04002D1E RID: 11550
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D1F RID: 11551
		[Tooltip("Optional name of Fsm on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002D20 RID: 11552
		[UIHint(UIHint.FsmEvent)]
		[RequiredField]
		public FsmString sendEvent;

		// Token: 0x04002D21 RID: 11553
		[HasFloatSlider(0f, 10f)]
		public FsmFloat delay;

		// Token: 0x04002D22 RID: 11554
		private bool requireReceiver;

		// Token: 0x04002D23 RID: 11555
		private GameObject go;

		// Token: 0x04002D24 RID: 11556
		private DelayedEvent delayedEvent;
	}
}
