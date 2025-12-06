using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F4 RID: 2036
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[Tooltip("Set the value of a Game Object Variable in another FSM. Accept null reference")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetFsmGameObject : FsmStateAction
	{
		// Token: 0x06003C07 RID: 15367 RVA: 0x000FFF98 File Offset: 0x000FE198
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x000FFFC0 File Offset: 0x000FE1C0
		public override void OnEnter()
		{
			this.DoSetFsmGameObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x000FFFDC File Offset: 0x000FE1DC
		private void DoSetFsmGameObject()
		{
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
				return;
			}
			FsmGameObject fsmGameObject = this.fsm.FsmVariables.FindFsmGameObject(this.variableName.Value);
			if (fsmGameObject != null)
			{
				fsmGameObject.Value = ((this.setValue != null) ? this.setValue.Value : null);
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x001000DC File Offset: 0x000FE2DC
		public override void OnUpdate()
		{
			this.DoSetFsmGameObject();
		}

		// Token: 0x04002DA3 RID: 11683
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002DA4 RID: 11684
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002DA5 RID: 11685
		[RequiredField]
		[UIHint(UIHint.FsmGameObject)]
		[Tooltip("The name of the FSM variable.")]
		public FsmString variableName;

		// Token: 0x04002DA6 RID: 11686
		[Tooltip("Set the value of the variable.")]
		public FsmGameObject setValue;

		// Token: 0x04002DA7 RID: 11687
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002DA8 RID: 11688
		private GameObject goLastFrame;

		// Token: 0x04002DA9 RID: 11689
		private string fsmNameLastFrame;

		// Token: 0x04002DAA RID: 11690
		private PlayMakerFSM fsm;
	}
}
