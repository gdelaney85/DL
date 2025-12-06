using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E0 RID: 1760
	[Tooltip("Get the value of a Color Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmColor : FsmStateAction
	{
		// Token: 0x06003733 RID: 14131 RVA: 0x000EF1C8 File Offset: 0x000ED3C8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x000EF1E8 File Offset: 0x000ED3E8
		public override void OnEnter()
		{
			this.DoGetFsmColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x000EF204 File Offset: 0x000ED404
		public override void OnUpdate()
		{
			this.DoGetFsmColor();
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x000EF20C File Offset: 0x000ED40C
		private void DoGetFsmColor()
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
			FsmColor fsmColor = this.fsm.FsmVariables.GetFsmColor(this.variableName.Value);
			if (fsmColor == null)
			{
				return;
			}
			this.storeValue.Value = fsmColor.Value;
		}

		// Token: 0x0400286D RID: 10349
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400286E RID: 10350
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x0400286F RID: 10351
		[UIHint(UIHint.FsmColor)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002870 RID: 10352
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor storeValue;

		// Token: 0x04002871 RID: 10353
		public bool everyFrame;

		// Token: 0x04002872 RID: 10354
		private GameObject goLastFrame;

		// Token: 0x04002873 RID: 10355
		private PlayMakerFSM fsm;
	}
}
