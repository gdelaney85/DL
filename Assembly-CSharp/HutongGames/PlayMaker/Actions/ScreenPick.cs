using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CC RID: 1996
	[Tooltip("Perform a raycast into the scene using screen coordinates and stores the results. Use Ray Distance to set how close the camera must be to pick the object. NOTE: Uses the MainCamera!")]
	[ActionCategory(ActionCategory.Input)]
	public class ScreenPick : FsmStateAction
	{
		// Token: 0x06003B59 RID: 15193 RVA: 0x000FDAA4 File Offset: 0x000FBCA4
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
			this.rayDistance = 100f;
			this.storeDidPickObject = null;
			this.storeGameObject = null;
			this.storePoint = null;
			this.storeNormal = null;
			this.storeDistance = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000FDB4C File Offset: 0x000FBD4C
		public override void OnEnter()
		{
			this.DoScreenPick();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x000FDB68 File Offset: 0x000FBD68
		public override void OnUpdate()
		{
			this.DoScreenPick();
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x000FDB70 File Offset: 0x000FBD70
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
			Ray ray = Camera.main.ScreenPointToRay(position);
			RaycastHit raycastHit;
			Physics.Raycast(ray, out raycastHit, this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			bool flag = raycastHit.collider != null;
			this.storeDidPickObject.Value = flag;
			if (flag)
			{
				this.storeGameObject.Value = raycastHit.collider.gameObject;
				this.storeDistance.Value = raycastHit.distance;
				this.storePoint.Value = raycastHit.point;
				this.storeNormal.Value = raycastHit.normal;
			}
			else
			{
				this.storeGameObject.Value = null;
				this.storeDistance = float.PositiveInfinity;
				this.storePoint.Value = Vector3.zero;
				this.storeNormal.Value = Vector3.zero;
			}
		}

		// Token: 0x04002CF1 RID: 11505
		[Tooltip("A Vector3 screen position. Commonly stored by other actions.")]
		public FsmVector3 screenVector;

		// Token: 0x04002CF2 RID: 11506
		[Tooltip("X position on screen.")]
		public FsmFloat screenX;

		// Token: 0x04002CF3 RID: 11507
		[Tooltip("Y position on screen.")]
		public FsmFloat screenY;

		// Token: 0x04002CF4 RID: 11508
		[Tooltip("Are the supplied screen coordinates normalized (0-1), or in pixels.")]
		public FsmBool normalized;

		// Token: 0x04002CF5 RID: 11509
		[RequiredField]
		public FsmFloat rayDistance = 100f;

		// Token: 0x04002CF6 RID: 11510
		[UIHint(UIHint.Variable)]
		public FsmBool storeDidPickObject;

		// Token: 0x04002CF7 RID: 11511
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;

		// Token: 0x04002CF8 RID: 11512
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePoint;

		// Token: 0x04002CF9 RID: 11513
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeNormal;

		// Token: 0x04002CFA RID: 11514
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDistance;

		// Token: 0x04002CFB RID: 11515
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002CFC RID: 11516
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002CFD RID: 11517
		public bool everyFrame;
	}
}
