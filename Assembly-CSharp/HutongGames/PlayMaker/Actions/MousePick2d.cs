using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000781 RID: 1921
	[Tooltip("Perform a Mouse Pick on a 2d scene and stores the results. Use Ray Distance to set how close the camera must be to pick the 2d object.")]
	[ActionCategory(ActionCategory.Input)]
	public class MousePick2d : FsmStateAction
	{
		// Token: 0x060039E9 RID: 14825 RVA: 0x000F87C8 File Offset: 0x000F69C8
		public override void Reset()
		{
			this.storeDidPickObject = null;
			this.storeGameObject = null;
			this.storePoint = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x000F880C File Offset: 0x000F6A0C
		public override void OnEnter()
		{
			this.DoMousePick2d();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000F8828 File Offset: 0x000F6A28
		public override void OnUpdate()
		{
			this.DoMousePick2d();
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000F8830 File Offset: 0x000F6A30
		private void DoMousePick2d()
		{
			RaycastHit2D rayIntersection = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Input.mousePosition), float.PositiveInfinity, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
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

		// Token: 0x04002B94 RID: 11156
		[Tooltip("Store if a GameObject was picked in a Bool variable. True if a GameObject was picked, otherwise false.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeDidPickObject;

		// Token: 0x04002B95 RID: 11157
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the picked GameObject in a variable.")]
		public FsmGameObject storeGameObject;

		// Token: 0x04002B96 RID: 11158
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the picked point in a variable.")]
		public FsmVector2 storePoint;

		// Token: 0x04002B97 RID: 11159
		[Tooltip("Pick only from these layers.")]
		[UIHint(UIHint.Layer)]
		public FsmInt[] layerMask;

		// Token: 0x04002B98 RID: 11160
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002B99 RID: 11161
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
