using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000728 RID: 1832
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of an integer variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class IntChanged : FsmStateAction
	{
		// Token: 0x06003870 RID: 14448 RVA: 0x000F2868 File Offset: 0x000F0A68
		public override void Reset()
		{
			this.intVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000F2880 File Offset: 0x000F0A80
		public override void OnEnter()
		{
			if (this.intVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.intVariable.Value;
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000F28B8 File Offset: 0x000F0AB8
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.intVariable.Value != this.previousValue)
			{
				this.previousValue = this.intVariable.Value;
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040029A9 RID: 10665
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040029AA RID: 10666
		public FsmEvent changedEvent;

		// Token: 0x040029AB RID: 10667
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040029AC RID: 10668
		private int previousValue;
	}
}
