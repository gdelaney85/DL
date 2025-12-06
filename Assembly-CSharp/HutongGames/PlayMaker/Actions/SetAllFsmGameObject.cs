using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D9 RID: 2009
	[Tooltip("Set the value of a Game Object Variable in another All FSM. Accept null reference")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetAllFsmGameObject : FsmStateAction
	{
		// Token: 0x06003B8B RID: 15243 RVA: 0x000FEAE0 File Offset: 0x000FCCE0
		public override void Reset()
		{
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x000FEAE4 File Offset: 0x000FCCE4
		public override void OnEnter()
		{
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x000FEAF8 File Offset: 0x000FCCF8
		private void DoSetFsmGameObject()
		{
		}

		// Token: 0x04002D35 RID: 11573
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D36 RID: 11574
		public bool everyFrame;
	}
}
