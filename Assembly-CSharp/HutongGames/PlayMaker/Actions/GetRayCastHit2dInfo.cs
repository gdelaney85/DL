using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000777 RID: 1911
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Gets info on the last 2d Raycast or LineCast and store in variables.")]
	public class GetRayCastHit2dInfo : FsmStateAction
	{
		// Token: 0x060039B8 RID: 14776 RVA: 0x000F7B90 File Offset: 0x000F5D90
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.point = null;
			this.normal = null;
			this.distance = null;
			this.everyFrame = false;
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x000F7BB8 File Offset: 0x000F5DB8
		public override void OnEnter()
		{
			this.StoreRaycastInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x000F7BD4 File Offset: 0x000F5DD4
		public override void OnUpdate()
		{
			this.StoreRaycastInfo();
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x000F7BDC File Offset: 0x000F5DDC
		private void StoreRaycastInfo()
		{
			RaycastHit2D lastRaycastHit2DInfo = Fsm.GetLastRaycastHit2DInfo(base.Fsm);
			if (lastRaycastHit2DInfo.collider != null)
			{
				this.gameObjectHit.Value = lastRaycastHit2DInfo.collider.gameObject;
				this.point.Value = lastRaycastHit2DInfo.point;
				this.normal.Value = lastRaycastHit2DInfo.normal;
				this.distance.Value = lastRaycastHit2DInfo.fraction;
			}
		}

		// Token: 0x04002B51 RID: 11089
		[Tooltip("Get the GameObject hit by the last Raycast and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002B52 RID: 11090
		[Title("Hit Point")]
		[Tooltip("Get the world position of the ray hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 point;

		// Token: 0x04002B53 RID: 11091
		[Tooltip("Get the normal at the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 normal;

		// Token: 0x04002B54 RID: 11092
		[Tooltip("Get the distance along the ray to the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat distance;

		// Token: 0x04002B55 RID: 11093
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
