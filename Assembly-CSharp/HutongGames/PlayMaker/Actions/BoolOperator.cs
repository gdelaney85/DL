using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200063C RID: 1596
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Performs boolean operations on 2 Bool Variables.")]
	public class BoolOperator : FsmStateAction
	{
		// Token: 0x060034AE RID: 13486 RVA: 0x000E5F88 File Offset: 0x000E4188
		public override void Reset()
		{
			this.bool1 = false;
			this.bool2 = false;
			this.operation = BoolOperator.Operation.AND;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x000E5FB8 File Offset: 0x000E41B8
		public override void OnEnter()
		{
			this.DoBoolOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000E5FD4 File Offset: 0x000E41D4
		public override void OnUpdate()
		{
			this.DoBoolOperator();
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000E5FDC File Offset: 0x000E41DC
		private void DoBoolOperator()
		{
			bool value = this.bool1.Value;
			bool value2 = this.bool2.Value;
			switch (this.operation)
			{
			case BoolOperator.Operation.AND:
				this.storeResult.Value = (value && value2);
				break;
			case BoolOperator.Operation.NAND:
				this.storeResult.Value = (!value || !value2);
				break;
			case BoolOperator.Operation.OR:
				this.storeResult.Value = (value || value2);
				break;
			case BoolOperator.Operation.XOR:
				this.storeResult.Value = (value ^ value2);
				break;
			}
		}

		// Token: 0x040025AB RID: 9643
		[Tooltip("The first Bool variable.")]
		[RequiredField]
		public FsmBool bool1;

		// Token: 0x040025AC RID: 9644
		[RequiredField]
		[Tooltip("The second Bool variable.")]
		public FsmBool bool2;

		// Token: 0x040025AD RID: 9645
		[Tooltip("Boolean Operation.")]
		public BoolOperator.Operation operation;

		// Token: 0x040025AE RID: 9646
		[Tooltip("Store the result in a Bool Variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool storeResult;

		// Token: 0x040025AF RID: 9647
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x0200063D RID: 1597
		public enum Operation
		{
			// Token: 0x040025B1 RID: 9649
			AND,
			// Token: 0x040025B2 RID: 9650
			NAND,
			// Token: 0x040025B3 RID: 9651
			OR,
			// Token: 0x040025B4 RID: 9652
			XOR
		}
	}
}
