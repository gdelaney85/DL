using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C7 RID: 1991
	[Tooltip("Creates an FSM from a saved FSM Template.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class RunFSM : RunFSMAction
	{
		// Token: 0x06003B35 RID: 15157 RVA: 0x000FD47C File Offset: 0x000FB67C
		public override void Reset()
		{
			this.fsmTemplateControl = new FsmTemplateControl();
			this.storeID = null;
			this.runFsm = null;
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000FD498 File Offset: 0x000FB698
		public override void Awake()
		{
			if (this.fsmTemplateControl.fsmTemplate != null && Application.isPlaying)
			{
				this.runFsm = base.Fsm.CreateSubFsm(this.fsmTemplateControl);
			}
		}

		// Token: 0x06003B37 RID: 15159 RVA: 0x000FD4D4 File Offset: 0x000FB6D4
		public override void OnEnter()
		{
			if (this.runFsm == null)
			{
				base.Finish();
				return;
			}
			this.fsmTemplateControl.UpdateValues();
			this.fsmTemplateControl.ApplyOverrides(this.runFsm);
			this.runFsm.OnEnable();
			if (!this.runFsm.Started)
			{
				this.runFsm.Start();
			}
			this.storeID.Value = this.fsmTemplateControl.ID;
			this.CheckIfFinished();
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x000FD554 File Offset: 0x000FB754
		protected override void CheckIfFinished()
		{
			if (this.runFsm == null || this.runFsm.Finished)
			{
				base.Finish();
				base.Fsm.Event(this.finishEvent);
			}
		}

		// Token: 0x04002CDF RID: 11487
		public FsmTemplateControl fsmTemplateControl = new FsmTemplateControl();

		// Token: 0x04002CE0 RID: 11488
		[UIHint(UIHint.Variable)]
		public FsmInt storeID;

		// Token: 0x04002CE1 RID: 11489
		[Tooltip("Event to send when the FSM has finished (usually because it ran a Finish FSM action).")]
		public FsmEvent finishEvent;
	}
}
