using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000828 RID: 2088
	[ActionCategory(ActionCategory.Rect)]
	[Tooltip("Sets the value of a Rect Variable.")]
	public class SetRectValue : FsmStateAction
	{
		// Token: 0x06003CE6 RID: 15590 RVA: 0x00102A2C File Offset: 0x00100C2C
		public override void Reset()
		{
			this.rectVariable = null;
			this.rectValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x00102A44 File Offset: 0x00100C44
		public override void OnEnter()
		{
			this.rectVariable.Value = this.rectValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x00102A70 File Offset: 0x00100C70
		public override void OnUpdate()
		{
			this.rectVariable.Value = this.rectValue.Value;
		}

		// Token: 0x04002E78 RID: 11896
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmRect rectVariable;

		// Token: 0x04002E79 RID: 11897
		[RequiredField]
		public FsmRect rectValue;

		// Token: 0x04002E7A RID: 11898
		public bool everyFrame;
	}
}
