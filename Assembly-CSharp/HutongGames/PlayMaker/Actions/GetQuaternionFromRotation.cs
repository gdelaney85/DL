using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A9 RID: 1961
	[Tooltip("Creates a rotation which rotates from fromDirection to toDirection. Usually you use this to rotate a transform so that one of its axes eg. the y-axis - follows a target direction toDirection in world space.")]
	[ActionCategory(ActionCategory.Quaternion)]
	public class GetQuaternionFromRotation : QuaternionBaseAction
	{
		// Token: 0x06003A9C RID: 15004 RVA: 0x000FB6B4 File Offset: 0x000F98B4
		public override void Reset()
		{
			this.fromDirection = null;
			this.toDirection = null;
			this.result = null;
			this.everyFrame = false;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x000FB6DC File Offset: 0x000F98DC
		public override void OnEnter()
		{
			this.DoQuatFromRotation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x000FB6F8 File Offset: 0x000F98F8
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatFromRotation();
			}
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x000FB70C File Offset: 0x000F990C
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatFromRotation();
			}
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x000FB720 File Offset: 0x000F9920
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatFromRotation();
			}
		}

		// Token: 0x06003AA1 RID: 15009 RVA: 0x000FB734 File Offset: 0x000F9934
		private void DoQuatFromRotation()
		{
			this.result.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
		}

		// Token: 0x04002C58 RID: 11352
		[Tooltip("the 'from' direction")]
		[RequiredField]
		public FsmVector3 fromDirection;

		// Token: 0x04002C59 RID: 11353
		[RequiredField]
		[Tooltip("the 'to' direction")]
		public FsmVector3 toDirection;

		// Token: 0x04002C5A RID: 11354
		[Tooltip("the resulting quaternion")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmQuaternion result;
	}
}
