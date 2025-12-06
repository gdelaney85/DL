using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000788 RID: 1928
	[Tooltip("Sets the various properties of a HingeJoint2d component")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class SetHingeJoint2dProperties : FsmStateAction
	{
		// Token: 0x06003A0B RID: 14859 RVA: 0x000F935C File Offset: 0x000F755C
		public override void Reset()
		{
			this.useLimits = new FsmBool
			{
				UseVariable = true
			};
			this.min = new FsmFloat
			{
				UseVariable = true
			};
			this.max = new FsmFloat
			{
				UseVariable = true
			};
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
			this.everyFrame = false;
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x000F93E8 File Offset: 0x000F75E8
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				this._joint = ownerDefaultTarget.GetComponent<HingeJoint2D>();
				if (this._joint != null)
				{
					this._motor = this._joint.motor;
					this._limits = this._joint.limits;
				}
			}
			this.SetProperties();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x000F946C File Offset: 0x000F766C
		public override void OnUpdate()
		{
			this.SetProperties();
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x000F9474 File Offset: 0x000F7674
		private void SetProperties()
		{
			if (this._joint == null)
			{
				return;
			}
			if (!this.useMotor.IsNone)
			{
				this._joint.useMotor = this.useMotor.Value;
			}
			if (!this.motorSpeed.IsNone)
			{
				this._motor.motorSpeed = this.motorSpeed.Value;
				this._joint.motor = this._motor;
			}
			if (!this.maxMotorTorque.IsNone)
			{
				this._motor.maxMotorTorque = this.maxMotorTorque.Value;
				this._joint.motor = this._motor;
			}
			if (!this.useLimits.IsNone)
			{
				this._joint.useLimits = this.useLimits.Value;
			}
			if (!this.min.IsNone)
			{
				this._limits.min = this.min.Value;
				this._joint.limits = this._limits;
			}
			if (!this.max.IsNone)
			{
				this._limits.max = this.max.Value;
				this._joint.limits = this._limits;
			}
		}

		// Token: 0x04002BC9 RID: 11209
		[RequiredField]
		[CheckForComponent(typeof(HingeJoint2D))]
		[Tooltip("The HingeJoint2d target")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BCA RID: 11210
		[ActionSection("Limits")]
		[Tooltip("Should limits be placed on the range of rotation?")]
		public FsmBool useLimits;

		// Token: 0x04002BCB RID: 11211
		[Tooltip("Lower angular limit of rotation.")]
		public FsmFloat min;

		// Token: 0x04002BCC RID: 11212
		[Tooltip("Upper angular limit of rotation")]
		public FsmFloat max;

		// Token: 0x04002BCD RID: 11213
		[Tooltip("Should a motor force be applied automatically to the Rigidbody2D?")]
		[ActionSection("Motor")]
		public FsmBool useMotor;

		// Token: 0x04002BCE RID: 11214
		[Tooltip("The desired speed for the Rigidbody2D to reach as it moves with the joint.")]
		public FsmFloat motorSpeed;

		// Token: 0x04002BCF RID: 11215
		[Tooltip("The maximum force that can be applied to the Rigidbody2D at the joint to attain the target speed.")]
		public FsmFloat maxMotorTorque;

		// Token: 0x04002BD0 RID: 11216
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002BD1 RID: 11217
		private HingeJoint2D _joint;

		// Token: 0x04002BD2 RID: 11218
		private JointMotor2D _motor;

		// Token: 0x04002BD3 RID: 11219
		private JointAngleLimits2D _limits;
	}
}
