using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082D RID: 2093
	[Tooltip("Sets the value of a String Variable.")]
	[ActionCategory(ActionCategory.String)]
	public class SetStringValue : FsmStateAction
	{
		// Token: 0x06003CFF RID: 15615 RVA: 0x00102F28 File Offset: 0x00101128
		public override void Reset()
		{
			this.stringVariable = null;
			this.stringValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x00102F40 File Offset: 0x00101140
		public override void OnEnter()
		{
			this.DoSetStringValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x00102F5C File Offset: 0x0010115C
		public override void OnUpdate()
		{
			this.DoSetStringValue();
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x00102F64 File Offset: 0x00101164
		private void DoSetStringValue()
		{
			if (this.stringVariable == null)
			{
				return;
			}
			if (this.stringValue == null)
			{
				return;
			}
			this.stringVariable.Value = this.stringValue.Value;
		}

		// Token: 0x04002E90 RID: 11920
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002E91 RID: 11921
		[UIHint(UIHint.TextArea)]
		public FsmString stringValue;

		// Token: 0x04002E92 RID: 11922
		public bool everyFrame;
	}
}
