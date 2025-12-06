using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006ED RID: 1773
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the values of multiple variables in another FSM and store in variables of the same name in this FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmVariables : FsmStateAction
	{
		// Token: 0x06003775 RID: 14197 RVA: 0x000EFFB4 File Offset: 0x000EE1B4
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.getVariables = null;
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000EFFD4 File Offset: 0x000EE1D4
		private void InitFsmVars()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.cachedGO)
			{
				this.sourceVariables = new INamedVariable[this.getVariables.Length];
				this.targetVariables = new NamedVariable[this.getVariables.Length];
				for (int i = 0; i < this.getVariables.Length; i++)
				{
					string variableName = this.getVariables[i].variableName;
					this.sourceFsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
					this.sourceVariables[i] = this.sourceFsm.FsmVariables.GetVariable(variableName);
					this.targetVariables[i] = base.Fsm.Variables.GetVariable(variableName);
					this.getVariables[i].Type = this.targetVariables[i].VariableType;
					if (!string.IsNullOrEmpty(variableName) && this.sourceVariables[i] == null)
					{
						this.LogWarning("Missing Variable: " + variableName);
					}
					this.cachedGO = ownerDefaultTarget;
				}
			}
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000F00F4 File Offset: 0x000EE2F4
		public override void OnEnter()
		{
			this.InitFsmVars();
			this.DoGetFsmVariables();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000F0114 File Offset: 0x000EE314
		public override void OnUpdate()
		{
			this.DoGetFsmVariables();
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000F011C File Offset: 0x000EE31C
		private void DoGetFsmVariables()
		{
			this.InitFsmVars();
			for (int i = 0; i < this.getVariables.Length; i++)
			{
				this.getVariables[i].GetValueFrom(this.sourceVariables[i]);
				this.getVariables[i].ApplyValueTo(this.targetVariables[i]);
			}
		}

		// Token: 0x040028C8 RID: 10440
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028C9 RID: 10441
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040028CA RID: 10442
		[HideTypeFilter]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the values of the FsmVariables")]
		[RequiredField]
		public FsmVar[] getVariables;

		// Token: 0x040028CB RID: 10443
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028CC RID: 10444
		private GameObject cachedGO;

		// Token: 0x040028CD RID: 10445
		private PlayMakerFSM sourceFsm;

		// Token: 0x040028CE RID: 10446
		private INamedVariable[] sourceVariables;

		// Token: 0x040028CF RID: 10447
		private NamedVariable[] targetVariables;
	}
}
