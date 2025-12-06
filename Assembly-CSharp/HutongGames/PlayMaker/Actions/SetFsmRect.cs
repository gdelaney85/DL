using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F9 RID: 2041
	[Tooltip("Set the value of a Rect Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmRect : FsmStateAction
	{
		// Token: 0x06003C20 RID: 15392 RVA: 0x001006B4 File Offset: 0x000FE8B4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x001006EC File Offset: 0x000FE8EC
		public override void OnEnter()
		{
			this.DoSetFsmBool();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x00100708 File Offset: 0x000FE908
		private void DoSetFsmBool()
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
			FsmRect fsmRect = this.fsm.FsmVariables.GetFsmRect(this.variableName.Value);
			if (fsmRect != null)
			{
				fsmRect.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x0010081C File Offset: 0x000FEA1C
		public override void OnUpdate()
		{
			this.DoSetFsmBool();
		}

		// Token: 0x04002DCB RID: 11723
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DCC RID: 11724
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002DCD RID: 11725
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmRect)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002DCE RID: 11726
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmRect setValue;

		// Token: 0x04002DCF RID: 11727
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DD0 RID: 11728
		private GameObject goLastFrame;

		// Token: 0x04002DD1 RID: 11729
		private string fsmNameLastFrame;

		// Token: 0x04002DD2 RID: 11730
		private PlayMakerFSM fsm;
	}
}
