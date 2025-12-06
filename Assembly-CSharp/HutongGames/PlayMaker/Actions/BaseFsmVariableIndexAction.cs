using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000633 RID: 1587
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public abstract class BaseFsmVariableIndexAction : FsmStateAction
	{
		// Token: 0x06003488 RID: 13448 RVA: 0x000E5848 File Offset: 0x000E3A48
		public override void Reset()
		{
			this.fsmNotFound = null;
			this.variableNotFound = null;
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x000E5858 File Offset: 0x000E3A58
		protected bool UpdateCache(GameObject go, string fsmName)
		{
			if (go == null)
			{
				return false;
			}
			if (this.fsm == null || this.cachedGameObject != go || this.cachedFsmName != fsmName)
			{
				this.fsm = ActionHelpers.GetGameObjectFsm(go, fsmName);
				this.cachedGameObject = go;
				this.cachedFsmName = fsmName;
				if (this.fsm == null)
				{
					this.LogWarning("Could not find FSM: " + fsmName);
					base.Fsm.Event(this.fsmNotFound);
				}
			}
			return true;
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x000E58F8 File Offset: 0x000E3AF8
		protected void DoVariableNotFound(string variableName)
		{
			this.LogWarning("Could not find variable: " + variableName);
			base.Fsm.Event(this.variableNotFound);
		}

		// Token: 0x04002584 RID: 9604
		[ActionSection("Events")]
		[Tooltip("The event to trigger if the index is out of range")]
		public FsmEvent indexOutOfRange;

		// Token: 0x04002585 RID: 9605
		[Tooltip("The event to send if the FSM is not found.")]
		public FsmEvent fsmNotFound;

		// Token: 0x04002586 RID: 9606
		[Tooltip("The event to send if the Variable is not found.")]
		public FsmEvent variableNotFound;

		// Token: 0x04002587 RID: 9607
		private GameObject cachedGameObject;

		// Token: 0x04002588 RID: 9608
		private string cachedFsmName;

		// Token: 0x04002589 RID: 9609
		protected PlayMakerFSM fsm;
	}
}
