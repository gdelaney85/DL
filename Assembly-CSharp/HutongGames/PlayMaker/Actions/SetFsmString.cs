using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FA RID: 2042
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a String Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmString : FsmStateAction
	{
		// Token: 0x06003C25 RID: 15397 RVA: 0x0010082C File Offset: 0x000FEA2C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x0010084C File Offset: 0x000FEA4C
		public override void OnEnter()
		{
			this.DoSetFsmString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x00100868 File Offset: 0x000FEA68
		private void DoSetFsmString()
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
			FsmString fsmString = this.fsm.FsmVariables.GetFsmString(this.variableName.Value);
			if (fsmString != null)
			{
				fsmString.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x0010097C File Offset: 0x000FEB7C
		public override void OnUpdate()
		{
			this.DoSetFsmString();
		}

		// Token: 0x04002DD3 RID: 11731
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DD4 RID: 11732
		[Tooltip("Optional name of FSM on Game Object.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002DD5 RID: 11733
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		[UIHint(UIHint.FsmString)]
		public FsmString variableName;

		// Token: 0x04002DD6 RID: 11734
		[Tooltip("Set the value of the variable.")]
		public FsmString setValue;

		// Token: 0x04002DD7 RID: 11735
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DD8 RID: 11736
		private GameObject goLastFrame;

		// Token: 0x04002DD9 RID: 11737
		private string fsmNameLastFrame;

		// Token: 0x04002DDA RID: 11738
		private PlayMakerFSM fsm;
	}
}
