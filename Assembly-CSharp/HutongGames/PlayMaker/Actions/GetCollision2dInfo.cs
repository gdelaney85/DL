using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000770 RID: 1904
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Gets info on the last collision 2D event and store in variables. See Unity and PlayMaker docs on Unity 2D physics.")]
	public class GetCollision2dInfo : FsmStateAction
	{
		// Token: 0x06003997 RID: 14743 RVA: 0x000F686C File Offset: 0x000F4A6C
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.relativeVelocity = null;
			this.relativeSpeed = null;
			this.contactPoint = null;
			this.contactNormal = null;
			this.shapeCount = null;
			this.physics2dMaterialName = null;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x000F68A0 File Offset: 0x000F4AA0
		private void StoreCollisionInfo()
		{
			if (base.Fsm.Collision2DInfo == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.Collision2DInfo.gameObject;
			this.relativeSpeed.Value = base.Fsm.Collision2DInfo.relativeVelocity.magnitude;
			this.relativeVelocity.Value = base.Fsm.Collision2DInfo.relativeVelocity;
			this.physics2dMaterialName.Value = ((!(base.Fsm.Collision2DInfo.collider.sharedMaterial != null)) ? string.Empty : base.Fsm.Collision2DInfo.collider.sharedMaterial.name);
			this.shapeCount.Value = base.Fsm.Collision2DInfo.collider.shapeCount;
			if (base.Fsm.Collision2DInfo.contacts != null && base.Fsm.Collision2DInfo.contacts.Length > 0)
			{
				this.contactPoint.Value = base.Fsm.Collision2DInfo.contacts[0].point;
				this.contactNormal.Value = base.Fsm.Collision2DInfo.contacts[0].normal;
			}
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x000F6A10 File Offset: 0x000F4C10
		public override void OnEnter()
		{
			this.StoreCollisionInfo();
			base.Finish();
		}

		// Token: 0x04002AF9 RID: 11001
		[Tooltip("Get the GameObject hit.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002AFA RID: 11002
		[Tooltip("Get the relative velocity of the collision.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 relativeVelocity;

		// Token: 0x04002AFB RID: 11003
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the relative speed of the collision. Useful for controlling reactions. E.g., selecting an appropriate sound fx.")]
		public FsmFloat relativeSpeed;

		// Token: 0x04002AFC RID: 11004
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the world position of the collision contact. Useful for spawning effects etc.")]
		public FsmVector3 contactPoint;

		// Token: 0x04002AFD RID: 11005
		[Tooltip("Get the collision normal vector. Useful for aligning spawned effects etc.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 contactNormal;

		// Token: 0x04002AFE RID: 11006
		[Tooltip("The number of separate shaped regions in the collider.")]
		[UIHint(UIHint.Variable)]
		public FsmInt shapeCount;

		// Token: 0x04002AFF RID: 11007
		[Tooltip("Get the name of the physics 2D material of the colliding GameObject. Useful for triggering different effects. Audio, particles...")]
		[UIHint(UIHint.Variable)]
		public FsmString physics2dMaterialName;
	}
}
