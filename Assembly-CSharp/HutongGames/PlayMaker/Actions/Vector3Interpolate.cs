using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000878 RID: 2168
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Interpolates between 2 Vector3 values over a specified Time.")]
	public class Vector3Interpolate : FsmStateAction
	{
		// Token: 0x06003E41 RID: 15937 RVA: 0x001079E4 File Offset: 0x00105BE4
		public override void Reset()
		{
			this.mode = InterpolationType.Linear;
			this.fromVector = new FsmVector3
			{
				UseVariable = true
			};
			this.toVector = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
			this.storeResult = null;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x00107A48 File Offset: 0x00105C48
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			if (this.storeResult == null)
			{
				base.Finish();
			}
			else
			{
				this.storeResult.Value = this.fromVector.Value;
			}
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x00107A98 File Offset: 0x00105C98
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.currentTime = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.currentTime += Time.deltaTime;
			}
			float num = this.currentTime / this.time.Value;
			InterpolationType interpolationType = this.mode;
			if (interpolationType != InterpolationType.Linear)
			{
				if (interpolationType == InterpolationType.EaseInOut)
				{
					num = Mathf.SmoothStep(0f, 1f, num);
				}
			}
			this.storeResult.Value = Vector3.Lerp(this.fromVector.Value, this.toVector.Value, num);
			if (num >= 1f)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x04002FF4 RID: 12276
		public InterpolationType mode;

		// Token: 0x04002FF5 RID: 12277
		[RequiredField]
		public FsmVector3 fromVector;

		// Token: 0x04002FF6 RID: 12278
		[RequiredField]
		public FsmVector3 toVector;

		// Token: 0x04002FF7 RID: 12279
		[RequiredField]
		public FsmFloat time;

		// Token: 0x04002FF8 RID: 12280
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x04002FF9 RID: 12281
		public FsmEvent finishEvent;

		// Token: 0x04002FFA RID: 12282
		[Tooltip("Ignore TimeScale")]
		public bool realTime;

		// Token: 0x04002FFB RID: 12283
		private float startTime;

		// Token: 0x04002FFC RID: 12284
		private float currentTime;
	}
}
