using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000840 RID: 2112
	[Tooltip("Tests if the value of a string variable has changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	[ActionCategory(ActionCategory.Logic)]
	public class StringChanged : FsmStateAction
	{
		// Token: 0x06003D52 RID: 15698 RVA: 0x001047AC File Offset: 0x001029AC
		public override void Reset()
		{
			this.stringVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x001047C4 File Offset: 0x001029C4
		public override void OnEnter()
		{
			if (this.stringVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.stringVariable.Value;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x001047FC File Offset: 0x001029FC
		public override void OnUpdate()
		{
			if (this.stringVariable.Value != this.previousValue)
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x04002EF2 RID: 12018
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002EF3 RID: 12019
		public FsmEvent changedEvent;

		// Token: 0x04002EF4 RID: 12020
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002EF5 RID: 12021
		private string previousValue;
	}
}
