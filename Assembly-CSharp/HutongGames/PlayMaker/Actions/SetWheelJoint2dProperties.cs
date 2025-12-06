using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078D RID: 1933
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Sets the various properties of a WheelJoint2d component")]
	public class SetWheelJoint2dProperties : FsmStateAction
	{
		// Token: 0x06003A22 RID: 14882 RVA: 0x000F986C File Offset: 0x000F7A6C
		public override void Reset()
		{
			this.useMotor = new FsmBool
			{
				UseVariable = true
			};
			this.motorSpeed = new FsmFloat
			{
				UseVariable = true
			};
			this.maxMotorTorque = new FsmFloat
			{
				UseVariable = true
			};
			this.angle = new FsmFloat
			{
				UseVariable = true
			};
			this.dampingRatio = new FsmFloat
			{
				UseVariable = true
			};
			this.frequency = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x000F98F8 File Offset: 0x000F7AF8
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				this._wj2d = ownerDefaultTarget.GetComponent<WheelJoint2D>();
				if (this._wj2d != null)
				{
					this._motor = this._wj2d.motor;
					this._suspension = this._wj2d.suspension;
				}
			}
			this.SetProperties();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x000F997C File Offset: 0x000F7B7C
		public override void OnUpdate()
		{
			this.SetProperties();
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x000F9984 File Offset: 0x000F7B84
		private void SetProperties()
		{
			if (this._wj2d == null)
			{
				return;
			}
			if (!this.useMotor.IsNone)
			{
				this._wj2d.useMotor = this.useMotor.Value;
			}
			if (!this.motorSpeed.IsNone)
			{
				this._motor.motorSpeed = this.motorSpeed.Value;
				this._wj2d.motor = this._motor;
			}
			if (!this.maxMotorTorque.IsNone)
			{
				this._motor.maxMotorTorque = this.maxMotorTorque.Value;
				this._wj2d.motor = this._motor;
			}
			if (!this.angle.IsNone)
			{
				this._suspension.angle = this.angle.Value;
				this._wj2d.suspension = this._suspension;
			}
			if (!this.dampingRatio.IsNone)
			{
				this._suspension.dampingRatio = this.dampingRatio.Value;
				this._wj2d.suspension = this._suspension;
			}
			if (!this.frequency.IsNone)
			{
				this._suspension.frequency = this.frequency.Value;
				this._wj2d.suspension = this._suspension;
			}
		}

		// Token: 0x04002BDF RID: 11231
		[RequiredField]
		[Tooltip("The WheelJoint2d target")]
		[CheckForComponent(typeof(WheelJoint2D))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BE0 RID: 11232
		[ActionSection("Motor")]
		[Tooltip("Should a motor force be applied automatically to the Rigidbody2D?")]
		public FsmBool useMotor;

		// Token: 0x04002BE1 RID: 11233
		[Tooltip("The desired speed for the Rigidbody2D to reach as it moves with the joint.")]
		public FsmFloat motorSpeed;

		// Token: 0x04002BE2 RID: 11234
		[Tooltip("The maximum force that can be applied to the Rigidbody2D at the joint to attain the target speed.")]
		public FsmFloat maxMotorTorque;

		// Token: 0x04002BE3 RID: 11235
		[Tooltip("The world angle along which the suspension will move. This provides 2D constrained motion similar to a SliderJoint2D. This is typically how suspension works in the real world.")]
		[ActionSection("Suspension")]
		public FsmFloat angle;

		// Token: 0x04002BE4 RID: 11236
		[Tooltip("The amount by which the suspension spring force is reduced in proportion to the movement speed.")]
		public FsmFloat dampingRatio;

		// Token: 0x04002BE5 RID: 11237
		[Tooltip("The frequency at which the suspension spring oscillates.")]
		public FsmFloat frequency;

		// Token: 0x04002BE6 RID: 11238
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002BE7 RID: 11239
		private WheelJoint2D _wj2d;

		// Token: 0x04002BE8 RID: 11240
		private JointMotor2D _motor;

		// Token: 0x04002BE9 RID: 11241
		private JointSuspension2D _suspension;
	}
}
