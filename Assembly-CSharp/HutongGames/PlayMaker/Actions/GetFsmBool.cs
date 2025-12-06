using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006DF RID: 1759
	[Tooltip("Get the value of a Bool Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmBool : FsmStateAction
	{
		// Token: 0x0600372E RID: 14126 RVA: 0x000EF0CC File Offset: 0x000ED2CC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000EF0EC File Offset: 0x000ED2EC
		public override void OnEnter()
		{
			this.DoGetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000EF108 File Offset: 0x000ED308
		public override void OnUpdate()
		{
			this.DoGetFsmBool();
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000EF110 File Offset: 0x000ED310
		private void DoGetFsmBool()
		{
			if (this.storeValue == null)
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
				this.goLastFrame = ownerDefaultTarget;
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
			}
			if (this.fsm == null)
			{
				return;
			}
			FsmBool fsmBool = this.fsm.FsmVariables.GetFsmBool(this.variableName.Value);
			if (fsmBool == null)
			{
				return;
			}
			this.storeValue.Value = fsmBool.Value;
		}

		// Token: 0x04002866 RID: 10342
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002867 RID: 10343
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002868 RID: 10344
		[RequiredField]
		[UIHint(UIHint.FsmBool)]
		public FsmString variableName;

		// Token: 0x04002869 RID: 10345
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool storeValue;

		// Token: 0x0400286A RID: 10346
		public bool everyFrame;

		// Token: 0x0400286B RID: 10347
		private GameObject goLastFrame;

		// Token: 0x0400286C RID: 10348
		private PlayMakerFSM fsm;
	}
}
