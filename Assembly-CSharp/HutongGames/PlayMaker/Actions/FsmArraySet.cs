using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000627 RID: 1575
	[Tooltip("Set an item in an Array Variable in another FSM.")]
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.Array)]
	[Obsolete("This action was wip and accidentally released.")]
	public class FsmArraySet : FsmStateAction
	{
		// Token: 0x0600345B RID: 13403 RVA: 0x000E4B88 File Offset: 0x000E2D88
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.setValue = null;
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x000E4BA8 File Offset: 0x000E2DA8
		public override void OnEnter()
		{
			this.DoSetFsmString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x000E4BC4 File Offset: 0x000E2DC4
		private void DoSetFsmString()
		{
			if (this.setValue == null)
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
				this.LogWarning("Could not find FSM: " + this.fsmName.Value);
				return;
			}
			FsmString fsmString = this.fsm.FsmVariables.GetFsmString(this.variableName.Value);
			if (fsmString != null)
			{
				fsmString.Value = this.setValue.Value;
			}
			else
			{
				this.LogWarning("Could not find variable: " + this.variableName.Value);
			}
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000E4CAC File Offset: 0x000E2EAC
		public override void OnUpdate()
		{
			this.DoSetFsmString();
		}

		// Token: 0x04002551 RID: 9553
		[RequiredField]
		[Tooltip("The GameObject that owns the FSM.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002552 RID: 9554
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of FSM on Game Object.")]
		public FsmString fsmName;

		// Token: 0x04002553 RID: 9555
		[Tooltip("The name of the FSM variable.")]
		[RequiredField]
		public FsmString variableName;

		// Token: 0x04002554 RID: 9556
		[Tooltip("Set the value of the variable.")]
		public FsmString setValue;

		// Token: 0x04002555 RID: 9557
		[Tooltip("Repeat every frame. Useful if the value is changing.")]
		public bool everyFrame;

		// Token: 0x04002556 RID: 9558
		private GameObject goLastFrame;

		// Token: 0x04002557 RID: 9559
		private PlayMakerFSM fsm;
	}
}
