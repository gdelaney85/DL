using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FE RID: 2046
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Set the value of a Vector3 Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmVector3 : FsmStateAction
	{
		// Token: 0x06003C39 RID: 15417 RVA: 0x00100E10 File Offset: 0x000FF010
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x00100E30 File Offset: 0x000FF030
		public override void OnEnter()
		{
			this.DoSetFsmVector3();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x00100E4C File Offset: 0x000FF04C
		private void DoSetFsmVector3()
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
			FsmVector3 fsmVector = this.fsm.FsmVariables.GetFsmVector3(this.variableName.Value);
			if (fsmVector != null)
			{
				fsmVector.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x00100F60 File Offset: 0x000FF160
		public override void OnUpdate()
		{
			this.DoSetFsmVector3();
		}

		// Token: 0x04002DF6 RID: 11766
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DF7 RID: 11767
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002DF8 RID: 11768
		[Tooltip("The name of the FSM variable.")]
		[UIHint(UIHint.FsmVector3)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002DF9 RID: 11769
		[RequiredField]
		[Tooltip("Set the value of the variable.")]
		public FsmVector3 setValue;

		// Token: 0x04002DFA RID: 11770
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DFB RID: 11771
		private GameObject goLastFrame;

		// Token: 0x04002DFC RID: 11772
		private string fsmNameLastFrame;

		// Token: 0x04002DFD RID: 11773
		private PlayMakerFSM fsm;
	}
}
