using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000637 RID: 1591
	[Tooltip("Tests if all the given Bool Variables are True.")]
	[ActionCategory(ActionCategory.Logic)]
	public class BoolAllTrue : FsmStateAction
	{
		// Token: 0x06003498 RID: 13464 RVA: 0x000E5C70 File Offset: 0x000E3E70
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000E5C90 File Offset: 0x000E3E90
		public override void OnEnter()
		{
			this.DoAllTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000E5CAC File Offset: 0x000E3EAC
		public override void OnUpdate()
		{
			this.DoAllTrue();
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x000E5CB4 File Offset: 0x000E3EB4
		private void DoAllTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (!this.boolVariables[i].Value)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = flag;
		}

		// Token: 0x0400259A RID: 9626
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Bool variables to check.")]
		public FsmBool[] boolVariables;

		// Token: 0x0400259B RID: 9627
		[Tooltip("Event to send if all the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x0400259C RID: 9628
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Bool variable.")]
		public FsmBool storeResult;

		// Token: 0x0400259D RID: 9629
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
