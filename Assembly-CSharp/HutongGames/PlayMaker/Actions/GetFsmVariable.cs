using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EC RID: 1772
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a variable in another FSM and store it in a variable of the same name in this FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmVariable : FsmStateAction
	{
		// Token: 0x0600376F RID: 14191 RVA: 0x000EFE1C File Offset: 0x000EE01C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = new FsmVar();
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x000EFE4C File Offset: 0x000EE04C
		public override void OnEnter()
		{
			this.InitFsmVar();
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x000EFE6C File Offset: 0x000EE06C
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000EFE74 File Offset: 0x000EE074
		private void InitFsmVar()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.cachedGO)
			{
				this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
				this.sourceVariable = this.sourceFsm.FsmVariables.GetVariable(this.storeValue.variableName);
				this.targetVariable = base.Fsm.Variables.GetVariable(this.storeValue.variableName);
				this.storeValue.Type = this.targetVariable.VariableType;
				if (!string.IsNullOrEmpty(this.storeValue.variableName) && this.sourceVariable == null)
				{
					this.LogWarning("Missing Variable: " + this.storeValue.variableName);
				}
				this.cachedGO = ownerDefaultTarget;
			}
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x000EFF64 File Offset: 0x000EE164
		private void DoGetFsmVariable()
		{
			if (this.storeValue.IsNone)
			{
				return;
			}
			this.InitFsmVar();
			this.storeValue.GetValueFrom(this.sourceVariable);
			this.storeValue.ApplyValueTo(this.targetVariable);
		}

		// Token: 0x040028C0 RID: 10432
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028C1 RID: 10433
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040028C2 RID: 10434
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[HideTypeFilter]
		[Tooltip("Store the value of the FsmVariable")]
		public FsmVar storeValue;

		// Token: 0x040028C3 RID: 10435
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028C4 RID: 10436
		private GameObject cachedGO;

		// Token: 0x040028C5 RID: 10437
		private PlayMakerFSM sourceFsm;

		// Token: 0x040028C6 RID: 10438
		private INamedVariable sourceVariable;

		// Token: 0x040028C7 RID: 10439
		private NamedVariable targetVariable;
	}
}
