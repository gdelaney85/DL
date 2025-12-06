using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000845 RID: 2117
	[Tooltip("Sends an event when a swipe is detected.")]
	[ActionCategory(ActionCategory.Device)]
	public class SwipeGestureEvent : FsmStateAction
	{
		// Token: 0x06003D6A RID: 15722 RVA: 0x00104BE4 File Offset: 0x00102DE4
		public override void Reset()
		{
			this.minSwipeDistance = 0.1f;
			this.swipeLeftEvent = null;
			this.swipeRightEvent = null;
			this.swipeUpEvent = null;
			this.swipeDownEvent = null;
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x00104C20 File Offset: 0x00102E20
		public override void OnEnter()
		{
			this.screenDiagonalSize = Mathf.Sqrt((float)(Screen.width * Screen.width + Screen.height * Screen.height));
			this.minSwipeDistancePixels = this.minSwipeDistance.Value * this.screenDiagonalSize;
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x00104C68 File Offset: 0x00102E68
		public override void OnUpdate()
		{
			if (Input.touchCount > 0)
			{
				Touch touch = Input.touches[0];
				switch (touch.phase)
				{
				case TouchPhase.Began:
					this.touchStarted = true;
					this.touchStartPos = touch.position;
					break;
				case TouchPhase.Ended:
					if (this.touchStarted)
					{
						this.TestForSwipeGesture(touch);
						this.touchStarted = false;
					}
					break;
				case TouchPhase.Canceled:
					this.touchStarted = false;
					break;
				}
			}
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x00104D08 File Offset: 0x00102F08
		private void TestForSwipeGesture(Touch touch)
		{
			Vector2 position = touch.position;
			float num = Vector2.Distance(position, this.touchStartPos);
			if (num > this.minSwipeDistancePixels)
			{
				float x = position.y - this.touchStartPos.y;
				float y = position.x - this.touchStartPos.x;
				float num2 = 57.29578f * Mathf.Atan2(y, x);
				num2 = (360f + num2 - 45f) % 360f;
				Debug.Log(num2);
				if (num2 < 90f)
				{
					base.Fsm.Event(this.swipeRightEvent);
				}
				else if (num2 < 180f)
				{
					base.Fsm.Event(this.swipeDownEvent);
				}
				else if (num2 < 270f)
				{
					base.Fsm.Event(this.swipeLeftEvent);
				}
				else
				{
					base.Fsm.Event(this.swipeUpEvent);
				}
			}
		}

		// Token: 0x04002F0B RID: 12043
		[Tooltip("How far a touch has to travel to be considered a swipe. Uses normalized distance (e.g. 1 = 1 screen diagonal distance). Should generally be a very small number.")]
		public FsmFloat minSwipeDistance;

		// Token: 0x04002F0C RID: 12044
		[Tooltip("Event to send when swipe left detected.")]
		public FsmEvent swipeLeftEvent;

		// Token: 0x04002F0D RID: 12045
		[Tooltip("Event to send when swipe right detected.")]
		public FsmEvent swipeRightEvent;

		// Token: 0x04002F0E RID: 12046
		[Tooltip("Event to send when swipe up detected.")]
		public FsmEvent swipeUpEvent;

		// Token: 0x04002F0F RID: 12047
		[Tooltip("Event to send when swipe down detected.")]
		public FsmEvent swipeDownEvent;

		// Token: 0x04002F10 RID: 12048
		private float screenDiagonalSize;

		// Token: 0x04002F11 RID: 12049
		private float minSwipeDistancePixels;

		// Token: 0x04002F12 RID: 12050
		private bool touchStarted;

		// Token: 0x04002F13 RID: 12051
		private Vector2 touchStartPos;
	}
}
