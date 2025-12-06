using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E5 RID: 1765
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Material Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmMaterial : FsmStateAction
	{
		// Token: 0x0600374C RID: 14156 RVA: 0x000EF6B8 File Offset: 0x000ED8B8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000EF6F0 File Offset: 0x000ED8F0
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000EF70C File Offset: 0x000ED90C
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000EF714 File Offset: 0x000ED914
		private void DoGetFsmVariable()
		{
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
			if (this.fsm == null || this.storeValue == null)
			{
				return;
			}
			FsmMaterial fsmMaterial = this.fsm.FsmVariables.GetFsmMaterial(this.variableName.Value);
			if (fsmMaterial != null)
			{
				this.storeValue.Value = fsmMaterial.Value;
			}
		}

		// Token: 0x04002890 RID: 10384
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002891 RID: 10385
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002892 RID: 10386
		[UIHint(UIHint.FsmMaterial)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002893 RID: 10387
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmMaterial storeValue;

		// Token: 0x04002894 RID: 10388
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002895 RID: 10389
		private GameObject goLastFrame;

		// Token: 0x04002896 RID: 10390
		protected PlayMakerFSM fsm;
	}
}
