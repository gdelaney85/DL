using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EB RID: 1771
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Get the value of a Texture Variable from another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	public class GetFsmTexture : FsmStateAction
	{
		// Token: 0x0600376A RID: 14186 RVA: 0x000EFD0C File Offset: 0x000EDF0C
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.variableName = string.Empty;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x000EFD44 File Offset: 0x000EDF44
		public override void OnEnter()
		{
			this.DoGetFsmVariable();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000EFD60 File Offset: 0x000EDF60
		public override void OnUpdate()
		{
			this.DoGetFsmVariable();
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x000EFD68 File Offset: 0x000EDF68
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
			FsmTexture fsmTexture = this.fsm.FsmVariables.GetFsmTexture(this.variableName.Value);
			if (fsmTexture != null)
			{
				this.storeValue.Value = fsmTexture.Value;
			}
		}

		// Token: 0x040028B9 RID: 10425
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028BA RID: 10426
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object")]
		public FsmString fsmName;

		// Token: 0x040028BB RID: 10427
		[UIHint(UIHint.FsmTexture)]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x040028BC RID: 10428
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmTexture storeValue;

		// Token: 0x040028BD RID: 10429
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028BE RID: 10430
		private GameObject goLastFrame;

		// Token: 0x040028BF RID: 10431
		protected PlayMakerFSM fsm;
	}
}
