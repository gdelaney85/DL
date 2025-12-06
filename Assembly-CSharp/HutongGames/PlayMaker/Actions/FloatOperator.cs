using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000690 RID: 1680
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Performs math operations on 2 Floats: Add, Subtract, Multiply, Divide, Min, Max.")]
	public class FloatOperator : FsmStateAction
	{
		// Token: 0x06003613 RID: 13843 RVA: 0x000EAE14 File Offset: 0x000E9014
		public override void Reset()
		{
			this.float1 = null;
			this.float2 = null;
			this.operation = FloatOperator.Operation.Add;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x000EAE3C File Offset: 0x000E903C
		public override void OnEnter()
		{
			this.DoFloatOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000EAE58 File Offset: 0x000E9058
		public override void OnUpdate()
		{
			this.DoFloatOperator();
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000EAE60 File Offset: 0x000E9060
		private void DoFloatOperator()
		{
			float value = this.float1.Value;
			float value2 = this.float2.Value;
			switch (this.operation)
			{
			case FloatOperator.Operation.Add:
				this.storeResult.Value = value + value2;
				break;
			case FloatOperator.Operation.Subtract:
				this.storeResult.Value = value - value2;
				break;
			case FloatOperator.Operation.Multiply:
				this.storeResult.Value = value * value2;
				break;
			case FloatOperator.Operation.Divide:
				this.storeResult.Value = value / value2;
				break;
			case FloatOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(value, value2);
				break;
			case FloatOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(value, value2);
				break;
			}
		}

		// Token: 0x0400270C RID: 9996
		[RequiredField]
		[Tooltip("The first float.")]
		public FsmFloat float1;

		// Token: 0x0400270D RID: 9997
		[RequiredField]
		[Tooltip("The second float.")]
		public FsmFloat float2;

		// Token: 0x0400270E RID: 9998
		[Tooltip("The math operation to perform on the floats.")]
		public FloatOperator.Operation operation;

		// Token: 0x0400270F RID: 9999
		[Tooltip("Store the result of the operation in a float variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x04002710 RID: 10000
		[Tooltip("Repeat every frame. Useful if the variables are changing.")]
		public bool everyFrame;

		// Token: 0x02000691 RID: 1681
		public enum Operation
		{
			// Token: 0x04002712 RID: 10002
			Add,
			// Token: 0x04002713 RID: 10003
			Subtract,
			// Token: 0x04002714 RID: 10004
			Multiply,
			// Token: 0x04002715 RID: 10005
			Divide,
			// Token: 0x04002716 RID: 10006
			Min,
			// Token: 0x04002717 RID: 10007
			Max
		}
	}
}
