using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B1 RID: 1969
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Inverse a quaternion")]
	public class QuaternionInverse : QuaternionBaseAction
	{
		// Token: 0x06003AC8 RID: 15048 RVA: 0x000FBB98 File Offset: 0x000F9D98
		public override void Reset()
		{
			this.rotation = null;
			this.result = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000FBBB8 File Offset: 0x000F9DB8
		public override void OnEnter()
		{
			this.DoQuatInverse();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000FBBD4 File Offset: 0x000F9DD4
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatInverse();
			}
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000FBBE8 File Offset: 0x000F9DE8
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatInverse();
			}
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x000FBBFC File Offset: 0x000F9DFC
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatInverse();
			}
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x000FBC10 File Offset: 0x000F9E10
		private void DoQuatInverse()
		{
			this.result.Value = Quaternion.Inverse(this.rotation.Value);
		}

		// Token: 0x04002C71 RID: 11377
		[Tooltip("the rotation")]
		[RequiredField]
		public FsmQuaternion rotation;

		// Token: 0x04002C72 RID: 11378
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the inverse of the rotation variable.")]
		public FsmQuaternion result;
	}
}
