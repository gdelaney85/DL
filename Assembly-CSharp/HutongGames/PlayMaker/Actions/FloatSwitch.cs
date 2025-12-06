using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000694 RID: 1684
	[Tooltip("Sends an Event based on the value of a Float Variable. The float could represent distance, angle to a target, health left... The array sets up float ranges that correspond to Events.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FloatSwitch : FsmStateAction
	{
		// Token: 0x06003623 RID: 13859 RVA: 0x000EB0A4 File Offset: 0x000E92A4
		public override void Reset()
		{
			this.floatVariable = null;
			this.lessThan = new FsmFloat[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000EB0D8 File Offset: 0x000E92D8
		public override void OnEnter()
		{
			this.DoFloatSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x000EB0F4 File Offset: 0x000E92F4
		public override void OnUpdate()
		{
			this.DoFloatSwitch();
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000EB0FC File Offset: 0x000E92FC
		private void DoFloatSwitch()
		{
			if (this.floatVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.lessThan.Length; i++)
			{
				if (this.floatVariable.Value < this.lessThan[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x04002720 RID: 10016
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to test.")]
		public FsmFloat floatVariable;

		// Token: 0x04002721 RID: 10017
		[CompoundArray("Float Switches", "Less Than", "Send Event")]
		public FsmFloat[] lessThan;

		// Token: 0x04002722 RID: 10018
		public FsmEvent[] sendEvent;

		// Token: 0x04002723 RID: 10019
		[Tooltip("Repeat every frame. Useful if the variable is changing.")]
		public bool everyFrame;
	}
}
