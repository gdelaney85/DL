using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AA RID: 1962
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Get the quaternion from a quaternion multiplied by a quaternion.")]
	public class GetQuaternionMultipliedByQuaternion : QuaternionBaseAction
	{
		// Token: 0x06003AA3 RID: 15011 RVA: 0x000FB770 File Offset: 0x000F9970
		public override void Reset()
		{
			this.quaternionA = null;
			this.quaternionB = null;
			this.result = null;
			this.everyFrame = false;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x000FB798 File Offset: 0x000F9998
		public override void OnEnter()
		{
			this.DoQuatMult();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x000FB7B4 File Offset: 0x000F99B4
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x000FB7C8 File Offset: 0x000F99C8
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AA7 RID: 15015 RVA: 0x000FB7DC File Offset: 0x000F99DC
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x000FB7F0 File Offset: 0x000F99F0
		private void DoQuatMult()
		{
			this.result.Value = this.quaternionA.Value * this.quaternionB.Value;
		}

		// Token: 0x04002C5B RID: 11355
		[RequiredField]
		[Tooltip("The first quaternion to multiply")]
		public FsmQuaternion quaternionA;

		// Token: 0x04002C5C RID: 11356
		[Tooltip("The second quaternion to multiply")]
		[RequiredField]
		public FsmQuaternion quaternionB;

		// Token: 0x04002C5D RID: 11357
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The resulting quaternion")]
		public FsmQuaternion result;
	}
}
