using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200068F RID: 1679
	[Tooltip("Multiplies one Float by another.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatMultiply : FsmStateAction
	{
		// Token: 0x0600360F RID: 13839 RVA: 0x000EAD98 File Offset: 0x000E8F98
		public override void Reset()
		{
			this.floatVariable = null;
			this.multiplyBy = null;
			this.everyFrame = false;
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x000EADB0 File Offset: 0x000E8FB0
		public override void OnEnter()
		{
			this.floatVariable.Value *= this.multiplyBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x000EADEC File Offset: 0x000E8FEC
		public override void OnUpdate()
		{
			this.floatVariable.Value *= this.multiplyBy.Value;
		}

		// Token: 0x04002709 RID: 9993
		[Tooltip("The float variable to multiply.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x0400270A RID: 9994
		[Tooltip("Multiply the float variable by this value.")]
		[RequiredField]
		public FsmFloat multiplyBy;

		// Token: 0x0400270B RID: 9995
		[Tooltip("Repeat every frame. Useful if the variables are changing.")]
		public bool everyFrame;
	}
}
