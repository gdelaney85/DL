using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000680 RID: 1664
	[Tooltip("Sends an Event based on the value of an Enum Variable.")]
	[ActionCategory(ActionCategory.Logic)]
	public class EnumSwitch : FsmStateAction
	{
		// Token: 0x060035C9 RID: 13769 RVA: 0x000EA014 File Offset: 0x000E8214
		public override void Reset()
		{
			this.enumVariable = null;
			this.compareTo = new FsmEnum[0];
			this.sendEvent = new FsmEvent[0];
			this.everyFrame = false;
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x000EA048 File Offset: 0x000E8248
		public override void OnEnter()
		{
			this.DoEnumSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035CB RID: 13771 RVA: 0x000EA064 File Offset: 0x000E8264
		public override void OnUpdate()
		{
			this.DoEnumSwitch();
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x000EA06C File Offset: 0x000E826C
		private void DoEnumSwitch()
		{
			if (this.enumVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (object.Equals(this.enumVariable.Value, this.compareTo[i].Value))
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x040026C4 RID: 9924
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmEnum enumVariable;

		// Token: 0x040026C5 RID: 9925
		[CompoundArray("Enum Switches", "Compare Enum Values", "Send")]
		[MatchFieldType("enumVariable")]
		public FsmEnum[] compareTo;

		// Token: 0x040026C6 RID: 9926
		public FsmEvent[] sendEvent;

		// Token: 0x040026C7 RID: 9927
		public bool everyFrame;
	}
}
