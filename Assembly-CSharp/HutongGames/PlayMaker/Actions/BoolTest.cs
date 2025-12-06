using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200063E RID: 1598
	[Tooltip("Sends Events based on the value of a Boolean Variable.")]
	[ActionCategory(ActionCategory.Logic)]
	public class BoolTest : FsmStateAction
	{
		// Token: 0x060034B3 RID: 13491 RVA: 0x000E6090 File Offset: 0x000E4290
		public override void Reset()
		{
			this.boolVariable = null;
			this.isTrue = null;
			this.isFalse = null;
			this.everyFrame = false;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000E60B0 File Offset: 0x000E42B0
		public override void OnEnter()
		{
			base.Fsm.Event((!this.boolVariable.Value) ? this.isFalse : this.isTrue);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x000E60FC File Offset: 0x000E42FC
		public override void OnUpdate()
		{
			base.Fsm.Event((!this.boolVariable.Value) ? this.isFalse : this.isTrue);
		}

		// Token: 0x040025B5 RID: 9653
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to test.")]
		public FsmBool boolVariable;

		// Token: 0x040025B6 RID: 9654
		[Tooltip("Event to send if the Bool variable is True.")]
		public FsmEvent isTrue;

		// Token: 0x040025B7 RID: 9655
		[Tooltip("Event to send if the Bool variable is False.")]
		public FsmEvent isFalse;

		// Token: 0x040025B8 RID: 9656
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
