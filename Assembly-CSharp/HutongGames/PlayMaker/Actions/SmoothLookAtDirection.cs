using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000839 RID: 2105
	[Tooltip("Smoothly Rotates a Game Object so its forward vector points in the specified Direction. Lets you fire an event when minmagnitude is reached")]
	[ActionCategory(ActionCategory.Transform)]
	public class SmoothLookAtDirection : FsmStateAction
	{
		// Token: 0x06003D37 RID: 15671 RVA: 0x00103EBC File Offset: 0x001020BC
		public override void Reset()
		{
			this.gameObject = null;
			this.targetDirection = new FsmVector3
			{
				UseVariable = true
			};
			this.minMagnitude = 0.1f;
			this.upVector = new FsmVector3
			{
				UseVariable = true
			};
			this.keepVertical = true;
			this.speed = 5f;
			this.lateUpdate = true;
			this.finishEvent = null;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x00103F34 File Offset: 0x00102134
		public override void OnEnter()
		{
			this.previousGo = null;
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x00103F40 File Offset: 0x00102140
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSmoothLookAtDirection();
			}
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x00103F54 File Offset: 0x00102154
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSmoothLookAtDirection();
			}
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x00103F68 File Offset: 0x00102168
		private void DoSmoothLookAtDirection()
		{
			if (this.targetDirection.IsNone)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.previousGo != ownerDefaultTarget)
			{
				this.lastRotation = ownerDefaultTarget.transform.rotation;
				this.desiredRotation = this.lastRotation;
				this.previousGo = ownerDefaultTarget;
			}
			Vector3 value = this.targetDirection.Value;
			if (this.keepVertical.Value)
			{
				value.y = 0f;
			}
			bool flag = false;
			if (value.sqrMagnitude > this.minMagnitude.Value)
			{
				this.desiredRotation = Quaternion.LookRotation(value, (!this.upVector.IsNone) ? this.upVector.Value : Vector3.up);
			}
			else
			{
				flag = true;
			}
			this.lastRotation = Quaternion.Slerp(this.lastRotation, this.desiredRotation, this.speed.Value * Time.deltaTime);
			ownerDefaultTarget.transform.rotation = this.lastRotation;
			if (flag)
			{
				base.Fsm.Event(this.finishEvent);
				if (this.finish.Value)
				{
					base.Finish();
				}
			}
		}

		// Token: 0x04002ED1 RID: 11985
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002ED2 RID: 11986
		[Tooltip("The direction to smoothly rotate towards.")]
		[RequiredField]
		public FsmVector3 targetDirection;

		// Token: 0x04002ED3 RID: 11987
		[Tooltip("Only rotate if Target Direction Vector length is greater than this threshold.")]
		public FsmFloat minMagnitude;

		// Token: 0x04002ED4 RID: 11988
		[Tooltip("Keep this vector pointing up as the GameObject rotates.")]
		public FsmVector3 upVector;

		// Token: 0x04002ED5 RID: 11989
		[Tooltip("Eliminate any tilt up/down as the GameObject rotates.")]
		[RequiredField]
		public FsmBool keepVertical;

		// Token: 0x04002ED6 RID: 11990
		[RequiredField]
		[Tooltip("How quickly to rotate.")]
		[HasFloatSlider(0.5f, 15f)]
		public FsmFloat speed;

		// Token: 0x04002ED7 RID: 11991
		[Tooltip("Perform in LateUpdate. This can help eliminate jitters in some situations.")]
		public bool lateUpdate;

		// Token: 0x04002ED8 RID: 11992
		[Tooltip("Event to send if the direction difference is less than Min Magnitude.")]
		public FsmEvent finishEvent;

		// Token: 0x04002ED9 RID: 11993
		[Tooltip("Stop running the action if the direction difference is less than Min Magnitude.")]
		public FsmBool finish;

		// Token: 0x04002EDA RID: 11994
		private GameObject previousGo;

		// Token: 0x04002EDB RID: 11995
		private Quaternion lastRotation;

		// Token: 0x04002EDC RID: 11996
		private Quaternion desiredRotation;
	}
}
