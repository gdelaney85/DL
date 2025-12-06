using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C4 RID: 1732
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Compares 2 Game Objects and sends Events based on the result.")]
	public class GameObjectCompare : FsmStateAction
	{
		// Token: 0x060036C0 RID: 14016 RVA: 0x000ED7DC File Offset: 0x000EB9DC
		public override void Reset()
		{
			this.gameObjectVariable = null;
			this.compareTo = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000ED814 File Offset: 0x000EBA14
		public override void OnEnter()
		{
			this.DoGameObjectCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x000ED830 File Offset: 0x000EBA30
		public override void OnUpdate()
		{
			this.DoGameObjectCompare();
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x000ED838 File Offset: 0x000EBA38
		private void DoGameObjectCompare()
		{
			bool flag = base.Fsm.GetOwnerDefaultTarget(this.gameObjectVariable) == this.compareTo.Value;
			this.storeResult.Value = flag;
			if (flag && this.equalEvent != null)
			{
				base.Fsm.Event(this.equalEvent);
			}
			else if (!flag && this.notEqualEvent != null)
			{
				base.Fsm.Event(this.notEqualEvent);
			}
		}

		// Token: 0x040027DB RID: 10203
		[UIHint(UIHint.Variable)]
		[Title("Game Object")]
		[Tooltip("A Game Object variable to compare.")]
		[RequiredField]
		public FsmOwnerDefault gameObjectVariable;

		// Token: 0x040027DC RID: 10204
		[RequiredField]
		[Tooltip("Compare the variable with this Game Object")]
		public FsmGameObject compareTo;

		// Token: 0x040027DD RID: 10205
		[Tooltip("Send this event if Game Objects are equal")]
		public FsmEvent equalEvent;

		// Token: 0x040027DE RID: 10206
		[Tooltip("Send this event if Game Objects are not equal")]
		public FsmEvent notEqualEvent;

		// Token: 0x040027DF RID: 10207
		[Tooltip("Store the result of the check in a Bool Variable. (True if equal, false if not equal).")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040027E0 RID: 10208
		[Tooltip("Repeat every frame. Useful if you're waiting for a true or false result.")]
		public bool everyFrame;
	}
}
