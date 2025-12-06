using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000723 RID: 1827
	[Tooltip("Immediately return to the previously active state.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GotoPreviousState : FsmStateAction
	{
		// Token: 0x0600385D RID: 14429 RVA: 0x000F2590 File Offset: 0x000F0790
		public override void Reset()
		{
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x000F2594 File Offset: 0x000F0794
		public override void OnEnter()
		{
			if (base.Fsm.PreviousActiveState != null)
			{
				this.Log("Goto Previous State: " + base.Fsm.PreviousActiveState.Name);
				base.Fsm.GotoPreviousState();
			}
			base.Finish();
		}
	}
}
