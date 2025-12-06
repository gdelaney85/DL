using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000868 RID: 2152
	[Tooltip("Interpolates between 2 Vector2 values over a specified Time.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class Vector2Interpolate : FsmStateAction
	{
		// Token: 0x06003E00 RID: 15872 RVA: 0x00106B58 File Offset: 0x00104D58
		public override void Reset()
		{
			this.mode = InterpolationType.Linear;
			this.fromVector = new FsmVector2
			{
				UseVariable = true
			};
			this.toVector = new FsmVector2
			{
				UseVariable = true
			};
			this.time = 1f;
			this.storeResult = null;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003E01 RID: 15873 RVA: 0x00106BBC File Offset: 0x00104DBC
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

		// Token: 0x06003E02 RID: 15874 RVA: 0x00106C0C File Offset: 0x00104E0C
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
			this.storeResult.Value = Vector2.Lerp(this.fromVector.Value, this.toVector.Value, num);
			if (num > 1f)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x04002FAD RID: 12205
		[Tooltip("The interpolation type")]
		public InterpolationType mode;

		// Token: 0x04002FAE RID: 12206
		[RequiredField]
		[Tooltip("The vector to interpolate from")]
		public FsmVector2 fromVector;

		// Token: 0x04002FAF RID: 12207
		[RequiredField]
		[Tooltip("The vector to interpolate to")]
		public FsmVector2 toVector;

		// Token: 0x04002FB0 RID: 12208
		[RequiredField]
		[Tooltip("the interpolate time")]
		public FsmFloat time;

		// Token: 0x04002FB1 RID: 12209
		[Tooltip("the interpolated result")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector2 storeResult;

		// Token: 0x04002FB2 RID: 12210
		[Tooltip("This event is fired when the interpolation is done.")]
		public FsmEvent finishEvent;

		// Token: 0x04002FB3 RID: 12211
		[Tooltip("Ignore TimeScale")]
		public bool realTime;

		// Token: 0x04002FB4 RID: 12212
		private float startTime;

		// Token: 0x04002FB5 RID: 12213
		private float currentTime;
	}
}
