using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200063A RID: 1594
	[Tooltip("Flips the value of a Bool Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class BoolFlip : FsmStateAction
	{
		// Token: 0x060034A6 RID: 13478 RVA: 0x000E5E90 File Offset: 0x000E4090
		public override void Reset()
		{
			this.boolVariable = null;
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x000E5E9C File Offset: 0x000E409C
		public override void OnEnter()
		{
			this.boolVariable.Value = !this.boolVariable.Value;
			base.Finish();
		}

		// Token: 0x040025A6 RID: 9638
		[Tooltip("Bool variable to flip.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool boolVariable;
	}
}
