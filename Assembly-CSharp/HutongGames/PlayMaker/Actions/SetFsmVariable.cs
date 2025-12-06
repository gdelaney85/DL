using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FC RID: 2044
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[Tooltip("Set the value of a variable in another FSM.")]
	public class SetFsmVariable : FsmStateAction
	{
		// Token: 0x06003C2F RID: 15407 RVA: 0x00100B04 File Offset: 0x000FED04
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = new FsmVar();
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x00100B34 File Offset: 0x000FED34
		public override void OnEnter()
		{
			this.DoSetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x00100B50 File Offset: 0x000FED50
		public override void OnUpdate()
		{
			this.DoSetFsmVariable();
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x00100B58 File Offset: 0x000FED58
		private void DoSetFsmVariable()
		{
			if (this.setValue.IsNone || string.IsNullOrEmpty(this.variableName.Value))
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.cachedGameObject || this.fsmName.Value != this.cachedFsmName)
			{
				this.targetFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
				if (this.targetFsm == null)
				{
					return;
				}
				this.cachedGameObject = ownerDefaultTarget;
				this.cachedFsmName = this.fsmName.Value;
			}
			if (this.variableName.Value != this.cachedVariableName)
			{
				this.targetVariable = this.targetFsm.FsmVariables.FindVariable(this.setValue.Type, this.variableName.Value);
				this.cachedVariableName = this.variableName.Value;
			}
			if (this.targetVariable == null)
			{
				this.LogWarning("Missing Variable: " + this.variableName.Value);
				return;
			}
			this.setValue.ApplyValueTo(this.targetVariable);
		}

		// Token: 0x04002DE3 RID: 11747
		[Tooltip("The GameObject that owns the FSM")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DE4 RID: 11748
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002DE5 RID: 11749
		[Tooltip("The name of the variable in the target FSM.")]
		public FsmString variableName;

		// Token: 0x04002DE6 RID: 11750
		[RequiredField]
		public FsmVar setValue;

		// Token: 0x04002DE7 RID: 11751
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002DE8 RID: 11752
		private PlayMakerFSM targetFsm;

		// Token: 0x04002DE9 RID: 11753
		private NamedVariable targetVariable;

		// Token: 0x04002DEA RID: 11754
		private INamedVariable sourceVariable;

		// Token: 0x04002DEB RID: 11755
		private GameObject cachedGameObject;

		// Token: 0x04002DEC RID: 11756
		private string cachedFsmName;

		// Token: 0x04002DED RID: 11757
		private string cachedVariableName;
	}
}
