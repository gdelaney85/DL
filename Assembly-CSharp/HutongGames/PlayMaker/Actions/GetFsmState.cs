using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E9 RID: 1769
	[ActionTarget(typeof(PlayMakerFSM), "fsmComponent", false)]
	[Tooltip("Gets the name of the specified FSMs current state. Either reference the fsm component directly, or find it on a game object.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetFsmState : FsmStateAction
	{
		// Token: 0x06003760 RID: 14176 RVA: 0x000EFAF8 File Offset: 0x000EDCF8
		public override void Reset()
		{
			this.fsmComponent = null;
			this.gameObject = null;
			this.fsmName = string.Empty;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000EFB34 File Offset: 0x000EDD34
		public override void OnEnter()
		{
			this.DoGetFsmState();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000EFB50 File Offset: 0x000EDD50
		public override void OnUpdate()
		{
			this.DoGetFsmState();
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000EFB58 File Offset: 0x000EDD58
		private void DoGetFsmState()
		{
			if (this.fsm == null)
			{
				if (this.fsmComponent != null)
				{
					this.fsm = this.fsmComponent;
				}
				else
				{
					GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
					if (ownerDefaultTarget != null)
					{
						this.fsm = ActionHelpers.GetGameObjectFsm(ownerDefaultTarget, this.fsmName.Value);
					}
				}
				if (this.fsm == null)
				{
					this.storeResult.Value = string.Empty;
					return;
				}
			}
			this.storeResult.Value = this.fsm.ActiveStateName;
		}

		// Token: 0x040028AC RID: 10412
		[Tooltip("Drag a PlayMakerFSM component here.")]
		public PlayMakerFSM fsmComponent;

		// Token: 0x040028AD RID: 10413
		[Tooltip("If not specifyng the component above, specify the GameObject that owns the FSM")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028AE RID: 10414
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of Fsm on Game Object. If left blank it will find the first PlayMakerFSM on the GameObject.")]
		public FsmString fsmName;

		// Token: 0x040028AF RID: 10415
		[RequiredField]
		[Tooltip("Store the state name in a string variable.")]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x040028B0 RID: 10416
		[Tooltip("Repeat every frame. E.g.,  useful if you're waiting for the state to change.")]
		public bool everyFrame;

		// Token: 0x040028B1 RID: 10417
		private PlayMakerFSM fsm;
	}
}
