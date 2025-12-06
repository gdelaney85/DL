using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E6 RID: 1766
	[Tooltip("Get the value of an Object Variable from another FSM.")]
	[ActionCategory(ActionCategory.StateMachine)]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmObject : FsmStateAction
	{
		// Token: 0x06003751 RID: 14161 RVA: 0x000EF7C8 File Offset: 0x000ED9C8
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000EF800 File Offset: 0x000EDA00
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x000EF81C File Offset: 0x000EDA1C
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x000EF824 File Offset: 0x000EDA24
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
			FsmObject fsmObject = this.fsm.FsmVariables.GetFsmObject(this.variableName.Value);
			if (fsmObject != null)
			{
				this.storeValue.Value = fsmObject.Value;
			}
		}

		// Token: 0x04002897 RID: 10391
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002898 RID: 10392
		[Tooltip("Optional name of FSM on Game Object")]
		[UIHint(UIHint.FsmName)]
		public FsmString fsmName;

		// Token: 0x04002899 RID: 10393
		[UIHint(UIHint.FsmObject)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x0400289A RID: 10394
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmObject storeValue;

		// Token: 0x0400289B RID: 10395
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x0400289C RID: 10396
		private GameObject goLastFrame;

		// Token: 0x0400289D RID: 10397
		protected PlayMakerFSM fsm;
	}
}
