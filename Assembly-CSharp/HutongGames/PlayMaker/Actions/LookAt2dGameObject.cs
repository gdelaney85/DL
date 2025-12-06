using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000780 RID: 1920
	[Tooltip("Rotates a 2d Game Object on it's z axis so its forward vector points at a Target.")]
	[ActionCategory(ActionCategory.Transform)]
	public class LookAt2dGameObject : FsmStateAction
	{
		// Token: 0x060039E4 RID: 14820 RVA: 0x000F8660 File Offset: 0x000F6860
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.debug = false;
			this.debugLineColor = Color.green;
			this.everyFrame = true;
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x000F8694 File Offset: 0x000F6894
		public override void OnEnter()
		{
			this.DoLookAt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x000F86B0 File Offset: 0x000F68B0
		public override void OnUpdate()
		{
			this.DoLookAt();
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x000F86B8 File Offset: 0x000F68B8
		private void DoLookAt()
		{
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			this.goTarget = this.targetObject.Value;
			if (this.go == null || this.targetObject == null)
			{
				return;
			}
			Vector3 vector = this.goTarget.transform.position - this.go.transform.position;
			vector.Normalize();
			float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			this.go.transform.rotation = Quaternion.Euler(0f, 0f, num - this.rotationOffset.Value);
			if (this.debug.Value)
			{
				Debug.DrawLine(this.go.transform.position, this.goTarget.transform.position, this.debugLineColor.Value);
			}
		}

		// Token: 0x04002B8C RID: 11148
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B8D RID: 11149
		[Tooltip("The GameObject to Look At.")]
		public FsmGameObject targetObject;

		// Token: 0x04002B8E RID: 11150
		[Tooltip("Set the GameObject starting offset. In degrees. 0 if your object is facing right, 180 if facing left etc...")]
		public FsmFloat rotationOffset;

		// Token: 0x04002B8F RID: 11151
		[Title("Draw Debug Line")]
		[Tooltip("Draw a debug line from the GameObject to the Target.")]
		public FsmBool debug;

		// Token: 0x04002B90 RID: 11152
		[Tooltip("Color to use for the debug line.")]
		public FsmColor debugLineColor;

		// Token: 0x04002B91 RID: 11153
		[Tooltip("Repeat every frame.")]
		public bool everyFrame = true;

		// Token: 0x04002B92 RID: 11154
		private GameObject go;

		// Token: 0x04002B93 RID: 11155
		private GameObject goTarget;
	}
}
