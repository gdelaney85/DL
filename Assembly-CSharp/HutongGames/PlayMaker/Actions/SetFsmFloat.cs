using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F3 RID: 2035
	[Tooltip("Set the value of a Float Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmFloat : FsmStateAction
	{
		// Token: 0x06003C02 RID: 15362 RVA: 0x000FFE38 File Offset: 0x000FE038
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x000FFE58 File Offset: 0x000FE058
		public override void OnEnter()
		{
			this.DoSetFsmFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x000FFE74 File Offset: 0x000FE074
		private void DoSetFsmFloat()
		{
			if (this.setValue == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.goLastFrame || this.fsmName.Value != this.fsmNameLastFrame)
			{
				this.goLastFrame = ownerDefaultTarget;
				this.fsmNameLastFrame = this.fsmName.Value;
				this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
			}
			if (this.fsm == null)
			{
				this.LogWarning("Could not find FSM: " + this.fsmName.Value);
				return;
			}
			FsmFloat fsmFloat = this.fsm.FsmVariables.GetFsmFloat(this.variableName.Value);
			if (fsmFloat != null)
			{
				fsmFloat.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x000FFF88 File Offset: 0x000FE188
		public override void OnUpdate()
		{
			this.DoSetFsmFloat();
		}

		// Token: 0x04002D9B RID: 11675
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D9C RID: 11676
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002D9D RID: 11677
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmFloat)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002D9E RID: 11678
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmFloat setValue;

		// Token: 0x04002D9F RID: 11679
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DA0 RID: 11680
		private GameObject goLastFrame;

		// Token: 0x04002DA1 RID: 11681
		private string fsmNameLastFrame;

		// Token: 0x04002DA2 RID: 11682
		private PlayMakerFSM fsm;
	}
}
