using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000848 RID: 2120
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Sends events when a GUI Texture or GUI Text is touched. Optionally filter by a fingerID.")]
	public class TouchGUIEvent : FsmStateAction
	{
		// Token: 0x06003D75 RID: 15733 RVA: 0x00104FB8 File Offset: 0x001031B8
		public override void Reset()
		{
			this.gameObject = null;
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.touchBegan = null;
			this.touchMoved = null;
			this.touchStationary = null;
			this.touchEnded = null;
			this.touchCanceled = null;
			this.storeFingerId = null;
			this.storeHitPoint = null;
			this.normalizeHitPoint = false;
			this.storeOffset = null;
			this.relativeTo = TouchGUIEvent.OffsetOptions.Center;
			this.normalizeOffset = true;
			this.everyFrame = true;
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x00105040 File Offset: 0x00103240
		public override void OnEnter()
		{
			this.DoTouchGUIEvent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x0010505C File Offset: 0x0010325C
		public override void OnUpdate()
		{
			this.DoTouchGUIEvent();
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x00105064 File Offset: 0x00103264
		private void DoTouchGUIEvent()
		{
			if (Input.touchCount > 0)
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				this.guiElement = (ownerDefaultTarget.GetComponent<GUITexture>() ?? ownerDefaultTarget.GetComponent<GUIText>());
				if (this.guiElement == null)
				{
					return;
				}
				foreach (Touch touch in Input.touches)
				{
					this.DoTouch(touch);
				}
			}
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x001050F4 File Offset: 0x001032F4
		private void DoTouch(Touch touch)
		{
			if (this.fingerId.IsNone || touch.fingerId == this.fingerId.Value)
			{
				Vector3 vector = touch.position;
				if (this.guiElement.HitTest(vector))
				{
					if (touch.phase == TouchPhase.Began)
					{
						this.touchStartPos = vector;
					}
					this.storeFingerId.Value = touch.fingerId;
					if (this.normalizeHitPoint.Value)
					{
						vector.x /= (float)Screen.width;
						vector.y /= (float)Screen.height;
					}
					this.storeHitPoint.Value = vector;
					this.DoTouchOffset(vector);
					switch (touch.phase)
					{
					case TouchPhase.Began:
						base.Fsm.Event(this.touchBegan);
						return;
					case TouchPhase.Moved:
						base.Fsm.Event(this.touchMoved);
						return;
					case TouchPhase.Stationary:
						base.Fsm.Event(this.touchStationary);
						return;
					case TouchPhase.Ended:
						base.Fsm.Event(this.touchEnded);
						return;
					case TouchPhase.Canceled:
						base.Fsm.Event(this.touchCanceled);
						return;
					}
				}
				else
				{
					base.Fsm.Event(this.notTouching);
				}
			}
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x00105250 File Offset: 0x00103450
		private void DoTouchOffset(Vector3 touchPos)
		{
			if (this.storeOffset.IsNone)
			{
				return;
			}
			Rect screenRect = this.guiElement.GetScreenRect();
			Vector3 value = default(Vector3);
			switch (this.relativeTo)
			{
			case TouchGUIEvent.OffsetOptions.TopLeft:
				value.x = touchPos.x - screenRect.x;
				value.y = touchPos.y - screenRect.y;
				break;
			case TouchGUIEvent.OffsetOptions.Center:
			{
				Vector3 b = new Vector3(screenRect.x + screenRect.width * 0.5f, screenRect.y + screenRect.height * 0.5f, 0f);
				value = touchPos - b;
				break;
			}
			case TouchGUIEvent.OffsetOptions.TouchStart:
				value = touchPos - this.touchStartPos;
				break;
			}
			if (this.normalizeOffset.Value)
			{
				value.x /= screenRect.width;
				value.y /= screenRect.height;
			}
			this.storeOffset.Value = value;
		}

		// Token: 0x04002F1B RID: 12059
		[Tooltip("The Game Object that owns the GUI Texture or GUI Text.")]
		[RequiredField]
		[CheckForComponent(typeof(GUIElement))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002F1C RID: 12060
		[Tooltip("Only detect touches that match this fingerID, or set to None.")]
		public FsmInt fingerId;

		// Token: 0x04002F1D RID: 12061
		[Tooltip("Event to send on touch began.")]
		[ActionSection("Events")]
		public FsmEvent touchBegan;

		// Token: 0x04002F1E RID: 12062
		[Tooltip("Event to send on touch moved.")]
		public FsmEvent touchMoved;

		// Token: 0x04002F1F RID: 12063
		[Tooltip("Event to send on stationary touch.")]
		public FsmEvent touchStationary;

		// Token: 0x04002F20 RID: 12064
		[Tooltip("Event to send on touch ended.")]
		public FsmEvent touchEnded;

		// Token: 0x04002F21 RID: 12065
		[Tooltip("Event to send on touch cancel.")]
		public FsmEvent touchCanceled;

		// Token: 0x04002F22 RID: 12066
		[Tooltip("Event to send if not touching (finger down but not over the GUI element)")]
		public FsmEvent notTouching;

		// Token: 0x04002F23 RID: 12067
		[Tooltip("Store the fingerId of the touch.")]
		[ActionSection("Store Results")]
		[UIHint(UIHint.Variable)]
		public FsmInt storeFingerId;

		// Token: 0x04002F24 RID: 12068
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the screen position where the GUI element was touched.")]
		public FsmVector3 storeHitPoint;

		// Token: 0x04002F25 RID: 12069
		[Tooltip("Normalize the hit point screen coordinates (0-1).")]
		public FsmBool normalizeHitPoint;

		// Token: 0x04002F26 RID: 12070
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the offset position of the hit.")]
		public FsmVector3 storeOffset;

		// Token: 0x04002F27 RID: 12071
		[Tooltip("How to measure the offset.")]
		public TouchGUIEvent.OffsetOptions relativeTo;

		// Token: 0x04002F28 RID: 12072
		[Tooltip("Normalize the offset.")]
		public FsmBool normalizeOffset;

		// Token: 0x04002F29 RID: 12073
		[Tooltip("Repeate every frame.")]
		[ActionSection("")]
		public bool everyFrame;

		// Token: 0x04002F2A RID: 12074
		private Vector3 touchStartPos;

		// Token: 0x04002F2B RID: 12075
		private GUIElement guiElement;

		// Token: 0x02000849 RID: 2121
		public enum OffsetOptions
		{
			// Token: 0x04002F2D RID: 12077
			TopLeft,
			// Token: 0x04002F2E RID: 12078
			Center,
			// Token: 0x04002F2F RID: 12079
			TouchStart
		}
	}
}
