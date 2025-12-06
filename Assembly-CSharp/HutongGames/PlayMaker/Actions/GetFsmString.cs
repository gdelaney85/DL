using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EA RID: 1770
	[Tooltip("Get the value of a String Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmString : FsmStateAction
	{
		// Token: 0x06003765 RID: 14181 RVA: 0x000EFC10 File Offset: 0x000EDE10
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000EFC30 File Offset: 0x000EDE30
		public override void OnEnter()
		{
			this.DoGetFsmString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x000EFC4C File Offset: 0x000EDE4C
		public override void OnUpdate()
		{
			this.DoGetFsmString();
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000EFC54 File Offset: 0x000EDE54
		private void DoGetFsmString()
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
			FsmString fsmString = this.fsm.FsmVariables.GetFsmString(this.variableName.Value);
			if (fsmString == null)
			{
				return;
			}
			this.storeValue.Value = fsmString.Value;
		}

		// Token: 0x040028B2 RID: 10418
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028B3 RID: 10419
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040028B4 RID: 10420
		[RequiredField]
		[UIHint(UIHint.FsmString)]
		public FsmString variableName;

		// Token: 0x040028B5 RID: 10421
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeValue;

		// Token: 0x040028B6 RID: 10422
		public bool everyFrame;

		// Token: 0x040028B7 RID: 10423
		private GameObject goLastFrame;

		// Token: 0x040028B8 RID: 10424
		private PlayMakerFSM fsm;
	}
}
