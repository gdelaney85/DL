using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072A RID: 1834
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends Events based on the comparison of 2 Integers.")]
	public class IntCompare : FsmStateAction
	{
		// Token: 0x06003879 RID: 14457 RVA: 0x000F29AC File Offset: 0x000F0BAC
		public override void Reset()
		{
			this.integer1 = 0;
			this.integer2 = 0;
			this.equal = null;
			this.lessThan = null;
			this.greaterThan = null;
			this.everyFrame = false;
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000F29F0 File Offset: 0x000F0BF0
		public override void OnEnter()
		{
			this.DoIntCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x000F2A0C File Offset: 0x000F0C0C
		public override void OnUpdate()
		{
			this.DoIntCompare();
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x000F2A14 File Offset: 0x000F0C14
		private void DoIntCompare()
		{
			if (this.integer1.Value == this.integer2.Value)
			{
				base.Fsm.Event(this.equal);
				return;
			}
			if (this.integer1.Value < this.integer2.Value)
			{
				base.Fsm.Event(this.lessThan);
				return;
			}
			if (this.integer1.Value > this.integer2.Value)
			{
				base.Fsm.Event(this.greaterThan);
			}
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000F2AA8 File Offset: 0x000F0CA8
		public override string ErrorCheck()
		{
			if (FsmEvent.IsNullOrEmpty(this.equal) && FsmEvent.IsNullOrEmpty(this.lessThan) && FsmEvent.IsNullOrEmpty(this.greaterThan))
			{
				return "Action sends no events!";
			}
			return string.Empty;
		}

		// Token: 0x040029B1 RID: 10673
		[RequiredField]
		public FsmInt integer1;

		// Token: 0x040029B2 RID: 10674
		[RequiredField]
		public FsmInt integer2;

		// Token: 0x040029B3 RID: 10675
		[Tooltip("Event sent if Int 1 equals Int 2")]
		public FsmEvent equal;

		// Token: 0x040029B4 RID: 10676
		[Tooltip("Event sent if Int 1 is less than Int 2")]
		public FsmEvent lessThan;

		// Token: 0x040029B5 RID: 10677
		[Tooltip("Event sent if Int 1 is greater than Int 2")]
		public FsmEvent greaterThan;

		// Token: 0x040029B6 RID: 10678
		public bool everyFrame;
	}
}
