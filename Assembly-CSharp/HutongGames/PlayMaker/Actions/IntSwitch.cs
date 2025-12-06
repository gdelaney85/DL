using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072D RID: 1837
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on the value of an Integer Variable.")]
	public class IntSwitch : FsmStateAction
	{
		// Token: 0x06003884 RID: 14468 RVA: 0x000F2C10 File Offset: 0x000F0E10
		public override void Reset()
		{
			this.intVariable = null;
			this.compareTo = new FsmInt[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x000F2C44 File Offset: 0x000F0E44
		public override void OnEnter()
		{
			this.DoIntSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000F2C60 File Offset: 0x000F0E60
		public override void OnUpdate()
		{
			this.DoIntSwitch();
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000F2C68 File Offset: 0x000F0E68
		private void DoIntSwitch()
		{
			if (this.intVariable.IsNone)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (this.intVariable.Value == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x040029C3 RID: 10691
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040029C4 RID: 10692
		[CompoundArray("Int Switches", "Compare Int", "Send Event")]
		public FsmInt[] compareTo;

		// Token: 0x040029C5 RID: 10693
		public FsmEvent[] sendEvent;

		// Token: 0x040029C6 RID: 10694
		public bool everyFrame;
	}
}
