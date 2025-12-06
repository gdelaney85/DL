using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E3 RID: 1763
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[Tooltip("Get the value of a Game Object Variable from another FSM.")]
	public class GetFsmGameObject : FsmStateAction
	{
		// Token: 0x06003742 RID: 14146 RVA: 0x000EF4C0 File Offset: 0x000ED6C0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x000EF4E0 File Offset: 0x000ED6E0
		public override void OnEnter()
		{
			this.DoGetFsmGameObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x000EF4FC File Offset: 0x000ED6FC
		public override void OnUpdate()
		{
			this.DoGetFsmGameObject();
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x000EF504 File Offset: 0x000ED704
		private void DoGetFsmGameObject()
		{
			if (this.storeValue == null)
			{
				return;
			}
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
			if (this.fsm == null)
			{
				return;
			}
			FsmGameObject fsmGameObject = this.fsm.FsmVariables.GetFsmGameObject(this.variableName.Value);
			if (fsmGameObject == null)
			{
				return;
			}
			this.storeValue.Value = fsmGameObject.Value;
		}

		// Token: 0x04002882 RID: 10370
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002883 RID: 10371
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x04002884 RID: 10372
		[UIHint(UIHint.FsmGameObject)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002885 RID: 10373
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeValue;

		// Token: 0x04002886 RID: 10374
		public bool everyFrame;

		// Token: 0x04002887 RID: 10375
		private GameObject goLastFrame;

		// Token: 0x04002888 RID: 10376
		private PlayMakerFSM fsm;
	}
}
