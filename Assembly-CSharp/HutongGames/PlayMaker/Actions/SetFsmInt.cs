using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F5 RID: 2037
	[Tooltip("Set the value of an Integer Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmInt : FsmStateAction
	{
		// Token: 0x06003C0C RID: 15372 RVA: 0x001000EC File Offset: 0x000FE2EC
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x0010010C File Offset: 0x000FE30C
		public override void OnEnter()
		{
			this.DoSetFsmInt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x00100128 File Offset: 0x000FE328
		private void DoSetFsmInt()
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
			FsmInt fsmInt = this.fsm.FsmVariables.GetFsmInt(this.variableName.Value);
			if (fsmInt != null)
			{
				fsmInt.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x0010023C File Offset: 0x000FE43C
		public override void OnUpdate()
		{
			this.DoSetFsmInt();
		}

		// Token: 0x04002DAB RID: 11691
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DAC RID: 11692
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002DAD RID: 11693
		[RequiredField]
		[UIHint(UIHint.FsmInt)]
		[Tooltip("The name of the FSM variable.")]
		public FsmString variableName;

		// Token: 0x04002DAE RID: 11694
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmInt setValue;

		// Token: 0x04002DAF RID: 11695
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DB0 RID: 11696
		private GameObject goLastFrame;

		// Token: 0x04002DB1 RID: 11697
		private string fsmNameLastFrame;

		// Token: 0x04002DB2 RID: 11698
		private PlayMakerFSM fsm;
	}
}
