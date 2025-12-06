using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B6 RID: 1974
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Spherically interpolates between from and to by t.")]
	public class QuaternionSlerp : QuaternionBaseAction
	{
		// Token: 0x06003AEB RID: 15083 RVA: 0x000FC184 File Offset: 0x000FA384
		public override void Reset()
		{
			this.fromQuaternion = new FsmQuaternion
			{
				UseVariable = true
			};
			this.toQuaternion = new FsmQuaternion
			{
				UseVariable = true
			};
			this.amount = 0.1f;
			this.storeResult = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x000FC1E0 File Offset: 0x000FA3E0
		public override void OnEnter()
		{
			this.DoQuatSlerp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x000FC1FC File Offset: 0x000FA3FC
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatSlerp();
			}
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x000FC210 File Offset: 0x000FA410
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatSlerp();
			}
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x000FC224 File Offset: 0x000FA424
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatSlerp();
			}
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x000FC238 File Offset: 0x000FA438
		private void DoQuatSlerp()
		{
			this.storeResult.Value = Quaternion.Slerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
		}

		// Token: 0x04002C81 RID: 11393
		[Tooltip("From Quaternion.")]
		[RequiredField]
		public FsmQuaternion fromQuaternion;

		// Token: 0x04002C82 RID: 11394
		[RequiredField]
		[Tooltip("To Quaternion.")]
		public FsmQuaternion toQuaternion;

		// Token: 0x04002C83 RID: 11395
		[HasFloatSlider(0f, 1f)]
		[RequiredField]
		[Tooltip("Interpolate between fromQuaternion and toQuaternion by this amount. Value is clamped to 0-1 range. 0 = fromQuaternion; 1 = toQuaternion; 0.5 = half way between.")]
		public FsmFloat amount;

		// Token: 0x04002C84 RID: 11396
		[RequiredField]
		[Tooltip("Store the result in this quaternion variable.")]
		[UIHint(UIHint.Variable)]
		public FsmQuaternion storeResult;
	}
}
