using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200069F RID: 1695
	[ActionCategory(ActionCategory.GUIElement)]
	[Tooltip("Performs a Hit Test on a Game Object with a GUITexture or GUIText component.")]
	public class GUIElementHitTest : FsmStateAction
	{
		// Token: 0x0600364B RID: 13899 RVA: 0x000EB968 File Offset: 0x000E9B68
		public override void Reset()
		{
			this.gameObject = null;
			this.camera = null;
			this.screenPoint = new FsmVector3
			{
				UseVariable = true
			};
			this.screenX = new FsmFloat
			{
				UseVariable = true
			};
			this.screenY = new FsmFloat
			{
				UseVariable = true
			};
			this.normalized = true;
			this.hitEvent = null;
			this.everyFrame = true;
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000EB9E0 File Offset: 0x000E9BE0
		public override void OnEnter()
		{
			this.DoHitTest();
			if (!this.everyFrame.Value)
			{
				base.Finish();
			}
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000EBA00 File Offset: 0x000E9C00
		public override void OnUpdate()
		{
			this.DoHitTest();
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000EBA08 File Offset: 0x000E9C08
		private void DoHitTest()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.gameObjectCached)
			{
				this.guiElement = (ownerDefaultTarget.GetComponent<GUITexture>() ?? ownerDefaultTarget.GetComponent<GUIText>());
				this.gameObjectCached = ownerDefaultTarget;
			}
			if (this.guiElement == null)
			{
				base.Finish();
				return;
			}
			Vector3 screenPosition = (!this.screenPoint.IsNone) ? this.screenPoint.Value : new Vector3(0f, 0f);
			if (!this.screenX.IsNone)
			{
				screenPosition.x = this.screenX.Value;
			}
			if (!this.screenY.IsNone)
			{
				screenPosition.y = this.screenY.Value;
			}
			if (this.normalized.Value)
			{
				screenPosition.x *= (float)Screen.width;
				screenPosition.y *= (float)Screen.height;
			}
			if (this.guiElement.HitTest(screenPosition, this.camera))
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.hitEvent);
			}
			else
			{
				this.storeResult.Value = false;
			}
		}

		// Token: 0x04002752 RID: 10066
		[RequiredField]
		[CheckForComponent(typeof(GUIElement))]
		[Tooltip("The GameObject that has a GUITexture or GUIText component.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002753 RID: 10067
		[Tooltip("Specify camera or use MainCamera as default.")]
		public Camera camera;

		// Token: 0x04002754 RID: 10068
		[Tooltip("A vector position on screen. Usually stored by actions like GetTouchInfo, or World To Screen Point.")]
		public FsmVector3 screenPoint;

		// Token: 0x04002755 RID: 10069
		[Tooltip("Specify screen X coordinate.")]
		public FsmFloat screenX;

		// Token: 0x04002756 RID: 10070
		[Tooltip("Specify screen Y coordinate.")]
		public FsmFloat screenY;

		// Token: 0x04002757 RID: 10071
		[Tooltip("Whether the specified screen coordinates are normalized (0-1).")]
		public FsmBool normalized;

		// Token: 0x04002758 RID: 10072
		[Tooltip("Event to send if the Hit Test is true.")]
		public FsmEvent hitEvent;

		// Token: 0x04002759 RID: 10073
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result of the Hit Test in a bool variable (true/false).")]
		public FsmBool storeResult;

		// Token: 0x0400275A RID: 10074
		[Tooltip("Repeat every frame. Useful if you want to wait for the hit test to return true.")]
		public FsmBool everyFrame;

		// Token: 0x0400275B RID: 10075
		private GUIElement guiElement;

		// Token: 0x0400275C RID: 10076
		private GameObject gameObjectCached;
	}
}
