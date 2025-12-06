using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076B RID: 1899
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Compare 2 Object Variables and send events based on the result.")]
	public class ObjectCompare : FsmStateAction
	{
		// Token: 0x06003979 RID: 14713 RVA: 0x000F62B8 File Offset: 0x000F44B8
		public override void Reset()
		{
			this.objectVariable = null;
			this.compareTo = null;
			this.storeResult = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x000F62F0 File Offset: 0x000F44F0
		public override void OnEnter()
		{
			this.DoObjectCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000F630C File Offset: 0x000F450C
		public override void OnUpdate()
		{
			this.DoObjectCompare();
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000F6314 File Offset: 0x000F4514
		private void DoObjectCompare()
		{
			bool flag = this.objectVariable.Value == this.compareTo.Value;
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.notEqualEvent : this.equalEvent);
		}

		// Token: 0x04002ADF RID: 10975
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmObject objectVariable;

		// Token: 0x04002AE0 RID: 10976
		[RequiredField]
		public FsmObject compareTo;

		// Token: 0x04002AE1 RID: 10977
		[Tooltip("Event to send if the 2 object values are equal.")]
		public FsmEvent equalEvent;

		// Token: 0x04002AE2 RID: 10978
		[Tooltip("Event to send if the 2 object values are not equal.")]
		public FsmEvent notEqualEvent;

		// Token: 0x04002AE3 RID: 10979
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a variable.")]
		public FsmBool storeResult;

		// Token: 0x04002AE4 RID: 10980
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
