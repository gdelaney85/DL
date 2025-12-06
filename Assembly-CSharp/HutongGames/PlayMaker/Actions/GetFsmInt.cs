using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E4 RID: 1764
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of an Integer Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmInt : FsmStateAction
	{
		// Token: 0x06003747 RID: 14151 RVA: 0x000EF5BC File Offset: 0x000ED7BC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x000EF5DC File Offset: 0x000ED7DC
		public override void OnEnter()
		{
			this.DoGetFsmInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x000EF5F8 File Offset: 0x000ED7F8
		public override void OnUpdate()
		{
			this.DoGetFsmInt();
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000EF600 File Offset: 0x000ED800
		private void DoGetFsmInt()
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
			FsmInt fsmInt = this.fsm.FsmVariables.GetFsmInt(this.variableName.Value);
			if (fsmInt == null)
			{
				return;
			}
			this.storeValue.Value = fsmInt.Value;
		}

		// Token: 0x04002889 RID: 10377
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400288A RID: 10378
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x0400288B RID: 10379
		[UIHint(UIHint.FsmInt)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x0400288C RID: 10380
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeValue;

		// Token: 0x0400288D RID: 10381
		public bool everyFrame;

		// Token: 0x0400288E RID: 10382
		private GameObject goLastFrame;

		// Token: 0x0400288F RID: 10383
		private PlayMakerFSM fsm;
	}
}
