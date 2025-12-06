using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AF RID: 1967
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Check if two quaternions are equals or not. Takes in account inversed representations of quaternions")]
	public class QuaternionCompare : QuaternionBaseAction
	{
		// Token: 0x06003ABA RID: 15034 RVA: 0x000FB9D4 File Offset: 0x000F9BD4
		public override void Reset()
		{
			this.Quaternion1 = new FsmQuaternion
			{
				UseVariable = true
			};
			this.Quaternion2 = new FsmQuaternion
			{
				UseVariable = true
			};
			this.equal = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x000FBA28 File Offset: 0x000F9C28
		public override void OnEnter()
		{
			this.DoQuatCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x000FBA44 File Offset: 0x000F9C44
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.DoQuatCompare();
			}
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x000FBA58 File Offset: 0x000F9C58
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.DoQuatCompare();
			}
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x000FBA6C File Offset: 0x000F9C6C
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.DoQuatCompare();
			}
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x000FBA80 File Offset: 0x000F9C80
		private void DoQuatCompare()
		{
			bool flag = Mathf.Abs(Quaternion.Dot(this.Quaternion1.Value, this.Quaternion2.Value)) > 0.999999f;
			this.equal.Value = flag;
			if (flag)
			{
				base.Fsm.Event(this.equalEvent);
			}
			else
			{
				base.Fsm.Event(this.notEqualEvent);
			}
		}

		// Token: 0x04002C6A RID: 11370
		[RequiredField]
		[Tooltip("First Quaternion")]
		public FsmQuaternion Quaternion1;

		// Token: 0x04002C6B RID: 11371
		[RequiredField]
		[Tooltip("Second Quaternion")]
		public FsmQuaternion Quaternion2;

		// Token: 0x04002C6C RID: 11372
		[Tooltip("true if Quaternions are equal")]
		public FsmBool equal;

		// Token: 0x04002C6D RID: 11373
		[Tooltip("Event sent if Quaternions are equal")]
		public FsmEvent equalEvent;

		// Token: 0x04002C6E RID: 11374
		[Tooltip("Event sent if Quaternions are not equal")]
		public FsmEvent notEqualEvent;
	}
}
