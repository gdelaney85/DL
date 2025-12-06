using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085C RID: 2140
	[Tooltip("Turn GUILayout on/off. If you don't use GUILayout actions you can get some performace back by turning GUILayout off. This can make a difference on iOS platforms.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class UseGUILayout : FsmStateAction
	{
		// Token: 0x06003DCC RID: 15820 RVA: 0x0010633C File Offset: 0x0010453C
		public override void Reset()
		{
			this.turnOffGUIlayout = true;
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x00106348 File Offset: 0x00104548
		public override void OnEnter()
		{
			base.Fsm.Owner.useGUILayout = !this.turnOffGUIlayout;
			base.Finish();
		}

		// Token: 0x04002F87 RID: 12167
		[RequiredField]
		public bool turnOffGUIlayout;
	}
}
