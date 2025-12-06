using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084D RID: 2125
	[ActionCategory(ActionCategory.Input)]
	[NoActionTargets]
	[Tooltip("Transforms 2d input into a 3d world space vector. E.g., can be used to transform input from a touch joystick to a movement vector.")]
	public class TransformInputToWorldSpace : FsmStateAction
	{
		// Token: 0x06003D87 RID: 15751 RVA: 0x0010565C File Offset: 0x0010385C
		public override void Reset()
		{
			this.horizontalInput = null;
			this.verticalInput = null;
			this.multiplier = 1f;
			this.mapToPlane = TransformInputToWorldSpace.AxisPlane.XZ;
			this.storeVector = null;
			this.storeMagnitude = null;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x00105694 File Offset: 0x00103894
		public override void OnUpdate()
		{
			Vector3 a = default(Vector3);
			Vector3 a2 = default(Vector3);
			if (this.relativeTo.Value == null)
			{
				switch (this.mapToPlane)
				{
				case TransformInputToWorldSpace.AxisPlane.XZ:
					a = Vector3.forward;
					a2 = Vector3.right;
					break;
				case TransformInputToWorldSpace.AxisPlane.XY:
					a = Vector3.up;
					a2 = Vector3.right;
					break;
				case TransformInputToWorldSpace.AxisPlane.YZ:
					a = Vector3.up;
					a2 = Vector3.forward;
					break;
				}
			}
			else
			{
				Transform transform = this.relativeTo.Value.transform;
				switch (this.mapToPlane)
				{
				case TransformInputToWorldSpace.AxisPlane.XZ:
					a = transform.TransformDirection(Vector3.forward);
					a.y = 0f;
					a = a.normalized;
					a2 = new Vector3(a.z, 0f, -a.x);
					break;
				case TransformInputToWorldSpace.AxisPlane.XY:
				case TransformInputToWorldSpace.AxisPlane.YZ:
					a = Vector3.up;
					a.z = 0f;
					a = a.normalized;
					a2 = transform.TransformDirection(Vector3.right);
					break;
				}
			}
			float d = (!this.horizontalInput.IsNone) ? this.horizontalInput.Value : 0f;
			float d2 = (!this.verticalInput.IsNone) ? this.verticalInput.Value : 0f;
			Vector3 vector = d * a2 + d2 * a;
			vector *= this.multiplier.Value;
			this.storeVector.Value = vector;
			if (!this.storeMagnitude.IsNone)
			{
				this.storeMagnitude.Value = vector.magnitude;
			}
		}

		// Token: 0x04002F3F RID: 12095
		[UIHint(UIHint.Variable)]
		[Tooltip("The horizontal input.")]
		public FsmFloat horizontalInput;

		// Token: 0x04002F40 RID: 12096
		[Tooltip("The vertical input.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat verticalInput;

		// Token: 0x04002F41 RID: 12097
		[Tooltip("Input axis are reported in the range -1 to 1, this multiplier lets you set a new range.")]
		public FsmFloat multiplier;

		// Token: 0x04002F42 RID: 12098
		[Tooltip("The world plane to map the 2d input onto.")]
		[RequiredField]
		public TransformInputToWorldSpace.AxisPlane mapToPlane;

		// Token: 0x04002F43 RID: 12099
		[Tooltip("Make the result relative to a GameObject, typically the main camera.")]
		public FsmGameObject relativeTo;

		// Token: 0x04002F44 RID: 12100
		[Tooltip("Store the direction vector.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector;

		// Token: 0x04002F45 RID: 12101
		[Tooltip("Store the length of the direction vector.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeMagnitude;

		// Token: 0x0200084E RID: 2126
		public enum AxisPlane
		{
			// Token: 0x04002F47 RID: 12103
			XZ,
			// Token: 0x04002F48 RID: 12104
			XY,
			// Token: 0x04002F49 RID: 12105
			YZ
		}
	}
}
