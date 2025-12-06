using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006D9 RID: 1753
	[ActionCategory(ActionCategory.Character)]
	[Tooltip("Gets info on the last Character Controller collision and store in variables.")]
	public class GetControllerHitInfo : FsmStateAction
	{
		// Token: 0x06003717 RID: 14103 RVA: 0x000EEA5C File Offset: 0x000ECC5C
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.contactPoint = null;
			this.contactNormal = null;
			this.moveDirection = null;
			this.moveLength = null;
			this.physicsMaterialName = null;
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x000EEA94 File Offset: 0x000ECC94
		private void StoreTriggerInfo()
		{
			if (base.Fsm.ControllerCollider == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.ControllerCollider.gameObject;
			this.contactPoint.Value = base.Fsm.ControllerCollider.point;
			this.contactNormal.Value = base.Fsm.ControllerCollider.normal;
			this.moveDirection.Value = base.Fsm.ControllerCollider.moveDirection;
			this.moveLength.Value = base.Fsm.ControllerCollider.moveLength;
			this.physicsMaterialName.Value = base.Fsm.ControllerCollider.collider.material.name;
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x000EEB60 File Offset: 0x000ECD60
		public override void OnEnter()
		{
			this.StoreTriggerInfo();
			base.Finish();
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x000EEB70 File Offset: 0x000ECD70
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysicsSetup(base.Owner);
		}

		// Token: 0x0400283D RID: 10301
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x0400283E RID: 10302
		[UIHint(UIHint.Variable)]
		public FsmVector3 contactPoint;

		// Token: 0x0400283F RID: 10303
		[UIHint(UIHint.Variable)]
		public FsmVector3 contactNormal;

		// Token: 0x04002840 RID: 10304
		[UIHint(UIHint.Variable)]
		public FsmVector3 moveDirection;

		// Token: 0x04002841 RID: 10305
		[UIHint(UIHint.Variable)]
		public FsmFloat moveLength;

		// Token: 0x04002842 RID: 10306
		[Tooltip("Useful for triggering different effects. Audio, particles...")]
		[UIHint(UIHint.Variable)]
		public FsmString physicsMaterialName;
	}
}
