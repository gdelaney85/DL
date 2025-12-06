using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200064F RID: 1615
	[ActionCategory(ActionCategory.Character)]
	[Tooltip("Moves a Game Object with a Character Controller. Velocity along the y-axis is ignored. Speed is in meters/s. Gravity is automatically applied.")]
	public class ControllerSimpleMove : FsmStateAction
	{
		// Token: 0x06003513 RID: 13587 RVA: 0x000E7E7C File Offset: 0x000E607C
		public override void Reset()
		{
			this.gameObject = null;
			this.moveVector = new FsmVector3
			{
				UseVariable = true
			};
			this.speed = 1f;
			this.space = Space.World;
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x000E7EBC File Offset: 0x000E60BC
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
				Vector3 a = (this.space != Space.World) ? ownerDefaultTarget.transform.TransformDirection(this.moveVector.Value) : this.moveVector.Value;
				this.controller.SimpleMove(a * this.speed.Value);
			}
		}

		// Token: 0x0400261A RID: 9754
		[RequiredField]
		[Tooltip("The GameObject to move.")]
		[CheckForComponent(typeof(CharacterController))]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400261B RID: 9755
		[RequiredField]
		[Tooltip("The movement vector.")]
		public FsmVector3 moveVector;

		// Token: 0x0400261C RID: 9756
		[Tooltip("Multiply the movement vector by a speed factor.")]
		public FsmFloat speed;

		// Token: 0x0400261D RID: 9757
		[Tooltip("Move in local or word space.")]
		public Space space;

		// Token: 0x0400261E RID: 9758
		private GameObject previousGo;

		// Token: 0x0400261F RID: 9759
		private CharacterController controller;
	}
}
