using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E7 RID: 1767
	[Tooltip("Get the value of a Quaternion Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmQuaternion : FsmStateAction
	{
		// Token: 0x06003756 RID: 14166 RVA: 0x000EF8D8 File Offset: 0x000EDAD8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000EF910 File Offset: 0x000EDB10
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000EF92C File Offset: 0x000EDB2C
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000EF934 File Offset: 0x000EDB34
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
			FsmQuaternion fsmQuaternion = this.fsm.FsmVariables.GetFsmQuaternion(this.variableName.Value);
			if (fsmQuaternion != null)
			{
				this.storeValue.Value = fsmQuaternion.Value;
			}
		}

		// Token: 0x0400289E RID: 10398
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400289F RID: 10399
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040028A0 RID: 10400
		[RequiredField]
		[UIHint(UIHint.FsmQuaternion)]
		public FsmString variableName;

		// Token: 0x040028A1 RID: 10401
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmQuaternion storeValue;

		// Token: 0x040028A2 RID: 10402
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028A3 RID: 10403
		private GameObject goLastFrame;

		// Token: 0x040028A4 RID: 10404
		protected PlayMakerFSM fsm;
	}
}
