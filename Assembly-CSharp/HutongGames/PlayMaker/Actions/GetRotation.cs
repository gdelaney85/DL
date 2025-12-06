using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070C RID: 1804
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Gets the Rotation of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	public class GetRotation : FsmStateAction
	{
		// Token: 0x060037F8 RID: 14328 RVA: 0x000F1468 File Offset: 0x000EF668
		public override void Reset()
		{
			this.gameObject = null;
			this.quaternion = null;
			this.vector = null;
			this.xAngle = null;
			this.yAngle = null;
			this.zAngle = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x000F14B0 File Offset: 0x000EF6B0
		public override void OnEnter()
		{
			this.DoGetRotation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x000F14CC File Offset: 0x000EF6CC
		public override void OnUpdate()
		{
			this.DoGetRotation();
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x000F14D4 File Offset: 0x000EF6D4
		private void DoGetRotation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.space == Space.World)
			{
				this.quaternion.Value = ownerDefaultTarget.transform.rotation;
				Vector3 eulerAngles = ownerDefaultTarget.transform.eulerAngles;
				this.vector.Value = eulerAngles;
				this.xAngle.Value = eulerAngles.x;
				this.yAngle.Value = eulerAngles.y;
				this.zAngle.Value = eulerAngles.z;
			}
			else
			{
				Vector3 localEulerAngles = ownerDefaultTarget.transform.localEulerAngles;
				this.quaternion.Value = Quaternion.Euler(localEulerAngles);
				this.vector.Value = localEulerAngles;
				this.xAngle.Value = localEulerAngles.x;
				this.yAngle.Value = localEulerAngles.y;
				this.zAngle.Value = localEulerAngles.z;
			}
		}

		// Token: 0x0400293A RID: 10554
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400293B RID: 10555
		[UIHint(UIHint.Variable)]
		public FsmQuaternion quaternion;

		// Token: 0x0400293C RID: 10556
		[UIHint(UIHint.Variable)]
		[Title("Euler Angles")]
		public FsmVector3 vector;

		// Token: 0x0400293D RID: 10557
		[UIHint(UIHint.Variable)]
		public FsmFloat xAngle;

		// Token: 0x0400293E RID: 10558
		[UIHint(UIHint.Variable)]
		public FsmFloat yAngle;

		// Token: 0x0400293F RID: 10559
		[UIHint(UIHint.Variable)]
		public FsmFloat zAngle;

		// Token: 0x04002940 RID: 10560
		public Space space;

		// Token: 0x04002941 RID: 10561
		public bool everyFrame;
	}
}
