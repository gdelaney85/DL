using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086F RID: 2159
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Performs most possible operations on 2 Vector2: Dot product, Distance, Angle, Add, Subtract, Multiply, Divide, Min, Max")]
	public class Vector2Operator : FsmStateAction
	{
		// Token: 0x06003E1D RID: 15901 RVA: 0x00107144 File Offset: 0x00105344
		public override void Reset()
		{
			this.vector1 = null;
			this.vector2 = null;
			this.operation = Vector2Operator.Vector2Operation.Add;
			this.storeVector2Result = null;
			this.storeFloatResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x0010717C File Offset: 0x0010537C
		public override void OnEnter()
		{
			this.DoVector2Operator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x00107198 File Offset: 0x00105398
		public override void OnUpdate()
		{
			this.DoVector2Operator();
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x001071A0 File Offset: 0x001053A0
		private void DoVector2Operator()
		{
			Vector2 value = this.vector1.Value;
			Vector2 value2 = this.vector2.Value;
			switch (this.operation)
			{
			case Vector2Operator.Vector2Operation.DotProduct:
				this.storeFloatResult.Value = Vector2.Dot(value, value2);
				break;
			case Vector2Operator.Vector2Operation.Distance:
				this.storeFloatResult.Value = Vector2.Distance(value, value2);
				break;
			case Vector2Operator.Vector2Operation.Angle:
				this.storeFloatResult.Value = Vector2.Angle(value, value2);
				break;
			case Vector2Operator.Vector2Operation.Add:
				this.storeVector2Result.Value = value + value2;
				break;
			case Vector2Operator.Vector2Operation.Subtract:
				this.storeVector2Result.Value = value - value2;
				break;
			case Vector2Operator.Vector2Operation.Multiply:
			{
				Vector2 zero = Vector2.zero;
				zero.x = value.x * value2.x;
				zero.y = value.y * value2.y;
				this.storeVector2Result.Value = zero;
				break;
			}
			case Vector2Operator.Vector2Operation.Divide:
			{
				Vector2 zero2 = Vector2.zero;
				zero2.x = value.x / value2.x;
				zero2.y = value.y / value2.y;
				this.storeVector2Result.Value = zero2;
				break;
			}
			case Vector2Operator.Vector2Operation.Min:
				this.storeVector2Result.Value = Vector2.Min(value, value2);
				break;
			case Vector2Operator.Vector2Operation.Max:
				this.storeVector2Result.Value = Vector2.Max(value, value2);
				break;
			}
		}

		// Token: 0x04002FCA RID: 12234
		[RequiredField]
		[Tooltip("The first vector")]
		public FsmVector2 vector1;

		// Token: 0x04002FCB RID: 12235
		[RequiredField]
		[Tooltip("The second vector")]
		public FsmVector2 vector2;

		// Token: 0x04002FCC RID: 12236
		[Tooltip("The operation")]
		public Vector2Operator.Vector2Operation operation = Vector2Operator.Vector2Operation.Add;

		// Token: 0x04002FCD RID: 12237
		[Tooltip("The Vector2 result when it applies.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 storeVector2Result;

		// Token: 0x04002FCE RID: 12238
		[Tooltip("The float result when it applies")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeFloatResult;

		// Token: 0x04002FCF RID: 12239
		[Tooltip("Repeat every frame")]
		public bool everyFrame;

		// Token: 0x02000870 RID: 2160
		public enum Vector2Operation
		{
			// Token: 0x04002FD1 RID: 12241
			DotProduct,
			// Token: 0x04002FD2 RID: 12242
			Distance,
			// Token: 0x04002FD3 RID: 12243
			Angle,
			// Token: 0x04002FD4 RID: 12244
			Add,
			// Token: 0x04002FD5 RID: 12245
			Subtract,
			// Token: 0x04002FD6 RID: 12246
			Multiply,
			// Token: 0x04002FD7 RID: 12247
			Divide,
			// Token: 0x04002FD8 RID: 12248
			Min,
			// Token: 0x04002FD9 RID: 12249
			Max
		}
	}
}
