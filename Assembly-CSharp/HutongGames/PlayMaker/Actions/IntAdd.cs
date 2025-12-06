using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000727 RID: 1831
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Adds a value to an Integer Variable.")]
	public class IntAdd : FsmStateAction
	{
		// Token: 0x0600386C RID: 14444 RVA: 0x000F27EC File Offset: 0x000F09EC
		public override void Reset()
		{
			this.intVariable = null;
			this.add = null;
			this.everyFrame = false;
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000F2804 File Offset: 0x000F0A04
		public override void OnEnter()
		{
			this.intVariable.Value += this.add.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000F2840 File Offset: 0x000F0A40
		public override void OnUpdate()
		{
			this.intVariable.Value += this.add.Value;
		}

		// Token: 0x040029A6 RID: 10662
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040029A7 RID: 10663
		[RequiredField]
		public FsmInt add;

		// Token: 0x040029A8 RID: 10664
		public bool everyFrame;
	}
}
