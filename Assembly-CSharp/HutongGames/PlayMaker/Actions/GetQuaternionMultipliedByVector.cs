using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AB RID: 1963
	[Tooltip("Get the vector3 from a quaternion multiplied by a vector.")]
	[ActionCategory(ActionCategory.Quaternion)]
	public class GetQuaternionMultipliedByVector : QuaternionBaseAction
	{
		// Token: 0x06003AAA RID: 15018 RVA: 0x000FB82C File Offset: 0x000F9A2C
		public override void Reset()
		{
			this.quaternion = null;
			this.vector3 = null;
			this.result = null;
			this.everyFrame = false;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x000FB854 File Offset: 0x000F9A54
		public override void OnEnter()
		{
			this.DoQuatMult();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x000FB870 File Offset: 0x000F9A70
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x000FB884 File Offset: 0x000F9A84
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x000FB898 File Offset: 0x000F9A98
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatMult();
			}
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x000FB8AC File Offset: 0x000F9AAC
		private void DoQuatMult()
		{
			this.result.Value = this.quaternion.Value * this.vector3.Value;
		}

		// Token: 0x04002C5E RID: 11358
		[RequiredField]
		[Tooltip("The quaternion to multiply")]
		public FsmQuaternion quaternion;

		// Token: 0x04002C5F RID: 11359
		[Tooltip("The vector3 to multiply")]
		[RequiredField]
		public FsmVector3 vector3;

		// Token: 0x04002C60 RID: 11360
		[Tooltip("The resulting vector3")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 result;
	}
}
