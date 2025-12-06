using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078F RID: 1935
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Smoothly Rotates a 2d Game Object so its right vector points at a Target. The target can be defined as a 2d Game Object or a 2d/3d world Position. If you specify both, then the position will be used as a local offset from the object's position.")]
	public class SmoothLookAt2d : FsmStateAction
	{
		// Token: 0x06003A2B RID: 14891 RVA: 0x000F9B40 File Offset: 0x000F7D40
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.targetPosition2d = new FsmVector2
			{
				UseVariable = true
			};
			this.targetPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.rotationOffset = 0f;
			this.debug = false;
			this.speed = 5f;
			this.finishTolerance = 1f;
			this.finishEvent = null;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x000F9BC8 File Offset: 0x000F7DC8
		public override void OnEnter()
		{
			this.previousGo = null;
		}

		// Token: 0x06003A2D RID: 14893 RVA: 0x000F9BD4 File Offset: 0x000F7DD4
		public override void OnLateUpdate()
		{
			this.DoSmoothLookAt();
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x000F9BDC File Offset: 0x000F7DDC
		private void DoSmoothLookAt()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			GameObject value = this.targetObject.Value;
			if (this.previousGo != ownerDefaultTarget)
			{
				this.lastRotation = ownerDefaultTarget.transform.rotation;
				this.desiredRotation = this.lastRotation;
				this.previousGo = ownerDefaultTarget;
			}
			Vector3 vector = new Vector3(this.targetPosition2d.Value.x, this.targetPosition2d.Value.y, 0f);
			if (!this.targetPosition.IsNone)
			{
				vector += this.targetPosition.Value;
			}
			if (value != null)
			{
				vector = value.transform.position;
				Vector3 a = Vector3.zero;
				if (!this.targetPosition.IsNone)
				{
					a += this.targetPosition.Value;
				}
				if (!this.targetPosition2d.IsNone)
				{
					a.x += this.targetPosition2d.Value.x;
					a.y += this.targetPosition2d.Value.y;
				}
				if (!this.targetPosition2d.IsNone || !this.targetPosition.IsNone)
				{
					vector += value.transform.TransformPoint(this.targetPosition2d.Value);
				}
			}
			Vector3 vector2 = vector - ownerDefaultTarget.transform.position;
			vector2.Normalize();
			float num = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
			this.desiredRotation = Quaternion.Euler(0f, 0f, num - this.rotationOffset.Value);
			this.lastRotation = Quaternion.Slerp(this.lastRotation, this.desiredRotation, this.speed.Value * Time.deltaTime);
			ownerDefaultTarget.transform.rotation = this.lastRotation;
			if (this.debug.Value)
			{
				Debug.DrawLine(ownerDefaultTarget.transform.position, vector, Color.grey);
			}
			if (this.finishEvent != null)
			{
				float f = Vector3.Angle(this.desiredRotation.eulerAngles, this.lastRotation.eulerAngles);
				if (Mathf.Abs(f) <= this.finishTolerance.Value)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
		}

		// Token: 0x04002BEB RID: 11243
		[RequiredField]
		[Tooltip("The GameObject to rotate to face a target.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BEC RID: 11244
		[Tooltip("A target GameObject.")]
		public FsmGameObject targetObject;

		// Token: 0x04002BED RID: 11245
		[Tooltip("A target position. If a Target Object is defined, this is used as a local offset.")]
		public FsmVector2 targetPosition2d;

		// Token: 0x04002BEE RID: 11246
		[Tooltip("A target position. If a Target Object is defined, this is used as a local offset.")]
		public FsmVector3 targetPosition;

		// Token: 0x04002BEF RID: 11247
		[Tooltip("Set the GameObject starting offset. In degrees. 0 if your object is facing right, 180 if facing left etc...")]
		public FsmFloat rotationOffset;

		// Token: 0x04002BF0 RID: 11248
		[HasFloatSlider(0.5f, 15f)]
		[Tooltip("How fast the look at moves.")]
		public FsmFloat speed;

		// Token: 0x04002BF1 RID: 11249
		[Tooltip("Draw a line in the Scene View to the look at position.")]
		public FsmBool debug;

		// Token: 0x04002BF2 RID: 11250
		[Tooltip("If the angle to the target is less than this, send the Finish Event below. Measured in degrees.")]
		public FsmFloat finishTolerance;

		// Token: 0x04002BF3 RID: 11251
		[Tooltip("Event to send if the angle to target is less than the Finish Tolerance.")]
		public FsmEvent finishEvent;

		// Token: 0x04002BF4 RID: 11252
		private GameObject previousGo;

		// Token: 0x04002BF5 RID: 11253
		private Quaternion lastRotation;

		// Token: 0x04002BF6 RID: 11254
		private Quaternion desiredRotation;
	}
}
