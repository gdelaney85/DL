using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B3 RID: 1971
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Creates a rotation that looks along forward with the the head upwards along upwards.")]
	public class QuaternionLookRotation : QuaternionBaseAction
	{
		// Token: 0x06003AD6 RID: 15062 RVA: 0x000FBD34 File Offset: 0x000F9F34
		public override void Reset()
		{
			this.direction = null;
			this.upVector = new FsmVector3
			{
				UseVariable = true
			};
			this.result = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x000FBD74 File Offset: 0x000F9F74
		public override void OnEnter()
		{
			this.DoQuatLookRotation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x000FBD90 File Offset: 0x000F9F90
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatLookRotation();
			}
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x000FBDA4 File Offset: 0x000F9FA4
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatLookRotation();
			}
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x000FBDB8 File Offset: 0x000F9FB8
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatLookRotation();
			}
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x000FBDCC File Offset: 0x000F9FCC
		private void DoQuatLookRotation()
		{
			if (this.upVector.IsNone)
			{
				this.result.Value = Quaternion.LookRotation(this.direction.Value, this.upVector.Value);
			}
			else
			{
				this.result.Value = Quaternion.LookRotation(this.direction.Value);
			}
		}

		// Token: 0x04002C77 RID: 11383
		[Tooltip("the rotation direction")]
		[RequiredField]
		public FsmVector3 direction;

		// Token: 0x04002C78 RID: 11384
		[Tooltip("The up direction")]
		public FsmVector3 upVector;

		// Token: 0x04002C79 RID: 11385
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the inverse of the rotation variable.")]
		[RequiredField]
		public FsmQuaternion result;
	}
}
