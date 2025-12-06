using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087E RID: 2174
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Performs most possible operations on 2 Vector3: Dot product, Cross product, Distance, Angle, Project, Reflect, Add, Subtract, Multiply, Divide, Min, Max")]
	public class Vector3Operator : FsmStateAction
	{
		// Token: 0x06003E5A RID: 15962 RVA: 0x00107F60 File Offset: 0x00106160
		public override void Reset()
		{
			this.vector1 = null;
			this.vector2 = null;
			this.operation = Vector3Operator.Vector3Operation.Add;
			this.storeVector3Result = null;
			this.storeFloatResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003E5B RID: 15963 RVA: 0x00107F98 File Offset: 0x00106198
		public override void OnEnter()
		{
			this.DoVector3Operator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E5C RID: 15964 RVA: 0x00107FB4 File Offset: 0x001061B4
		public override void OnUpdate()
		{
			this.DoVector3Operator();
		}

		// Token: 0x06003E5D RID: 15965 RVA: 0x00107FBC File Offset: 0x001061BC
		private void DoVector3Operator()
		{
			Vector3 value = this.vector1.Value;
			Vector3 value2 = this.vector2.Value;
			switch (this.operation)
			{
			case Vector3Operator.Vector3Operation.DotProduct:
				this.storeFloatResult.Value = Vector3.Dot(value, value2);
				break;
			case Vector3Operator.Vector3Operation.CrossProduct:
				this.storeVector3Result.Value = Vector3.Cross(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Distance:
				this.storeFloatResult.Value = Vector3.Distance(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Angle:
				this.storeFloatResult.Value = Vector3.Angle(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Project:
				this.storeVector3Result.Value = Vector3.Project(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Reflect:
				this.storeVector3Result.Value = Vector3.Reflect(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Add:
				this.storeVector3Result.Value = value + value2;
				break;
			case Vector3Operator.Vector3Operation.Subtract:
				this.storeVector3Result.Value = value - value2;
				break;
			case Vector3Operator.Vector3Operation.Multiply:
			{
				Vector3 zero = Vector3.zero;
				zero.x = value.x * value2.x;
				zero.y = value.y * value2.y;
				zero.z = value.z * value2.z;
				this.storeVector3Result.Value = zero;
				break;
			}
			case Vector3Operator.Vector3Operation.Divide:
			{
				Vector3 zero2 = Vector3.zero;
				zero2.x = value.x / value2.x;
				zero2.y = value.y / value2.y;
				zero2.z = value.z / value2.z;
				this.storeVector3Result.Value = zero2;
				break;
			}
			case Vector3Operator.Vector3Operation.Min:
				this.storeVector3Result.Value = Vector3.Min(value, value2);
				break;
			case Vector3Operator.Vector3Operation.Max:
				this.storeVector3Result.Value = Vector3.Max(value, value2);
				break;
			}
		}

		// Token: 0x0400300C RID: 12300
		[RequiredField]
		public FsmVector3 vector1;

		// Token: 0x0400300D RID: 12301
		[RequiredField]
		public FsmVector3 vector2;

		// Token: 0x0400300E RID: 12302
		public Vector3Operator.Vector3Operation operation = Vector3Operator.Vector3Operation.Add;

		// Token: 0x0400300F RID: 12303
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector3Result;

		// Token: 0x04003010 RID: 12304
		[UIHint(UIHint.Variable)]
		public FsmFloat storeFloatResult;

		// Token: 0x04003011 RID: 12305
		public bool everyFrame;

		// Token: 0x0200087F RID: 2175
		public enum Vector3Operation
		{
			// Token: 0x04003013 RID: 12307
			DotProduct,
			// Token: 0x04003014 RID: 12308
			CrossProduct,
			// Token: 0x04003015 RID: 12309
			Distance,
			// Token: 0x04003016 RID: 12310
			Angle,
			// Token: 0x04003017 RID: 12311
			Project,
			// Token: 0x04003018 RID: 12312
			Reflect,
			// Token: 0x04003019 RID: 12313
			Add,
			// Token: 0x0400301A RID: 12314
			Subtract,
			// Token: 0x0400301B RID: 12315
			Multiply,
			// Token: 0x0400301C RID: 12316
			Divide,
			// Token: 0x0400301D RID: 12317
			Min,
			// Token: 0x0400301E RID: 12318
			Max
		}
	}
}
