using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073B RID: 1851
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Perform a Mouse Pick on the scene and stores the results. Use Ray Distance to set how close the camera must be to pick the object.")]
	public class MousePick : FsmStateAction
	{
		// Token: 0x060038C3 RID: 14531 RVA: 0x000F3BDC File Offset: 0x000F1DDC
		public override void Reset()
		{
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

		// Token: 0x060038C4 RID: 14532 RVA: 0x000F3C3C File Offset: 0x000F1E3C
		public override void OnEnter()
		{
			this.DoMousePick();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000F3C58 File Offset: 0x000F1E58
		public override void OnUpdate()
		{
			this.DoMousePick();
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000F3C60 File Offset: 0x000F1E60
		private void DoMousePick()
		{
			RaycastHit raycastHit = ActionHelpers.MousePick(this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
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
				this.storeDistance.Value = float.PositiveInfinity;
				this.storePoint.Value = Vector3.zero;
				this.storeNormal.Value = Vector3.zero;
			}
		}

		// Token: 0x04002A15 RID: 10773
		[RequiredField]
		public FsmFloat rayDistance = 100f;

		// Token: 0x04002A16 RID: 10774
		[UIHint(UIHint.Variable)]
		public FsmBool storeDidPickObject;

		// Token: 0x04002A17 RID: 10775
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;

		// Token: 0x04002A18 RID: 10776
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePoint;

		// Token: 0x04002A19 RID: 10777
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeNormal;

		// Token: 0x04002A1A RID: 10778
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDistance;

		// Token: 0x04002A1B RID: 10779
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x04002A1C RID: 10780
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002A1D RID: 10781
		public bool everyFrame;
	}
}
