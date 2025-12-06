using System;
using System.Collections.Generic;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000623 RID: 1571
	[Tooltip("Sort items in an Array.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArraySort : FsmStateAction
	{
		// Token: 0x06003454 RID: 13396 RVA: 0x000E48C0 File Offset: 0x000E2AC0
		public override void Reset()
		{
			this.array = null;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x000E48CC File Offset: 0x000E2ACC
		public override void OnEnter()
		{
			List<object> list = new List<object>(this.array.Values);
			list.Sort();
			this.array.Values = list.ToArray();
			base.Finish();
		}

		// Token: 0x04002541 RID: 9537
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array to sort.")]
		public FsmArray array;
	}
}
