using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200064E RID: 1614
	[Tooltip("Modify various character controller settings.\n'None' leaves the setting unchanged.")]
	[ActionCategory(ActionCategory.Character)]
	public class ControllerSettings : FsmStateAction
	{
		// Token: 0x0600350E RID: 13582 RVA: 0x000E7C74 File Offset: 0x000E5E74
		public override void Reset()
		{
			this.gameObject = null;
			this.height = new FsmFloat
			{
				UseVariable = true
			};
			this.radius = new FsmFloat
			{
				UseVariable = true
			};
			this.slopeLimit = new FsmFloat
			{
				UseVariable = true
			};
			this.stepOffset = new FsmFloat
			{
				UseVariable = true
			};
			this.center = new FsmVector3
			{
				UseVariable = true
			};
			this.detectCollisions = new FsmBool
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000E7D08 File Offset: 0x000E5F08
		public override void OnEnter()
		{
			this.DoControllerSettings();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x000E7D24 File Offset: 0x000E5F24
		public override void OnUpdate()
		{
			this.DoControllerSettings();
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x000E7D2C File Offset: 0x000E5F2C
		private void DoControllerSettings()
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
				if (!this.height.IsNone)
				{
					this.controller.height = this.height.Value;
				}
				if (!this.radius.IsNone)
				{
					this.controller.radius = this.radius.Value;
				}
				if (!this.slopeLimit.IsNone)
				{
					this.controller.slopeLimit = this.slopeLimit.Value;
				}
				if (!this.stepOffset.IsNone)
				{
					this.controller.stepOffset = this.stepOffset.Value;
				}
				if (!this.center.IsNone)
				{
					this.controller.center = this.center.Value;
				}
				if (!this.detectCollisions.IsNone)
				{
					this.controller.detectCollisions = this.detectCollisions.Value;
				}
			}
		}

		// Token: 0x04002610 RID: 9744
		[Tooltip("The GameObject that owns the CharacterController.")]
		[CheckForComponent(typeof(CharacterController))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002611 RID: 9745
		[Tooltip("The height of the character's capsule.")]
		public FsmFloat height;

		// Token: 0x04002612 RID: 9746
		[Tooltip("The radius of the character's capsule.")]
		public FsmFloat radius;

		// Token: 0x04002613 RID: 9747
		[Tooltip("The character controllers slope limit in degrees.")]
		public FsmFloat slopeLimit;

		// Token: 0x04002614 RID: 9748
		[Tooltip("The character controllers step offset in meters.")]
		public FsmFloat stepOffset;

		// Token: 0x04002615 RID: 9749
		[Tooltip("The center of the character's capsule relative to the transform's position")]
		public FsmVector3 center;

		// Token: 0x04002616 RID: 9750
		[Tooltip("Should other rigidbodies or character controllers collide with this character controller (By default always enabled).")]
		public FsmBool detectCollisions;

		// Token: 0x04002617 RID: 9751
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002618 RID: 9752
		private GameObject previousGo;

		// Token: 0x04002619 RID: 9753
		private CharacterController controller;
	}
}
