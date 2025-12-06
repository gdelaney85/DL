using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D8 RID: 1752
	[Tooltip("Gets the Collision Flags from a Character Controller on a Game Object. Collision flags give you a broad overview of where the character collided with any other object.")]
	[ActionCategory(ActionCategory.Character)]
	public class GetControllerCollisionFlags : FsmStateAction
	{
		// Token: 0x06003714 RID: 14100 RVA: 0x000EE930 File Offset: 0x000ECB30
		public override void Reset()
		{
			this.gameObject = null;
			this.isGrounded = null;
			this.none = null;
			this.sides = null;
			this.above = null;
			this.below = null;
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x000EE968 File Offset: 0x000ECB68
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.previousGo)
			{
				this.controller = ownerDefaultTarget.GetComponent<CharacterController>();
				this.previousGo = ownerDefaultTarget;
			}
			if (this.controller != null)
			{
				this.isGrounded.Value = this.controller.isGrounded;
				FsmBool fsmBool = this.none;
				CollisionFlags collisionFlags = this.controller.collisionFlags;
				fsmBool.Value = false;
				this.sides.Value = ((this.controller.collisionFlags & CollisionFlags.Sides) != CollisionFlags.None);
				this.above.Value = ((this.controller.collisionFlags & CollisionFlags.Above) != CollisionFlags.None);
				this.below.Value = ((this.controller.collisionFlags & CollisionFlags.Below) != CollisionFlags.None);
			}
		}

		// Token: 0x04002835 RID: 10293
		[Tooltip("The GameObject with a Character Controller component.")]
		[RequiredField]
		[CheckForComponent(typeof(CharacterController))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002836 RID: 10294
		[Tooltip("True if the Character Controller capsule is on the ground")]
		[UIHint(UIHint.Variable)]
		public FsmBool isGrounded;

		// Token: 0x04002837 RID: 10295
		[UIHint(UIHint.Variable)]
		[Tooltip("True if no collisions in last move.")]
		public FsmBool none;

		// Token: 0x04002838 RID: 10296
		[Tooltip("True if the Character Controller capsule was hit on the sides.")]
		[UIHint(UIHint.Variable)]
		public FsmBool sides;

		// Token: 0x04002839 RID: 10297
		[Tooltip("True if the Character Controller capsule was hit from above.")]
		[UIHint(UIHint.Variable)]
		public FsmBool above;

		// Token: 0x0400283A RID: 10298
		[Tooltip("True if the Character Controller capsule was hit from below.")]
		[UIHint(UIHint.Variable)]
		public FsmBool below;

		// Token: 0x0400283B RID: 10299
		private GameObject previousGo;

		// Token: 0x0400283C RID: 10300
		private CharacterController controller;
	}
}
