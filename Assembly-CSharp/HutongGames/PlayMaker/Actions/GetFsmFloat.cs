using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E2 RID: 1762
	[Tooltip("Get the value of a Float Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmFloat : FsmStateAction
	{
		// Token: 0x0600373D RID: 14141 RVA: 0x000EF3C0 File Offset: 0x000ED5C0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x000EF3E0 File Offset: 0x000ED5E0
		public override void OnEnter()
		{
			this.DoGetFsmFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x000EF3FC File Offset: 0x000ED5FC
		public override void OnUpdate()
		{
			this.DoGetFsmFloat();
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x000EF404 File Offset: 0x000ED604
		private void DoGetFsmFloat()
		{
			if (this.storeValue.IsNone)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.goLastFrame)
			{
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
				this.goLastFrame = ownerDefaultTarget;
			}
			if (this.fsm == null)
			{
				return;
			}
			FsmFloat fsmFloat = this.fsm.FsmVariables.GetFsmFloat(this.variableName.Value);
			if (fsmFloat == null)
			{
				return;
			}
			this.storeValue.Value = fsmFloat.Value;
		}

		// Token: 0x0400287B RID: 10363
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400287C RID: 10364
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x0400287D RID: 10365
		[RequiredField]
		[UIHint(UIHint.FsmFloat)]
		public FsmString variableName;

		// Token: 0x0400287E RID: 10366
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeValue;

		// Token: 0x0400287F RID: 10367
		public bool everyFrame;

		// Token: 0x04002880 RID: 10368
		private GameObject goLastFrame;

		// Token: 0x04002881 RID: 10369
		private PlayMakerFSM fsm;
	}
}
