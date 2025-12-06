using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000678 RID: 1656
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Draws a state label for this FSM in the Game View. The label is drawn on the game object that owns the FSM. Use this to override the global setting in the PlayMaker Debug menu.")]
	public class DrawStateLabel : FsmStateAction
	{
		// Token: 0x060035A7 RID: 13735 RVA: 0x000E97C0 File Offset: 0x000E79C0
		public override void Reset()
		{
			this.showLabel = true;
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x000E97D0 File Offset: 0x000E79D0
		public override void OnEnter()
		{
			base.Fsm.ShowStateLabel = this.showLabel.Value;
			base.Finish();
		}

		// Token: 0x0400269F RID: 9887
		[Tooltip("Set to True to show State labels, or Fals to hide them.")]
		[RequiredField]
		public FsmBool showLabel;
	}
}
