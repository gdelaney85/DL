using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071B RID: 1819
	[Tooltip("Gets info on a touch event.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetTouchInfo : FsmStateAction
	{
		// Token: 0x06003837 RID: 14391 RVA: 0x000F1DCC File Offset: 0x000EFFCC
		public override void Reset()
		{
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.normalize = true;
			this.storePosition = null;
			this.storeDeltaPosition = null;
			this.storeDeltaTime = null;
			this.storeTapCount = null;
			this.everyFrame = true;
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000F1E1C File Offset: 0x000F001C
		public override void OnEnter()
		{
			this.screenWidth = (float)Screen.width;
			this.screenHeight = (float)Screen.height;
			this.DoGetTouchInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000F1E50 File Offset: 0x000F0050
		public override void OnUpdate()
		{
			this.DoGetTouchInfo();
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000F1E58 File Offset: 0x000F0058
		private void DoGetTouchInfo()
		{
			if (Input.touchCount > 0)
			{
				foreach (Touch touch in Input.touches)
				{
					if (this.fingerId.IsNone || touch.fingerId == this.fingerId.Value)
					{
						float num = this.normalize.Value ? (touch.position.x / this.screenWidth) : touch.position.x;
						float num2 = this.normalize.Value ? (touch.position.y / this.screenHeight) : touch.position.y;
						if (!this.storePosition.IsNone)
						{
							this.storePosition.Value = new Vector3(num, num2, 0f);
						}
						this.storeX.Value = num;
						this.storeY.Value = num2;
						float num3 = this.normalize.Value ? (touch.deltaPosition.x / this.screenWidth) : touch.deltaPosition.x;
						float num4 = this.normalize.Value ? (touch.deltaPosition.y / this.screenHeight) : touch.deltaPosition.y;
						if (!this.storeDeltaPosition.IsNone)
						{
							this.storeDeltaPosition.Value = new Vector3(num3, num4, 0f);
						}
						this.storeDeltaX.Value = num3;
						this.storeDeltaY.Value = num4;
						this.storeDeltaTime.Value = touch.deltaTime;
						this.storeTapCount.Value = touch.tapCount;
					}
				}
			}
		}

		// Token: 0x04002974 RID: 10612
		[Tooltip("Filter by a Finger ID. You can store a Finger ID in other Touch actions, e.g., Touch Event.")]
		public FsmInt fingerId;

		// Token: 0x04002975 RID: 10613
		[Tooltip("If true, all screen coordinates are returned normalized (0-1), otherwise in pixels.")]
		public FsmBool normalize;

		// Token: 0x04002976 RID: 10614
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePosition;

		// Token: 0x04002977 RID: 10615
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002978 RID: 10616
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002979 RID: 10617
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeDeltaPosition;

		// Token: 0x0400297A RID: 10618
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaX;

		// Token: 0x0400297B RID: 10619
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaY;

		// Token: 0x0400297C RID: 10620
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaTime;

		// Token: 0x0400297D RID: 10621
		[UIHint(UIHint.Variable)]
		public FsmInt storeTapCount;

		// Token: 0x0400297E RID: 10622
		public bool everyFrame = true;

		// Token: 0x0400297F RID: 10623
		private float screenWidth;

		// Token: 0x04002980 RID: 10624
		private float screenHeight;
	}
}
