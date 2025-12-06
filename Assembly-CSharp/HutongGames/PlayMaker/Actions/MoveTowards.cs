using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073E RID: 1854
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Moves a Game Object towards a Target. Optionally sends an event when successful. The Target can be specified as a Game Object or a world Position. If you specify both, then the Position is used as a local offset from the Object's Position.")]
	public class MoveTowards : FsmStateAction
	{
		// Token: 0x060038D3 RID: 14547 RVA: 0x000F42B4 File Offset: 0x000F24B4
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.maxSpeed = 10f;
			this.finishDistance = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000F42EC File Offset: 0x000F24EC
		public override void OnUpdate()
		{
			this.DoMoveTowards();
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000F42F4 File Offset: 0x000F24F4
		private void DoMoveTowards()
		{
			if (!this.UpdateTargetPos())
			{
				return;
			}
			this.go.transform.position = Vector3.MoveTowards(this.go.transform.position, this.targetPos, this.maxSpeed.Value * Time.deltaTime);
			float magnitude = (this.go.transform.position - this.targetPos).magnitude;
			if (magnitude < this.finishDistance.Value)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
			}
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000F4398 File Offset: 0x000F2598
		public bool UpdateTargetPos()
		{
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				return false;
			}
			this.goTarget = this.targetObject.Value;
			if (this.goTarget == null && this.targetPosition.IsNone)
			{
				return false;
			}
			if (this.goTarget != null)
			{
				this.targetPos = (this.targetPosition.IsNone ? this.goTarget.transform.position : this.goTarget.transform.TransformPoint(this.targetPosition.Value));
			}
			else
			{
				this.targetPos = this.targetPosition.Value;
			}
			this.targetPosWithVertical = this.targetPos;
			if (this.ignoreVertical.Value)
			{
				this.targetPos.y = this.go.transform.position.y;
			}
			return true;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x000F44B0 File Offset: 0x000F26B0
		public Vector3 GetTargetPos()
		{
			return this.targetPos;
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x000F44B8 File Offset: 0x000F26B8
		public Vector3 GetTargetPosWithVertical()
		{
			return this.targetPosWithVertical;
		}

		// Token: 0x04002A2D RID: 10797
		[RequiredField]
		[Tooltip("The GameObject to Move")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002A2E RID: 10798
		[Tooltip("A target GameObject to move towards. Or use a world Target Position below.")]
		public FsmGameObject targetObject;

		// Token: 0x04002A2F RID: 10799
		[Tooltip("A world position if no Target Object. Otherwise used as a local offset from the Target Object.")]
		public FsmVector3 targetPosition;

		// Token: 0x04002A30 RID: 10800
		[Tooltip("Ignore any height difference in the target.")]
		public FsmBool ignoreVertical;

		// Token: 0x04002A31 RID: 10801
		[HasFloatSlider(0f, 20f)]
		[Tooltip("The maximum movement speed. HINT: You can make this a variable to change it over time.")]
		public FsmFloat maxSpeed;

		// Token: 0x04002A32 RID: 10802
		[Tooltip("Distance at which the move is considered finished, and the Finish Event is sent.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat finishDistance;

		// Token: 0x04002A33 RID: 10803
		[Tooltip("Event to send when the Finish Distance is reached.")]
		public FsmEvent finishEvent;

		// Token: 0x04002A34 RID: 10804
		private GameObject go;

		// Token: 0x04002A35 RID: 10805
		private GameObject goTarget;

		// Token: 0x04002A36 RID: 10806
		private Vector3 targetPos;

		// Token: 0x04002A37 RID: 10807
		private Vector3 targetPosWithVertical;
	}
}
