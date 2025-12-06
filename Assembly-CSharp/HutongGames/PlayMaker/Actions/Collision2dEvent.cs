using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076F RID: 1903
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Detect collisions between the Owner of this FSM and other Game Objects that have RigidBody2D components.\nNOTE: The system events, COLLISION ENTER 2D, COLLISION STAY 2D, and COLLISION EXIT 2D are sent automatically on collisions with any object. Use this action to filter collisions by Tag.")]
	public class Collision2dEvent : FsmStateAction
	{
		// Token: 0x0600398F RID: 14735 RVA: 0x000F6678 File Offset: 0x000F4878
		public override void Reset()
		{
			this.collision = Collision2DType.OnCollisionEnter2D;
			this.collideTag = "Untagged";
			this.sendEvent = null;
			this.storeCollider = null;
			this.storeForce = null;
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000F66B4 File Offset: 0x000F48B4
		public override void OnPreprocess()
		{
			switch (this.collision)
			{
			case Collision2DType.OnCollisionEnter2D:
				base.Fsm.HandleCollisionEnter2D = true;
				break;
			case Collision2DType.OnCollisionStay2D:
				base.Fsm.HandleCollisionStay2D = true;
				break;
			case Collision2DType.OnCollisionExit2D:
				base.Fsm.HandleCollisionExit2D = true;
				break;
			}
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000F6714 File Offset: 0x000F4914
		private void StoreCollisionInfo(Collision2D collisionInfo)
		{
			this.storeCollider.Value = collisionInfo.gameObject;
			this.storeForce.Value = collisionInfo.relativeVelocity.magnitude;
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x000F674C File Offset: 0x000F494C
		public override void DoCollisionEnter2D(Collision2D collisionInfo)
		{
			if (this.collision == Collision2DType.OnCollisionEnter2D && collisionInfo.collider.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(collisionInfo);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x000F67A4 File Offset: 0x000F49A4
		public override void DoCollisionStay2D(Collision2D collisionInfo)
		{
			if (this.collision == Collision2DType.OnCollisionStay2D && collisionInfo.collider.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(collisionInfo);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x000F67FC File Offset: 0x000F49FC
		public override void DoCollisionExit2D(Collision2D collisionInfo)
		{
			if (this.collision == Collision2DType.OnCollisionExit2D && collisionInfo.collider.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(collisionInfo);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x000F6854 File Offset: 0x000F4A54
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysics2dSetup(base.Owner);
		}

		// Token: 0x04002AF4 RID: 10996
		[Tooltip("The type of collision to detect.")]
		public Collision2DType collision;

		// Token: 0x04002AF5 RID: 10997
		[Tooltip("Filter by Tag.")]
		[UIHint(UIHint.Tag)]
		public FsmString collideTag;

		// Token: 0x04002AF6 RID: 10998
		[Tooltip("Event to send if a collision is detected.")]
		public FsmEvent sendEvent;

		// Token: 0x04002AF7 RID: 10999
		[Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeCollider;

		// Token: 0x04002AF8 RID: 11000
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the force of the collision. NOTE: Use Get Collision 2D Info to get more info about the collision.")]
		public FsmFloat storeForce;
	}
}
