using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000733 RID: 1843
	[ActionCategory(ActionCategory.StateMachine)]
	[Note("Kill all queued delayed events.")]
	[Tooltip("Kill all queued delayed events. Normally delayed events are automatically killed when the active state is exited, but you can override this behaviour in FSM settings. If you choose to keep delayed events you can use this action to kill them when needed.")]
	public class KillDelayedEvents : FsmStateAction
	{
		// Token: 0x060038A2 RID: 14498 RVA: 0x000F312C File Offset: 0x000F132C
		public override void OnEnter()
		{
			base.Fsm.KillDelayedEvents();
			base.Finish();
		}
	}
}
