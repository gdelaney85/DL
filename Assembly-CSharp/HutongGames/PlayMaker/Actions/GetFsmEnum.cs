using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E1 RID: 1761
	[Tooltip("Get the value of an Enum Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmEnum : FsmStateAction
	{
		// Token: 0x06003738 RID: 14136 RVA: 0x000EF2C4 File Offset: 0x000ED4C4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x000EF2E4 File Offset: 0x000ED4E4
		public override void OnEnter()
		{
			this.DoGetFsmEnum();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x000EF300 File Offset: 0x000ED500
		public override void OnUpdate()
		{
			this.DoGetFsmEnum();
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x000EF308 File Offset: 0x000ED508
		private void DoGetFsmEnum()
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
			FsmEnum fsmEnum = this.fsm.FsmVariables.GetFsmEnum(this.variableName.Value);
			if (fsmEnum == null)
			{
				return;
			}
			this.storeValue.Value = fsmEnum.Value;
		}

		// Token: 0x04002874 RID: 10356
		[Tooltip("The target FSM")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002875 RID: 10357
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002876 RID: 10358
		[RequiredField]
		[UIHint(UIHint.FsmBool)]
		public FsmString variableName;

		// Token: 0x04002877 RID: 10359
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmEnum storeValue;

		// Token: 0x04002878 RID: 10360
		[Tooltip("Repeat every frame")]
		public bool everyFrame;

		// Token: 0x04002879 RID: 10361
		private GameObject goLastFrame;

		// Token: 0x0400287A RID: 10362
		private PlayMakerFSM fsm;
	}
}
