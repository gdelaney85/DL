using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000736 RID: 1846
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Rotates a Game Object so its forward vector points at a Target. The Target can be specified as a GameObject or a world Position. If you specify both, then Position specifies a local offset from the target object's Position.")]
	public class LookAt : FsmStateAction
	{
		// Token: 0x060038AB RID: 14507 RVA: 0x000F33A4 File Offset: 0x000F15A4
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.targetPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.upVector = new FsmVector3
			{
				UseVariable = true
			};
			this.keepVertical = true;
			this.debug = false;
			this.debugLineColor = Color.yellow;
			this.everyFrame = true;
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000F3418 File Offset: 0x000F1618
		public override void OnEnter()
		{
			this.DoLookAt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x000F3434 File Offset: 0x000F1634
		public override void OnLateUpdate()
		{
			this.DoLookAt();
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x000F343C File Offset: 0x000F163C
		private void DoLookAt()
		{
			if (!this.UpdateLookAtPosition())
			{
				return;
			}
			this.go.transform.LookAt(this.lookAtPos, (!this.upVector.IsNone) ? this.upVector.Value : Vector3.up);
			if (this.debug.Value)
			{
				Debug.DrawLine(this.go.transform.position, this.lookAtPos, this.debugLineColor.Value);
			}
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x000F34C8 File Offset: 0x000F16C8
		public bool UpdateLookAtPosition()
		{
			if (base.Fsm == null)
			{
				return false;
			}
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
				this.lookAtPos = (this.targetPosition.IsNone ? this.goTarget.transform.position : this.goTarget.transform.TransformPoint(this.targetPosition.Value));
			}
			else
			{
				this.lookAtPos = this.targetPosition.Value;
			}
			this.lookAtPosWithVertical = this.lookAtPos;
			if (this.keepVertical.Value)
			{
				this.lookAtPos.y = this.go.transform.position.y;
			}
			return true;
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x000F35F0 File Offset: 0x000F17F0
		public Vector3 GetLookAtPosition()
		{
			return this.lookAtPos;
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000F35F8 File Offset: 0x000F17F8
		public Vector3 GetLookAtPositionWithVertical()
		{
			return this.lookAtPosWithVertical;
		}

		// Token: 0x040029EB RID: 10731
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029EC RID: 10732
		[Tooltip("The GameObject to Look At.")]
		public FsmGameObject targetObject;

		// Token: 0x040029ED RID: 10733
		[Tooltip("World position to look at, or local offset from Target Object if specified.")]
		public FsmVector3 targetPosition;

		// Token: 0x040029EE RID: 10734
		[Tooltip("Rotate the GameObject to point its up direction vector in the direction hinted at by the Up Vector. See Unity Look At docs for more details.")]
		public FsmVector3 upVector;

		// Token: 0x040029EF RID: 10735
		[Tooltip("Don't rotate vertically.")]
		public FsmBool keepVertical;

		// Token: 0x040029F0 RID: 10736
		[Title("Draw Debug Line")]
		[Tooltip("Draw a debug line from the GameObject to the Target.")]
		public FsmBool debug;

		// Token: 0x040029F1 RID: 10737
		[Tooltip("Color to use for the debug line.")]
		public FsmColor debugLineColor;

		// Token: 0x040029F2 RID: 10738
		[Tooltip("Repeat every frame.")]
		public bool everyFrame = true;

		// Token: 0x040029F3 RID: 10739
		private GameObject go;

		// Token: 0x040029F4 RID: 10740
		private GameObject goTarget;

		// Token: 0x040029F5 RID: 10741
		private Vector3 lookAtPos;

		// Token: 0x040029F6 RID: 10742
		private Vector3 lookAtPosWithVertical;
	}
}
