using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006DB RID: 1755
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets the rotation of the device around its z axis (into the screen). For example when you steer with the iPhone in a driving game.")]
	public class GetDeviceRoll : FsmStateAction
	{
		// Token: 0x06003721 RID: 14113 RVA: 0x000EEC8C File Offset: 0x000ECE8C
		public override void Reset()
		{
			this.baseOrientation = GetDeviceRoll.BaseOrientation.LandscapeLeft;
			this.storeAngle = null;
			this.limitAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.smoothing = 5f;
			this.everyFrame = true;
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000EECD4 File Offset: 0x000ECED4
		public override void OnEnter()
		{
			this.DoGetDeviceRoll();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000EECF0 File Offset: 0x000ECEF0
		public override void OnUpdate()
		{
			this.DoGetDeviceRoll();
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000EECF8 File Offset: 0x000ECEF8
		private void DoGetDeviceRoll()
		{
			float x = Input.acceleration.x;
			float y = Input.acceleration.y;
			float num = 0f;
			switch (this.baseOrientation)
			{
			case GetDeviceRoll.BaseOrientation.Portrait:
				num = -Mathf.Atan2(x, -y);
				break;
			case GetDeviceRoll.BaseOrientation.LandscapeLeft:
				num = Mathf.Atan2(y, -x);
				break;
			case GetDeviceRoll.BaseOrientation.LandscapeRight:
				num = -Mathf.Atan2(y, x);
				break;
			}
			if (!this.limitAngle.IsNone)
			{
				num = Mathf.Clamp(57.29578f * num, -this.limitAngle.Value, this.limitAngle.Value);
			}
			if (this.smoothing.Value > 0f)
			{
				num = Mathf.LerpAngle(this.lastZAngle, num, this.smoothing.Value * Time.deltaTime);
			}
			this.lastZAngle = num;
			this.storeAngle.Value = num;
		}

		// Token: 0x04002849 RID: 10313
		[Tooltip("How the user is expected to hold the device (where angle will be zero).")]
		public GetDeviceRoll.BaseOrientation baseOrientation;

		// Token: 0x0400284A RID: 10314
		[UIHint(UIHint.Variable)]
		public FsmFloat storeAngle;

		// Token: 0x0400284B RID: 10315
		public FsmFloat limitAngle;

		// Token: 0x0400284C RID: 10316
		public FsmFloat smoothing;

		// Token: 0x0400284D RID: 10317
		public bool everyFrame;

		// Token: 0x0400284E RID: 10318
		private float lastZAngle;

		// Token: 0x020006DC RID: 1756
		public enum BaseOrientation
		{
			// Token: 0x04002850 RID: 10320
			Portrait,
			// Token: 0x04002851 RID: 10321
			LandscapeLeft,
			// Token: 0x04002852 RID: 10322
			LandscapeRight
		}
	}
}
