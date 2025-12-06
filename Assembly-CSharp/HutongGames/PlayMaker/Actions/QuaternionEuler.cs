using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B0 RID: 1968
	[Tooltip("Returns a rotation that rotates z degrees around the z axis, x degrees around the x axis, and y degrees around the y axis (in that order).")]
	[ActionCategory(ActionCategory.Quaternion)]
	public class QuaternionEuler : QuaternionBaseAction
	{
		// Token: 0x06003AC1 RID: 15041 RVA: 0x000FBAF8 File Offset: 0x000F9CF8
		public override void Reset()
		{
			this.eulerAngles = null;
			this.result = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x000FBB18 File Offset: 0x000F9D18
		public override void OnEnter()
		{
			this.DoQuatEuler();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x000FBB34 File Offset: 0x000F9D34
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatEuler();
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x000FBB48 File Offset: 0x000F9D48
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatEuler();
			}
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000FBB5C File Offset: 0x000F9D5C
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatEuler();
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000FBB70 File Offset: 0x000F9D70
		private void DoQuatEuler()
		{
			this.result.Value = Quaternion.Euler(this.eulerAngles.Value);
		}

		// Token: 0x04002C6F RID: 11375
		[Tooltip("The Euler angles.")]
		[RequiredField]
		public FsmVector3 eulerAngles;

		// Token: 0x04002C70 RID: 11376
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the euler angles of this quaternion variable.")]
		public FsmQuaternion result;
	}
}
