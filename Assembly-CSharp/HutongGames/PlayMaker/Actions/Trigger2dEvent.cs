using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000791 RID: 1937
	[Tooltip("Detect 2D trigger collisions between the Owner of this FSM and other Game Objects that have RigidBody2D components.\nNOTE: The system events, TRIGGER ENTER 2D, TRIGGER STAY 2D, and TRIGGER EXIT 2D are sent automatically on collisions triggers with any object. Use this action to filter collision triggers by Tag.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class Trigger2dEvent : FsmStateAction
	{
		// Token: 0x06003A33 RID: 14899 RVA: 0x000FA098 File Offset: 0x000F8298
		public override void Reset()
		{
			this.trigger = Trigger2DType.OnTriggerEnter2D;
			this.collideTag = "Untagged";
			this.sendEvent = null;
			this.storeCollider = null;
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x000FA0C0 File Offset: 0x000F82C0
		public override void OnPreprocess()
		{
			switch (this.trigger)
			{
			case Trigger2DType.OnTriggerEnter2D:
				base.Fsm.HandleTriggerEnter2D = true;
				break;
			case Trigger2DType.OnTriggerStay2D:
				base.Fsm.HandleTriggerStay2D = true;
				break;
			case Trigger2DType.OnTriggerExit2D:
				base.Fsm.HandleTriggerExit2D = true;
				break;
			}
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x000FA120 File Offset: 0x000F8320
		private void StoreCollisionInfo(Collider2D collisionInfo)
		{
			this.storeCollider.Value = collisionInfo.gameObject;
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x000FA134 File Offset: 0x000F8334
		public override void DoTriggerEnter2D(Collider2D other)
		{
			if (this.trigger == Trigger2DType.OnTriggerEnter2D && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x000FA184 File Offset: 0x000F8384
		public override void DoTriggerStay2D(Collider2D other)
		{
			if (this.trigger == Trigger2DType.OnTriggerStay2D && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A38 RID: 14904 RVA: 0x000FA1D8 File Offset: 0x000F83D8
		public override void DoTriggerExit2D(Collider2D other)
		{
			if (this.trigger == Trigger2DType.OnTriggerExit2D && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x000FA22C File Offset: 0x000F842C
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysics2dSetup(base.Owner);
		}

		// Token: 0x04002C00 RID: 11264
		[Tooltip("The type of trigger event to detect.")]
		public Trigger2DType trigger;

		// Token: 0x04002C01 RID: 11265
		[UIHint(UIHint.Tag)]
		[Tooltip("Filter by Tag.")]
		public FsmString collideTag;

		// Token: 0x04002C02 RID: 11266
		[Tooltip("Event to send if the trigger event is detected.")]
		public FsmEvent sendEvent;

		// Token: 0x04002C03 RID: 11267
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
		public FsmGameObject storeCollider;
	}
}
