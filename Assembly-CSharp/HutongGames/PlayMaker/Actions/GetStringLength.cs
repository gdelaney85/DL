using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000712 RID: 1810
	[Tooltip("Gets the Length of a String.")]
	[ActionCategory(ActionCategory.String)]
	public class GetStringLength : FsmStateAction
	{
		// Token: 0x06003812 RID: 14354 RVA: 0x000F18A4 File Offset: 0x000EFAA4
		public override void Reset()
		{
			this.stringVariable = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000F18BC File Offset: 0x000EFABC
		public override void OnEnter()
		{
			this.DoGetStringLength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000F18D8 File Offset: 0x000EFAD8
		public override void OnUpdate()
		{
			this.DoGetStringLength();
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x000F18E0 File Offset: 0x000EFAE0
		private void DoGetStringLength()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Length;
		}

		// Token: 0x04002952 RID: 10578
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002953 RID: 10579
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;

		// Token: 0x04002954 RID: 10580
		public bool everyFrame;
	}
}
