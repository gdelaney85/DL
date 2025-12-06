using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000685 RID: 1669
	[ActionCategory(ActionCategory.StateMachine)]
	[Note("Stop this FSM. If this FSM was launched by a Run FSM action, it will trigger a Finish event in that state.")]
	[Tooltip("Stop this FSM. If this FSM was launched by a Run FSM action, it will trigger a Finish event in that state.")]
	public class FinishFSM : FsmStateAction
	{
		// Token: 0x060035E3 RID: 13795 RVA: 0x000EA5F8 File Offset: 0x000E87F8
		public override void OnEnter()
		{
			base.Fsm.Stop();
		}
	}
}
