using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A8 RID: 1960
	[ActionCategory(ActionCategory.Quaternion)]
	[Tooltip("Gets a quaternion as euler angles.")]
	public class GetQuaternionEulerAngles : QuaternionBaseAction
	{
		// Token: 0x06003A95 RID: 14997 RVA: 0x000FB608 File Offset: 0x000F9808
		public override void Reset()
		{
			this.quaternion = null;
			this.eulerAngles = null;
			this.everyFrame = true;
			this.everyFrameOption = QuaternionBaseAction.everyFrameOptions.Update;
		}

		// Token: 0x06003A96 RID: 14998 RVA: 0x000FB628 File Offset: 0x000F9828
		public override void OnEnter()
		{
			this.GetQuatEuler();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x000FB644 File Offset: 0x000F9844
		public override void OnUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.Update)
			{
				this.GetQuatEuler();
			}
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x000FB658 File Offset: 0x000F9858
		public override void OnLateUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.LateUpdate)
			{
				this.GetQuatEuler();
			}
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x000FB66C File Offset: 0x000F986C
		public override void OnFixedUpdate()
		{
			if (this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				this.GetQuatEuler();
			}
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x000FB680 File Offset: 0x000F9880
		private void GetQuatEuler()
		{
			this.eulerAngles.Value = this.quaternion.Value.eulerAngles;
		}

		// Token: 0x04002C56 RID: 11350
		[Tooltip("The rotation")]
		[RequiredField]
		public FsmQuaternion quaternion;

		// Token: 0x04002C57 RID: 11351
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The euler angles of the quaternion.")]
		public FsmVector3 eulerAngles;
	}
}
