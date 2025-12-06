using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000632 RID: 1586
	[ActionTarget(typeof(PlayMakerFSM), "gameObject,fsmName", false)]
	[ActionCategory(ActionCategory.StateMachine)]
	public abstract class BaseFsmVariableAction : FsmStateAction
	{
		// Token: 0x06003484 RID: 13444 RVA: 0x000E5760 File Offset: 0x000E3960
		public override void Reset()
		{
			this.fsmNotFound = null;
			this.variableNotFound = null;
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x000E5770 File Offset: 0x000E3970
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

		// Token: 0x06003486 RID: 13446 RVA: 0x000E5810 File Offset: 0x000E3A10
		protected void DoVariableNotFound(string variableName)
		{
			this.LogWarning("Could not find variable: " + variableName);
			base.Fsm.Event(this.variableNotFound);
		}

		// Token: 0x0400257F RID: 9599
		[ActionSection("Events")]
		[Tooltip("The event to send if the FSM is not found.")]
		public FsmEvent fsmNotFound;

		// Token: 0x04002580 RID: 9600
		[Tooltip("The event to send if the Variable is not found.")]
		public FsmEvent variableNotFound;

		// Token: 0x04002581 RID: 9601
		private GameObject cachedGameObject;

		// Token: 0x04002582 RID: 9602
		private string cachedFsmName;

		// Token: 0x04002583 RID: 9603
		protected PlayMakerFSM fsm;
	}
}
