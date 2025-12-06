using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F1 RID: 2033
	[Tooltip("Set the value of a Color Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmColor : FsmStateAction
	{
		// Token: 0x06003BF8 RID: 15352 RVA: 0x000FFB78 File Offset: 0x000FDD78
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x000FFB98 File Offset: 0x000FDD98
		public override void OnEnter()
		{
			this.DoSetFsmColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x000FFBB4 File Offset: 0x000FDDB4
		private void DoSetFsmColor()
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
			FsmColor fsmColor = this.fsm.FsmVariables.GetFsmColor(this.variableName.Value);
			if (fsmColor != null)
			{
				fsmColor.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x000FFCC8 File Offset: 0x000FDEC8
		public override void OnUpdate()
		{
			this.DoSetFsmColor();
		}

		// Token: 0x04002D8B RID: 11659
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D8C RID: 11660
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002D8D RID: 11661
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		[UIHint(UIHint.FsmColor)]
		public FsmString variableName;

		// Token: 0x04002D8E RID: 11662
		[Tooltip("Set the value of the variable.")]
		[RequiredField]
		public FsmColor setValue;

		// Token: 0x04002D8F RID: 11663
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002D90 RID: 11664
		private GameObject goLastFrame;

		// Token: 0x04002D91 RID: 11665
		private string fsmNameLastFrame;

		// Token: 0x04002D92 RID: 11666
		private PlayMakerFSM fsm;
	}
}
