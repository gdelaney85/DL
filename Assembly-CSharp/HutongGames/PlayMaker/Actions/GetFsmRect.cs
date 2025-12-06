using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E8 RID: 1768
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Rect Variable from another FSM.")]
	public class GetFsmRect : FsmStateAction
	{
		// Token: 0x0600375B RID: 14171 RVA: 0x000EF9E8 File Offset: 0x000EDBE8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x000EFA20 File Offset: 0x000EDC20
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000EFA3C File Offset: 0x000EDC3C
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000EFA44 File Offset: 0x000EDC44
		private void DoGetFsmVariable()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.goLastFrame)
			{
				this.goLastFrame = ownerDefaultTarget;
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
			}
			if (this.fsm == null || this.storeValue == null)
			{
				return;
			}
			FsmRect fsmRect = this.fsm.FsmVariables.GetFsmRect(this.variableName.Value);
			if (fsmRect != null)
			{
				this.storeValue.Value = fsmRect.Value;
			}
		}

		// Token: 0x040028A5 RID: 10405
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028A6 RID: 10406
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040028A7 RID: 10407
		[UIHint(UIHint.FsmRect)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040028A8 RID: 10408
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmRect storeValue;

		// Token: 0x040028A9 RID: 10409
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028AA RID: 10410
		private GameObject goLastFrame;

		// Token: 0x040028AB RID: 10411
		protected PlayMakerFSM fsm;
	}
}
