using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000705 RID: 1797
	[Tooltip("Gets the name of the previously active state and stores it in a String Variable.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetPreviousStateName : FsmStateAction
	{
		// Token: 0x060037DA RID: 14298 RVA: 0x000F0FEC File Offset: 0x000EF1EC
		public override void Reset()
		{
			this.storeName = null;
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000F0FF8 File Offset: 0x000EF1F8
		public override void OnEnter()
		{
			this.storeName.Value = ((base.Fsm.PreviousActiveState != null) ? base.Fsm.PreviousActiveState.Name : null);
			base.Finish();
		}

		// Token: 0x04002925 RID: 10533
		[UIHint(UIHint.Variable)]
		public FsmString storeName;
	}
}
