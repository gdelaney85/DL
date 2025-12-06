using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000841 RID: 2113
	[Tooltip("Compares 2 Strings and sends Events based on the result.")]
	[ActionCategory(ActionCategory.Logic)]
	public class StringCompare : FsmStateAction
	{
		// Token: 0x06003D56 RID: 15702 RVA: 0x0010484C File Offset: 0x00102A4C
		public override void Reset()
		{
			this.stringVariable = null;
			this.compareTo = string.Empty;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x00104884 File Offset: 0x00102A84
		public override void OnEnter()
		{
			this.DoStringCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x001048A0 File Offset: 0x00102AA0
		public override void OnUpdate()
		{
			this.DoStringCompare();
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x001048A8 File Offset: 0x00102AA8
		private void DoStringCompare()
		{
			if (this.stringVariable == null || this.compareTo == null)
			{
				return;
			}
			bool flag = this.stringVariable.Value == this.compareTo.Value;
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			if (flag && this.equalEvent != null)
			{
				base.Fsm.Event(this.equalEvent);
				return;
			}
			if (!flag && this.notEqualEvent != null)
			{
				base.Fsm.Event(this.notEqualEvent);
			}
		}

		// Token: 0x04002EF6 RID: 12022
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002EF7 RID: 12023
		public FsmString compareTo;

		// Token: 0x04002EF8 RID: 12024
		public FsmEvent equalEvent;

		// Token: 0x04002EF9 RID: 12025
		public FsmEvent notEqualEvent;

		// Token: 0x04002EFA RID: 12026
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the true/false result in a bool variable.")]
		public FsmBool storeResult;

		// Token: 0x04002EFB RID: 12027
		[Tooltip("Repeat every frame. Useful if any of the strings are changing over time.")]
		public bool everyFrame;
	}
}
