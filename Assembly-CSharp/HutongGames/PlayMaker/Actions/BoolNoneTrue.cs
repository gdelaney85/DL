using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200063B RID: 1595
	[Tooltip("Tests if all the Bool Variables are False.\nSend an event or store the result.")]
	[ActionCategory(ActionCategory.Logic)]
	public class BoolNoneTrue : FsmStateAction
	{
		// Token: 0x060034A9 RID: 13481 RVA: 0x000E5EC8 File Offset: 0x000E40C8
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x000E5EE8 File Offset: 0x000E40E8
		public override void OnEnter()
		{
			this.DoNoneTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x000E5F04 File Offset: 0x000E4104
		public override void OnUpdate()
		{
			this.DoNoneTrue();
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000E5F0C File Offset: 0x000E410C
		private void DoNoneTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (this.boolVariables[i].Value)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = flag;
		}

		// Token: 0x040025A7 RID: 9639
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variables to check.")]
		public FsmBool[] boolVariables;

		// Token: 0x040025A8 RID: 9640
		[Tooltip("Event to send if none of the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x040025A9 RID: 9641
		[Tooltip("Store the result in a Bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040025AA RID: 9642
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
