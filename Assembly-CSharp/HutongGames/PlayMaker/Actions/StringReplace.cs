using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000843 RID: 2115
	[Tooltip("Replace a substring with a new String.")]
	[ActionCategory(ActionCategory.String)]
	public class StringReplace : FsmStateAction
	{
		// Token: 0x06003D60 RID: 15712 RVA: 0x00104A58 File Offset: 0x00102C58
		public override void Reset()
		{
			this.stringVariable = null;
			this.replace = string.Empty;
			this.with = string.Empty;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x00104A90 File Offset: 0x00102C90
		public override void OnEnter()
		{
			this.DoReplace();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x00104AAC File Offset: 0x00102CAC
		public override void OnUpdate()
		{
			this.DoReplace();
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x00104AB4 File Offset: 0x00102CB4
		private void DoReplace()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.stringVariable.Value.Replace(this.replace.Value, this.with.Value);
		}

		// Token: 0x04002F02 RID: 12034
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002F03 RID: 12035
		public FsmString replace;

		// Token: 0x04002F04 RID: 12036
		public FsmString with;

		// Token: 0x04002F05 RID: 12037
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x04002F06 RID: 12038
		public bool everyFrame;
	}
}
