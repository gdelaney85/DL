using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080D RID: 2061
	[Tooltip("Sets the value of an integer variable using a float value.")]
	[ActionCategory(ActionCategory.Math)]
	public class SetIntFromFloat : FsmStateAction
	{
		// Token: 0x06003C75 RID: 15477 RVA: 0x001015E0 File Offset: 0x000FF7E0
		public override void Reset()
		{
			this.intVariable = null;
			this.floatValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x001015F8 File Offset: 0x000FF7F8
		public override void OnEnter()
		{
			this.intVariable.Value = (int)this.floatValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x00101630 File Offset: 0x000FF830
		public override void OnUpdate()
		{
			this.intVariable.Value = (int)this.floatValue.Value;
		}

		// Token: 0x04002E20 RID: 11808
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x04002E21 RID: 11809
		public FsmFloat floatValue;

		// Token: 0x04002E22 RID: 11810
		public bool everyFrame;
	}
}
