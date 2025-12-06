using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007AD RID: 1965
	public abstract class QuaternionBaseAction : FsmStateAction
	{
		// Token: 0x06003AB8 RID: 15032 RVA: 0x000FB9A4 File Offset: 0x000F9BA4
		public override void Awake()
		{
			if (this.everyFrame && this.everyFrameOption == QuaternionBaseAction.everyFrameOptions.FixedUpdate)
			{
				base.Fsm.HandleFixedUpdate = true;
			}
		}

		// Token: 0x04002C64 RID: 11364
		[Tooltip("Repeat every frame. Useful if any of the values are changing.")]
		public bool everyFrame;

		// Token: 0x04002C65 RID: 11365
		[Tooltip("Defines how to perform the action when 'every Frame' is enabled.")]
		public QuaternionBaseAction.everyFrameOptions everyFrameOption;

		// Token: 0x020007AE RID: 1966
		public enum everyFrameOptions
		{
			// Token: 0x04002C67 RID: 11367
			Update,
			// Token: 0x04002C68 RID: 11368
			FixedUpdate,
			// Token: 0x04002C69 RID: 11369
			LateUpdate
		}
	}
}
