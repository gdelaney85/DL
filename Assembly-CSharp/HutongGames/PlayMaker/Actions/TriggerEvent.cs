using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000851 RID: 2129
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Detect collisions with objects that have RigidBody components. \nNOTE: The system events, TRIGGER ENTER, TRIGGER STAY, and TRIGGER EXIT are sent when any object collides with the trigger. Use this action to filter collisions by Tag.")]
	public class TriggerEvent : FsmStateAction
	{
		// Token: 0x06003D97 RID: 15767 RVA: 0x00105B64 File Offset: 0x00103D64
		public override void Reset()
		{
			this.trigger = TriggerType.OnTriggerEnter;
			this.collideTag = "Untagged";
			this.sendEvent = null;
			this.storeCollider = null;
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x00105B8C File Offset: 0x00103D8C
		public override void OnPreprocess()
		{
			switch (this.trigger)
			{
			case TriggerType.OnTriggerEnter:
				base.Fsm.HandleTriggerEnter = true;
				break;
			case TriggerType.OnTriggerStay:
				base.Fsm.HandleTriggerStay = true;
				break;
			case TriggerType.OnTriggerExit:
				base.Fsm.HandleTriggerExit = true;
				break;
			}
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x00105BEC File Offset: 0x00103DEC
		private void StoreCollisionInfo(Collider collisionInfo)
		{
			this.storeCollider.Value = collisionInfo.gameObject;
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x00105C00 File Offset: 0x00103E00
		public override void DoTriggerEnter(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerEnter && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x00105C50 File Offset: 0x00103E50
		public override void DoTriggerStay(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerStay && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x00105CA4 File Offset: 0x00103EA4
		public override void DoTriggerExit(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerExit && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x00105CF8 File Offset: 0x00103EF8
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysicsSetup(base.Owner);
		}

		// Token: 0x04002F58 RID: 12120
		[Tooltip("The type of trigger event to detect.")]
		public TriggerType trigger;

		// Token: 0x04002F59 RID: 12121
		[UIHint(UIHint.Tag)]
		[Tooltip("Filter by Tag.")]
		public FsmString collideTag;

		// Token: 0x04002F5A RID: 12122
		[Tooltip("Event to send if the trigger event is detected.")]
		public FsmEvent sendEvent;

		// Token: 0x04002F5B RID: 12123
		[Tooltip("Store the GameObject that collided with the Owner of this FSM.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeCollider;
	}
}
