using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EE RID: 1774
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Vector2 Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmVector2 : FsmStateAction
	{
		// Token: 0x0600377B RID: 14203 RVA: 0x000F017C File Offset: 0x000EE37C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x000F019C File Offset: 0x000EE39C
		public override void OnEnter()
		{
			this.DoGetFsmVector2();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x000F01B8 File Offset: 0x000EE3B8
		public override void OnUpdate()
		{
			this.DoGetFsmVector2();
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x000F01C0 File Offset: 0x000EE3C0
		private void DoGetFsmVector2()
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
			FsmVector2 fsmVector = this.fsm.FsmVariables.GetFsmVector2(this.variableName.Value);
			if (fsmVector == null)
			{
				return;
			}
			this.storeValue.Value = fsmVector.Value;
		}

		// Token: 0x040028D0 RID: 10448
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028D1 RID: 10449
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040028D2 RID: 10450
		[RequiredField]
		[UIHint(UIHint.FsmVector2)]
		public FsmString variableName;

		// Token: 0x040028D3 RID: 10451
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector2 storeValue;

		// Token: 0x040028D4 RID: 10452
		public bool everyFrame;

		// Token: 0x040028D5 RID: 10453
		private GameObject goLastFrame;

		// Token: 0x040028D6 RID: 10454
		private PlayMakerFSM fsm;
	}
}
