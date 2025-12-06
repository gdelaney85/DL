using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E3 RID: 2019
	[Tooltip("Sets the value of a Bool Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class SetBoolValue : FsmStateAction
	{
		// Token: 0x06003BB8 RID: 15288 RVA: 0x000FF1EC File Offset: 0x000FD3EC
		public override void Reset()
		{
			this.boolVariable = null;
			this.boolValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x000FF204 File Offset: 0x000FD404
		public override void OnEnter()
		{
			this.boolVariable.Value = this.boolValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x000FF230 File Offset: 0x000FD430
		public override void OnUpdate()
		{
			this.boolVariable.Value = this.boolValue.Value;
		}

		// Token: 0x04002D53 RID: 11603
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x04002D54 RID: 11604
		[RequiredField]
		public FsmBool boolValue;

		// Token: 0x04002D55 RID: 11605
		public bool everyFrame;
	}
}
