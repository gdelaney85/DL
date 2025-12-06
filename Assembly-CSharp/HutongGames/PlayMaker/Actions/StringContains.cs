using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000842 RID: 2114
	[Tooltip("Tests if a String contains another String.")]
	[ActionCategory(ActionCategory.Logic)]
	public class StringContains : FsmStateAction
	{
		// Token: 0x06003D5B RID: 15707 RVA: 0x0010494C File Offset: 0x00102B4C
		public override void Reset()
		{
			this.stringVariable = null;
			this.containsString = string.Empty;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x00104984 File Offset: 0x00102B84
		public override void OnEnter()
		{
			this.DoStringContains();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x001049A0 File Offset: 0x00102BA0
		public override void OnUpdate()
		{
			this.DoStringContains();
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x001049A8 File Offset: 0x00102BA8
		private void DoStringContains()
		{
			if (this.stringVariable.IsNone || this.containsString.IsNone)
			{
				return;
			}
			bool flag = this.stringVariable.Value.Contains(this.containsString.Value);
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			if (flag && this.trueEvent != null)
			{
				base.Fsm.Event(this.trueEvent);
				return;
			}
			if (!flag && this.falseEvent != null)
			{
				base.Fsm.Event(this.falseEvent);
			}
		}

		// Token: 0x04002EFC RID: 12028
		[Tooltip("The String variable to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002EFD RID: 12029
		[Tooltip("Test if the String variable contains this string.")]
		[RequiredField]
		public FsmString containsString;

		// Token: 0x04002EFE RID: 12030
		[Tooltip("Event to send if true.")]
		public FsmEvent trueEvent;

		// Token: 0x04002EFF RID: 12031
		[Tooltip("Event to send if false.")]
		public FsmEvent falseEvent;

		// Token: 0x04002F00 RID: 12032
		[Tooltip("Store the true/false result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002F01 RID: 12033
		[Tooltip("Repeat every frame. Useful if any of the strings are changing over time.")]
		public bool everyFrame;
	}
}
