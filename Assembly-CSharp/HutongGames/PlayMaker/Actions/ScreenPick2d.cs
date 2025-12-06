using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000784 RID: 1924
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Perform a raycast into the 2d scene using screen coordinates and stores the results. Use Ray Distance to set how close the camera must be to pick the 2d object. NOTE: Uses the MainCamera!")]
	public class ScreenPick2d : FsmStateAction
	{
		// Token: 0x060039F9 RID: 14841 RVA: 0x000F8F20 File Offset: 0x000F7120
		public override void Reset()
		{
			this.screenVector = new FsmVector3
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
			this.normalized = false;
			this.storeDidPickObject = null;
			this.storeGameObject = null;
			this.storePoint = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x000F8FAC File Offset: 0x000F71AC
		public override void OnEnter()
		{
			this.DoScreenPick();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x000F8FC8 File Offset: 0x000F71C8
		public override void OnUpdate()
		{
			this.DoScreenPick();
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x000F8FD0 File Offset: 0x000F71D0
		private void DoScreenPick()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			Vector3 position = Vector3.zero;
			if (!this.screenVector.IsNone)
			{
				position = this.screenVector.Value;
			}
			if (!this.screenX.IsNone)
			{
				position.x = this.screenX.Value;
			}
			if (!this.screenY.IsNone)
			{
				position.y = this.screenY.Value;
			}
			if (this.normalized.Value)
			{
				position.x *= (float)Screen.width;
				position.y *= (float)Screen.height;
			}
			RaycastHit2D rayIntersection = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(position), float.PositiveInfinity, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			bool flag = rayIntersection.collider != null;
			this.storeDidPickObject.Value = flag;
			if (flag)
			{
				this.storeGameObject.Value = rayIntersection.collider.gameObject;
				this.storePoint.Value = rayIntersection.point;
			}
			else
			{
				this.storeGameObject.Value = null;
				this.storePoint.Value = Vector3.zero;
			}
		}

		// Token: 0x04002BB6 RID: 11190
		[Tooltip("A Vector3 screen position. Commonly stored by other actions.")]
		public FsmVector3 screenVector;

		// Token: 0x04002BB7 RID: 11191
		[Tooltip("X position on screen.")]
		public FsmFloat screenX;

		// Token: 0x04002BB8 RID: 11192
		[Tooltip("Y position on screen.")]
		public FsmFloat screenY;

		// Token: 0x04002BB9 RID: 11193
		[Tooltip("Are the supplied screen coordinates normalized (0-1), or in pixels.")]
		public FsmBool normalized;

		// Token: 0x04002BBA RID: 11194
		[UIHint(UIHint.Variable)]
		[Tooltip("Store whether the Screen pick did pick a GameObject")]
		public FsmBool storeDidPickObject;

		// Token: 0x04002BBB RID: 11195
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the picked GameObject")]
		public FsmGameObject storeGameObject;

		// Token: 0x04002BBC RID: 11196
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the picked position in world Space")]
		public FsmVector3 storePoint;

		// Token: 0x04002BBD RID: 11197
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002BBE RID: 11198
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002BBF RID: 11199
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
