using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000837 RID: 2103
	[Tooltip("Action version of Unity's Smooth Follow script.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SmoothFollowAction : FsmStateAction
	{
		// Token: 0x06003D2F RID: 15663 RVA: 0x001039B0 File Offset: 0x00101BB0
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.distance = 10f;
			this.height = 5f;
			this.heightDamping = 2f;
			this.rotationDamping = 3f;
		}

		// Token: 0x06003D30 RID: 15664 RVA: 0x00103A0C File Offset: 0x00101C0C
		public override void OnLateUpdate()
		{
			if (this.targetObject.Value == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.cachedObject != ownerDefaultTarget)
			{
				this.cachedObject = ownerDefaultTarget;
				this.myTransform = ownerDefaultTarget.transform;
			}
			if (this.cachedTarget != this.targetObject.Value)
			{
				this.cachedTarget = this.targetObject.Value;
				this.targetTransform = this.cachedTarget.transform;
			}
			float y = this.targetTransform.eulerAngles.y;
			float b = this.targetTransform.position.y + this.height.Value;
			float num = this.myTransform.eulerAngles.y;
			float num2 = this.myTransform.position.y;
			num = Mathf.LerpAngle(num, y, this.rotationDamping.Value * Time.deltaTime);
			num2 = Mathf.Lerp(num2, b, this.heightDamping.Value * Time.deltaTime);
			Quaternion rotation = Quaternion.Euler(0f, num, 0f);
			this.myTransform.position = this.targetTransform.position;
			this.myTransform.position -= rotation * Vector3.forward * this.distance.Value;
			this.myTransform.position = new Vector3(this.myTransform.position.x, num2, this.myTransform.position.z);
			this.myTransform.LookAt(this.targetTransform);
		}

		// Token: 0x04002EBB RID: 11963
		[RequiredField]
		[Tooltip("The game object to control. E.g. The camera.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002EBC RID: 11964
		[Tooltip("The GameObject to follow.")]
		public FsmGameObject targetObject;

		// Token: 0x04002EBD RID: 11965
		[RequiredField]
		[Tooltip("The distance in the x-z plane to the target.")]
		public FsmFloat distance;

		// Token: 0x04002EBE RID: 11966
		[Tooltip("The height we want the camera to be above the target")]
		[RequiredField]
		public FsmFloat height;

		// Token: 0x04002EBF RID: 11967
		[RequiredField]
		[Tooltip("How much to dampen height movement.")]
		public FsmFloat heightDamping;

		// Token: 0x04002EC0 RID: 11968
		[Tooltip("How much to dampen rotation changes.")]
		[RequiredField]
		public FsmFloat rotationDamping;

		// Token: 0x04002EC1 RID: 11969
		private GameObject cachedObject;

		// Token: 0x04002EC2 RID: 11970
		private Transform myTransform;

		// Token: 0x04002EC3 RID: 11971
		private GameObject cachedTarget;

		// Token: 0x04002EC4 RID: 11972
		private Transform targetTransform;
	}
}
