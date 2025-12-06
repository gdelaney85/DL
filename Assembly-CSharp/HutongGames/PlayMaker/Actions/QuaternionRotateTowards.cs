using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B5 RID: 1973
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Rotates a rotation from towards to. This is essentially the same as Quaternion.Slerp but instead the function will ensure that the angular speed never exceeds maxDegreesDelta. Negative values of maxDegreesDelta pushes the rotation away from to.")]
	public class QuaternionRotateTowards : QuaternionBaseAction
	{
		// Token: 0x06003AE4 RID: 15076 RVA: 0x000FC088 File Offset: 0x000FA288
		public override void Reset()
		{
			this.fromQuaternion = new FsmQuaternion
			{
				UseVariable = true
			};
			this.toQuaternion = new FsmQuaternion
			{
				UseVariable = true
			};
			this.maxDegreesDelta = 10f;
			this.storeResult = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x000FC0E4 File Offset: 0x000FA2E4
		public override void OnEnter()
		{
			this.DoQuatRotateTowards();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x000FC100 File Offset: 0x000FA300
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatRotateTowards();
			}
		}

		// Token: 0x06003AE7 RID: 15079 RVA: 0x000FC114 File Offset: 0x000FA314
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatRotateTowards();
			}
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x000FC128 File Offset: 0x000FA328
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatRotateTowards();
			}
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x000FC13C File Offset: 0x000FA33C
		private void DoQuatRotateTowards()
		{
			this.storeResult.Value = Quaternion.RotateTowards(this.fromQuaternion.Value, this.toQuaternion.Value, this.maxDegreesDelta.Value);
		}

		// Token: 0x04002C7D RID: 11389
		[Tooltip("From Quaternion.")]
		[RequiredField]
		public FsmQuaternion fromQuaternion;

		// Token: 0x04002C7E RID: 11390
		[Tooltip("To Quaternion.")]
		[RequiredField]
		public FsmQuaternion toQuaternion;

		// Token: 0x04002C7F RID: 11391
		[RequiredField]
		[Tooltip("The angular speed never exceeds maxDegreesDelta. Negative values of maxDegreesDelta pushes the rotation away from to.")]
		public FsmFloat maxDegreesDelta;

		// Token: 0x04002C80 RID: 11392
		[RequiredField]
		[Tooltip("Store the result in this quaternion variable.")]
		[UIHint(UIHint.Variable)]
		public FsmQuaternion storeResult;
	}
}
