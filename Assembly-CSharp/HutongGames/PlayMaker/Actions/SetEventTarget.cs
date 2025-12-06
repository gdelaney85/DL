using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EB RID: 2027
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sets the target FSM for all subsequent events sent by this state. The default 'Self' sends events to this FSM.")]
	public class SetEventTarget : FsmStateAction
	{
		// Token: 0x06003BDD RID: 15325 RVA: 0x000FF878 File Offset: 0x000FDA78
		public override void Reset()
		{
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x000FF87C File Offset: 0x000FDA7C
		public override void OnEnter()
		{
			base.Fsm.EventTarget = this.eventTarget;
			base.Finish();
		}

		// Token: 0x04002D79 RID: 11641
		public FsmEventTarget eventTarget;
	}
}
