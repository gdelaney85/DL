using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072B RID: 1835
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Performs math operation on 2 Integers: Add, Subtract, Multiply, Divide, Min, Max.")]
	public class IntOperator : FsmStateAction
	{
		// Token: 0x0600387F RID: 14463 RVA: 0x000F2AF0 File Offset: 0x000F0CF0
		public override void Reset()
		{
			this.integer1 = null;
			this.integer2 = null;
			this.operation = IntOperator.Operation.Add;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x000F2B18 File Offset: 0x000F0D18
		public override void OnEnter()
		{
			this.DoIntOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x000F2B34 File Offset: 0x000F0D34
		public override void OnUpdate()
		{
			this.DoIntOperator();
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x000F2B3C File Offset: 0x000F0D3C
		private void DoIntOperator()
		{
			int value = this.integer1.Value;
			int value2 = this.integer2.Value;
			switch (this.operation)
			{
			case IntOperator.Operation.Add:
				this.storeResult.Value = value + value2;
				break;
			case IntOperator.Operation.Subtract:
				this.storeResult.Value = value - value2;
				break;
			case IntOperator.Operation.Multiply:
				this.storeResult.Value = value * value2;
				break;
			case IntOperator.Operation.Divide:
				this.storeResult.Value = value / value2;
				break;
			case IntOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(value, value2);
				break;
			case IntOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(value, value2);
				break;
			}
		}

		// Token: 0x040029B7 RID: 10679
		[RequiredField]
		public FsmInt integer1;

		// Token: 0x040029B8 RID: 10680
		[RequiredField]
		public FsmInt integer2;

		// Token: 0x040029B9 RID: 10681
		public IntOperator.Operation operation;

		// Token: 0x040029BA RID: 10682
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;

		// Token: 0x040029BB RID: 10683
		public bool everyFrame;

		// Token: 0x0200072C RID: 1836
		public enum Operation
		{
			// Token: 0x040029BD RID: 10685
			Add,
			// Token: 0x040029BE RID: 10686
			Subtract,
			// Token: 0x040029BF RID: 10687
			Multiply,
			// Token: 0x040029C0 RID: 10688
			Divide,
			// Token: 0x040029C1 RID: 10689
			Min,
			// Token: 0x040029C2 RID: 10690
			Max
		}
	}
}
