using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077F RID: 1919
	[Tooltip("Rotates a 2d Game Object on it's z axis so its forward vector points at a 2d or 3d position.")]
	[ActionCategory(ActionCategory.Transform)]
	public class LookAt2d : FsmStateAction
	{
		// Token: 0x060039DF RID: 14815 RVA: 0x000F84D0 File Offset: 0x000F66D0
		public override void Reset()
		{
			this.gameObject = null;
			this.vector2Target = null;
			this.vector3Target = new FsmVector3
			{
				UseVariable = true
			};
			this.debug = false;
			this.debugLineColor = Color.green;
			this.everyFrame = true;
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x000F8524 File Offset: 0x000F6724
		public override void OnEnter()
		{
			this.DoLookAt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000F8540 File Offset: 0x000F6740
		public override void OnUpdate()
		{
			this.DoLookAt();
		}

		// Token: 0x060039E2 RID: 14818 RVA: 0x000F8548 File Offset: 0x000F6748
		private void DoLookAt()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector = new Vector3(this.vector2Target.Value.x, this.vector2Target.Value.y, 0f);
			if (!this.vector3Target.IsNone)
			{
				vector += this.vector3Target.Value;
			}
			Vector3 vector2 = vector - ownerDefaultTarget.transform.position;
			vector2.Normalize();
			float num = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
			ownerDefaultTarget.transform.rotation = Quaternion.Euler(0f, 0f, num - this.rotationOffset.Value);
			if (this.debug.Value)
			{
				Debug.DrawLine(ownerDefaultTarget.transform.position, vector, this.debugLineColor.Value);
			}
		}

		// Token: 0x04002B85 RID: 11141
		[RequiredField]
		[Tooltip("The GameObject to rotate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B86 RID: 11142
		[Tooltip("The 2d position to Look At.")]
		public FsmVector2 vector2Target;

		// Token: 0x04002B87 RID: 11143
		[Tooltip("The 3d position to Look At. If not set to none, will be added to the 2d target")]
		public FsmVector3 vector3Target;

		// Token: 0x04002B88 RID: 11144
		[Tooltip("Set the GameObject starting offset. In degrees. 0 if your object is facing right, 180 if facing left etc...")]
		public FsmFloat rotationOffset;

		// Token: 0x04002B89 RID: 11145
		[Tooltip("Draw a debug line from the GameObject to the Target.")]
		[Title("Draw Debug Line")]
		public FsmBool debug;

		// Token: 0x04002B8A RID: 11146
		[Tooltip("Color to use for the debug line.")]
		public FsmColor debugLineColor;

		// Token: 0x04002B8B RID: 11147
		[Tooltip("Repeat every frame.")]
		public bool everyFrame = true;
	}
}
