using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AC RID: 1964
	[Tooltip("Creates a rotation which rotates angle degrees around axis.")]
	[ActionCategory(ActionCategory.Quaternion)]
	public class QuaternionAngleAxis : QuaternionBaseAction
	{
		// Token: 0x06003AB1 RID: 15025 RVA: 0x000FB8E8 File Offset: 0x000F9AE8
		public override void Reset()
		{
			this.angle = null;
			this.axis = null;
			this.result = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x000FB910 File Offset: 0x000F9B10
		public override void OnEnter()
		{
			this.DoQuatAngleAxis();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000FB92C File Offset: 0x000F9B2C
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatAngleAxis();
			}
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x000FB940 File Offset: 0x000F9B40
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatAngleAxis();
			}
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x000FB954 File Offset: 0x000F9B54
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatAngleAxis();
			}
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x000FB968 File Offset: 0x000F9B68
		private void DoQuatAngleAxis()
		{
			this.result.Value = Quaternion.AngleAxis(this.angle.Value, this.axis.Value);
		}

		// Token: 0x04002C61 RID: 11361
		[RequiredField]
		[Tooltip("The angle.")]
		public FsmFloat angle;

		// Token: 0x04002C62 RID: 11362
		[Tooltip("The rotation axis.")]
		[RequiredField]
		public FsmVector3 axis;

		// Token: 0x04002C63 RID: 11363
		[Tooltip("Store the rotation of this quaternion variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmQuaternion result;
	}
}
