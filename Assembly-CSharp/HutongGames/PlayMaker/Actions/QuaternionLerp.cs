using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B2 RID: 1970
	[Tooltip("Interpolates between from and to by t and normalizes the result afterwards.")]
	[ActionCategory(ActionCategory.Quaternion)]
	public class QuaternionLerp : QuaternionBaseAction
	{
		// Token: 0x06003ACF RID: 15055 RVA: 0x000FBC38 File Offset: 0x000F9E38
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
			this.amount = 0.5f;
			this.storeResult = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x000FBC94 File Offset: 0x000F9E94
		public override void OnEnter()
		{
			this.DoQuatLerp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x000FBCB0 File Offset: 0x000F9EB0
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatLerp();
			}
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x000FBCC4 File Offset: 0x000F9EC4
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatLerp();
			}
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x000FBCD8 File Offset: 0x000F9ED8
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatLerp();
			}
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x000FBCEC File Offset: 0x000F9EEC
		private void DoQuatLerp()
		{
			this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
		}

		// Token: 0x04002C73 RID: 11379
		[Tooltip("From Quaternion.")]
		[RequiredField]
		public FsmQuaternion fromQuaternion;

		// Token: 0x04002C74 RID: 11380
		[RequiredField]
		[Tooltip("To Quaternion.")]
		public FsmQuaternion toQuaternion;

		// Token: 0x04002C75 RID: 11381
		[RequiredField]
		[Tooltip("Interpolate between fromQuaternion and toQuaternion by this amount. Value is clamped to 0-1 range. 0 = fromQuaternion; 1 = toQuaternion; 0.5 = half way between.")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat amount;

		// Token: 0x04002C76 RID: 11382
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in this quaternion variable.")]
		[RequiredField]
		public FsmQuaternion storeResult;
	}
}
