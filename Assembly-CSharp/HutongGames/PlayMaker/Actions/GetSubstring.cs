using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000714 RID: 1812
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets a sub-string from a String Variable.")]
	public class GetSubstring : FsmStateAction
	{
		// Token: 0x0600381C RID: 14364 RVA: 0x000F19E0 File Offset: 0x000EFBE0
		public override void Reset()
		{
			this.stringVariable = null;
			this.startIndex = 0;
			this.length = 1;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000F1A10 File Offset: 0x000EFC10
		public override void OnEnter()
		{
			this.DoGetSubstring();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000F1A2C File Offset: 0x000EFC2C
		public override void OnUpdate()
		{
			this.DoGetSubstring();
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000F1A34 File Offset: 0x000EFC34
		private void DoGetSubstring()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Substring(this.startIndex.Value, this.length.Value);
		}

		// Token: 0x04002959 RID: 10585
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400295A RID: 10586
		[RequiredField]
		public FsmInt startIndex;

		// Token: 0x0400295B RID: 10587
		[RequiredField]
		public FsmInt length;

		// Token: 0x0400295C RID: 10588
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x0400295D RID: 10589
		public bool everyFrame;
	}
}
