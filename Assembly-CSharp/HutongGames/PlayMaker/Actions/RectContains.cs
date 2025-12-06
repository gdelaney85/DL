using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BE RID: 1982
	[Tooltip("Tests if a point is inside a rectangle.")]
	[ActionCategory(ActionCategory.Rect)]
	public class RectContains : FsmStateAction
	{
		// Token: 0x06003B0E RID: 15118 RVA: 0x000FCC44 File Offset: 0x000FAE44
		public override void Reset()
		{
			this.rectangle = new FsmRect
			{
				UseVariable = true
			};
			this.point = new FsmVector3
			{
				UseVariable = true
			};
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x000FCCC0 File Offset: 0x000FAEC0
		public override void OnEnter()
		{
			this.DoRectContains();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x000FCCDC File Offset: 0x000FAEDC
		public override void OnUpdate()
		{
			this.DoRectContains();
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x000FCCE4 File Offset: 0x000FAEE4
		private void DoRectContains()
		{
			if (this.rectangle.IsNone)
			{
				return;
			}
			Vector3 value = this.point.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			bool flag = this.rectangle.Value.Contains(value);
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002CBC RID: 11452
		[RequiredField]
		[Tooltip("Rectangle to test.")]
		public FsmRect rectangle;

		// Token: 0x04002CBD RID: 11453
		[Tooltip("Point to test.")]
		public FsmVector3 point;

		// Token: 0x04002CBE RID: 11454
		[Tooltip("Specify/override X value.")]
		public FsmFloat x;

		// Token: 0x04002CBF RID: 11455
		[Tooltip("Specify/override Y value.")]
		public FsmFloat y;

		// Token: 0x04002CC0 RID: 11456
		[Tooltip("Event to send if the Point is inside the Rectangle.")]
		public FsmEvent trueEvent;

		// Token: 0x04002CC1 RID: 11457
		[Tooltip("Event to send if the Point is outside the Rectangle.")]
		public FsmEvent falseEvent;

		// Token: 0x04002CC2 RID: 11458
		[Tooltip("Store the result in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002CC3 RID: 11459
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
