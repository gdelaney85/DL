using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000692 RID: 1682
	[Tooltip("Sends Events based on the sign of a Float.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FloatSignTest : FsmStateAction
	{
		// Token: 0x06003618 RID: 13848 RVA: 0x000EAF34 File Offset: 0x000E9134
		public override void Reset()
		{
			this.floatValue = 0f;
			this.isPositive = null;
			this.isNegative = null;
			this.everyFrame = false;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x000EAF5C File Offset: 0x000E915C
		public override void OnEnter()
		{
			this.DoSignTest();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000EAF78 File Offset: 0x000E9178
		public override void OnUpdate()
		{
			this.DoSignTest();
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x000EAF80 File Offset: 0x000E9180
		private void DoSignTest()
		{
			if (this.floatValue == null)
			{
				return;
			}
			base.Fsm.Event((this.floatValue.Value >= 0f) ? this.isPositive : this.isNegative);
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x000EAFC0 File Offset: 0x000E91C0
		public override string ErrorCheck()
		{
			if (FsmEvent.IsNullOrEmpty(this.isPositive) && FsmEvent.IsNullOrEmpty(this.isNegative))
			{
				return "Action sends no events!";
			}
			return string.Empty;
		}

		// Token: 0x04002718 RID: 10008
		[UIHint(UIHint.Variable)]
		[Tooltip("The float variable to test.")]
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002719 RID: 10009
		[Tooltip("Event to send if the float variable is positive.")]
		public FsmEvent isPositive;

		// Token: 0x0400271A RID: 10010
		[Tooltip("Event to send if the float variable is negative.")]
		public FsmEvent isNegative;

		// Token: 0x0400271B RID: 10011
		[Tooltip("Repeat every frame. Useful if the variable is changing and you're waiting for a particular result.")]
		public bool everyFrame;
	}
}
