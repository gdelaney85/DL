using System;
using System.Collections.Generic;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000620 RID: 1568
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Reverse the order of items in an Array.")]
	public class ArrayReverse : FsmStateAction
	{
		// Token: 0x06003449 RID: 13385 RVA: 0x000E467C File Offset: 0x000E287C
		public override void Reset()
		{
			this.array = null;
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x000E4688 File Offset: 0x000E2888
		public override void OnEnter()
		{
			List<object> list = new List<object>(this.array.Values);
			list.Reverse();
			this.array.Values = list.ToArray();
			base.Finish();
		}

		// Token: 0x04002538 RID: 9528
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array to reverse.")]
		public FsmArray array;
	}
}
