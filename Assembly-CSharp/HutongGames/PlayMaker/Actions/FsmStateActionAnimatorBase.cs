using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005DA RID: 1498
	public abstract class FsmStateActionAnimatorBase : FsmStateAction
	{
		// Token: 0x06003309 RID: 13065
		public abstract void OnActionUpdate();

		// Token: 0x0600330A RID: 13066 RVA: 0x000DFF70 File Offset: 0x000DE170
		public override void Reset()
		{
			this.everyFrame = false;
			this.everyFrameOption = FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnUpdate;
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000DFF80 File Offset: 0x000DE180
		public override void OnPreprocess()
		{
			if (this.everyFrameOption == FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnAnimatorMove)
			{
				base.Fsm.HandleAnimatorMove = true;
			}
			if (this.everyFrameOption == FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnAnimatorIK)
			{
				base.Fsm.HandleAnimatorIK = true;
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000DFFC0 File Offset: 0x000DE1C0
		public override void OnUpdate()
		{
			if (this.everyFrameOption == FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnUpdate)
			{
				this.OnActionUpdate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000DFFF0 File Offset: 0x000DE1F0
		public override void DoAnimatorMove()
		{
			if (this.everyFrameOption == FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnAnimatorMove)
			{
				this.OnActionUpdate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x000E0018 File Offset: 0x000DE218
		public override void DoAnimatorIK(int layerIndex)
		{
			this.IklayerIndex = layerIndex;
			if (this.everyFrameOption == FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector.OnAnimatorIK)
			{
				this.OnActionUpdate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x040023E5 RID: 9189
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040023E6 RID: 9190
		[Tooltip("Select when to perform the action, during OnUpdate, OnAnimatorMove, OnAnimatorIK")]
		public FsmStateActionAnimatorBase.AnimatorFrameUpdateSelector everyFrameOption;

		// Token: 0x040023E7 RID: 9191
		protected int IklayerIndex;

		// Token: 0x020005DB RID: 1499
		public enum AnimatorFrameUpdateSelector
		{
			// Token: 0x040023E9 RID: 9193
			OnUpdate,
			// Token: 0x040023EA RID: 9194
			OnAnimatorMove,
			// Token: 0x040023EB RID: 9195
			OnAnimatorIK
		}
	}
}
