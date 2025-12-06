using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200064C RID: 1612
	[Tooltip("Tests if a Character Controller on a Game Object was touching the ground during the last move.")]
	[ActionCategory(ActionCategory.Character)]
	public class ControllerIsGrounded : FsmStateAction
	{
		// Token: 0x06003506 RID: 13574 RVA: 0x000E7A74 File Offset: 0x000E5C74
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000E7A9C File Offset: 0x000E5C9C
		public override void OnEnter()
		{
			this.DoControllerIsGrounded();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000E7AB8 File Offset: 0x000E5CB8
		public override void OnUpdate()
		{
			this.DoControllerIsGrounded();
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000E7AC0 File Offset: 0x000E5CC0
		private void DoControllerIsGrounded()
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
			if (this.controller == null)
			{
				return;
			}
			bool isGrounded = this.controller.isGrounded;
			this.storeResult.Value = isGrounded;
			base.Fsm.Event((!isGrounded) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002603 RID: 9731
		[Tooltip("The GameObject to check.")]
		[CheckForComponent(typeof(CharacterController))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002604 RID: 9732
		[Tooltip("Event to send if touching the ground.")]
		public FsmEvent trueEvent;

		// Token: 0x04002605 RID: 9733
		[Tooltip("Event to send if not touching the ground.")]
		public FsmEvent falseEvent;

		// Token: 0x04002606 RID: 9734
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002607 RID: 9735
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002608 RID: 9736
		private GameObject previousGo;

		// Token: 0x04002609 RID: 9737
		private CharacterController controller;
	}
}
