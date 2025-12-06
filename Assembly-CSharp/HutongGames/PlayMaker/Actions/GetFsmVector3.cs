using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EF RID: 1775
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Vector3 Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmVector3 : FsmStateAction
	{
		// Token: 0x06003780 RID: 14208 RVA: 0x000F0278 File Offset: 0x000EE478
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeValue = null;
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x000F0298 File Offset: 0x000EE498
		public override void OnEnter()
		{
			this.DoGetFsmVector3();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x000F02B4 File Offset: 0x000EE4B4
		public override void OnUpdate()
		{
			this.DoGetFsmVector3();
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000F02BC File Offset: 0x000EE4BC
		private void DoGetFsmVector3()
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
			FsmVector3 fsmVector = this.fsm.FsmVariables.GetFsmVector3(this.variableName.Value);
			if (fsmVector == null)
			{
				return;
			}
			this.storeValue.Value = fsmVector.Value;
		}

		// Token: 0x040028D7 RID: 10455
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028D8 RID: 10456
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x040028D9 RID: 10457
		[UIHint(UIHint.FsmVector3)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040028DA RID: 10458
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 storeValue;

		// Token: 0x040028DB RID: 10459
		public bool everyFrame;

		// Token: 0x040028DC RID: 10460
		private GameObject goLastFrame;

		// Token: 0x040028DD RID: 10461
		private PlayMakerFSM fsm;
	}
}
