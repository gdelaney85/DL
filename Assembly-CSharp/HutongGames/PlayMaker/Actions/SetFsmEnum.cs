using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F2 RID: 2034
	[Tooltip("Set the value of a String Variable in another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class SetFsmEnum : FsmStateAction
	{
		// Token: 0x06003BFD RID: 15357 RVA: 0x000FFCD8 File Offset: 0x000FDED8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x000FFCF8 File Offset: 0x000FDEF8
		public override void OnEnter()
		{
			this.DoSetFsmEnum();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x000FFD14 File Offset: 0x000FDF14
		private void DoSetFsmEnum()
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
			FsmEnum fsmEnum = this.fsm.FsmVariables.GetFsmEnum(this.variableName.Value);
			if (fsmEnum != null)
			{
				fsmEnum.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x000FFE28 File Offset: 0x000FE028
		public override void OnUpdate()
		{
			this.DoSetFsmEnum();
		}

		// Token: 0x04002D93 RID: 11667
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D94 RID: 11668
		[Tooltip("Optional name of FSM on Game Object.")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002D95 RID: 11669
		[Tooltip("Enum variable name needs to match the FSM variable name on Game Object.")]
		[RequiredField]
		[UIHint(UIHint.FsmEnum)]
		public FsmString variableName;

		// Token: 0x04002D96 RID: 11670
		[RequiredField]
		public FsmEnum setValue;

		// Token: 0x04002D97 RID: 11671
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002D98 RID: 11672
		private GameObject goLastFrame;

		// Token: 0x04002D99 RID: 11673
		private string fsmNameLastFrame;

		// Token: 0x04002D9A RID: 11674
		private PlayMakerFSM fsm;
	}
}
