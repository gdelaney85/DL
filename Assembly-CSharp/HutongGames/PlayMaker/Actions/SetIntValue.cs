using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080E RID: 2062
	[Tooltip("Sets the value of an Integer Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class SetIntValue : FsmStateAction
	{
		// Token: 0x06003C79 RID: 15481 RVA: 0x00101654 File Offset: 0x000FF854
		public override void Reset()
		{
			this.intVariable = null;
			this.intValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x0010166C File Offset: 0x000FF86C
		public override void OnEnter()
		{
			this.intVariable.Value = this.intValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x00101698 File Offset: 0x000FF898
		public override void OnUpdate()
		{
			this.intVariable.Value = this.intValue.Value;
		}

		// Token: 0x04002E23 RID: 11811
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt intVariable;

		// Token: 0x04002E24 RID: 11812
		[RequiredField]
		public FsmInt intValue;

		// Token: 0x04002E25 RID: 11813
		public bool everyFrame;
	}
}
