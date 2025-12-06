using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200067F RID: 1663
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Compares 2 Enum values and sends Events based on the result.")]
	public class EnumCompare : FsmStateAction
	{
		// Token: 0x060035C4 RID: 13764 RVA: 0x000E9F14 File Offset: 0x000E8114
		public override void Reset()
		{
			this.enumVariable = null;
			this.compareTo = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x000E9F4C File Offset: 0x000E814C
		public override void OnEnter()
		{
			this.DoEnumCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x000E9F68 File Offset: 0x000E8168
		public override void OnUpdate()
		{
			this.DoEnumCompare();
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x000E9F70 File Offset: 0x000E8170
		private void DoEnumCompare()
		{
			if (this.enumVariable == null || this.compareTo == null)
			{
				return;
			}
			bool flag = object.Equals(this.enumVariable.Value, this.compareTo.Value);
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

		// Token: 0x040026BE RID: 9918
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmEnum enumVariable;

		// Token: 0x040026BF RID: 9919
		[MatchFieldType("enumVariable")]
		public FsmEnum compareTo;

		// Token: 0x040026C0 RID: 9920
		public FsmEvent equalEvent;

		// Token: 0x040026C1 RID: 9921
		public FsmEvent notEqualEvent;

		// Token: 0x040026C2 RID: 9922
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the true/false result in a bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040026C3 RID: 9923
		[Tooltip("Repeat every frame. Useful if the enum is changing over time.")]
		public bool everyFrame;
	}
}
