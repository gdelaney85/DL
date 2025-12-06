using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000709 RID: 1801
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Gets info on the last Raycast and store in variables.")]
	public class GetRaycastHitInfo : FsmStateAction
	{
		// Token: 0x060037EA RID: 14314 RVA: 0x000F11FC File Offset: 0x000EF3FC
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.point = null;
			this.normal = null;
			this.distance = null;
			this.everyFrame = false;
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x000F1224 File Offset: 0x000EF424
		private void StoreRaycastInfo()
		{
			if (base.Fsm.RaycastHitInfo.collider != null)
			{
				this.gameObjectHit.Value = base.Fsm.RaycastHitInfo.collider.gameObject;
				this.point.Value = base.Fsm.RaycastHitInfo.point;
				this.normal.Value = base.Fsm.RaycastHitInfo.normal;
				this.distance.Value = base.Fsm.RaycastHitInfo.distance;
			}
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x000F12D0 File Offset: 0x000EF4D0
		public override void OnEnter()
		{
			this.StoreRaycastInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x000F12EC File Offset: 0x000EF4EC
		public override void OnUpdate()
		{
			this.StoreRaycastInfo();
		}

		// Token: 0x0400292D RID: 10541
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GameObject hit by the last Raycast and store it in a variable.")]
		public FsmGameObject gameObjectHit;

		// Token: 0x0400292E RID: 10542
		[Tooltip("Get the world position of the ray hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		[Title("Hit Point")]
		public FsmVector3 point;

		// Token: 0x0400292F RID: 10543
		[Tooltip("Get the normal at the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 normal;

		// Token: 0x04002930 RID: 10544
		[Tooltip("Get the distance along the ray to the hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat distance;

		// Token: 0x04002931 RID: 10545
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
