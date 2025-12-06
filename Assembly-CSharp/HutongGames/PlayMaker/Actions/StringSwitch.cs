using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000844 RID: 2116
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on the value of a String Variable.")]
	public class StringSwitch : FsmStateAction
	{
		// Token: 0x06003D65 RID: 15717 RVA: 0x00104B14 File Offset: 0x00102D14
		public override void Reset()
		{
			this.stringVariable = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x00104B48 File Offset: 0x00102D48
		public override void OnEnter()
		{
			this.DoStringSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x00104B64 File Offset: 0x00102D64
		public override void OnUpdate()
		{
			this.DoStringSwitch();
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x00104B6C File Offset: 0x00102D6C
		private void DoStringSwitch()
		{
			if (this.stringVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (this.stringVariable.Value == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x04002F07 RID: 12039
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002F08 RID: 12040
		[CompoundArray("String Switches", "Compare String", "Send Event")]
		public FsmString[] compareTo;

		// Token: 0x04002F09 RID: 12041
		public FsmEvent[] sendEvent;

		// Token: 0x04002F0A RID: 12042
		public bool everyFrame;
	}
}
