using System;
using System.Collections.Generic;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000619 RID: 1561
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Delete the item at an index. Index must be between 0 and the number of items -1. First item is index 0.")]
	public class ArrayDeleteAt : FsmStateAction
	{
		// Token: 0x06003426 RID: 13350 RVA: 0x000E3F80 File Offset: 0x000E2180
		public override void Reset()
		{
			this.array = null;
			this.index = null;
			this.indexOutOfRangeEvent = null;
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000E3F98 File Offset: 0x000E2198
		public override void OnEnter()
		{
			this.DoDeleteAt();
			base.Finish();
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x000E3FA8 File Offset: 0x000E21A8
		private void DoDeleteAt()
		{
			if (this.index.Value >= 0 && this.index.Value < this.array.Length)
			{
				List<object> list = new List<object>(this.array.Values);
				list.RemoveAt(this.index.Value);
				this.array.Values = list.ToArray();
			}
			else
			{
				base.Fsm.Event(this.indexOutOfRangeEvent);
			}
		}

		// Token: 0x0400251A RID: 9498
		[Tooltip("The Array Variable to use.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmArray array;

		// Token: 0x0400251B RID: 9499
		[Tooltip("The index into the array.")]
		public FsmInt index;

		// Token: 0x0400251C RID: 9500
		[Tooltip("The event to trigger if the index is out of range")]
		[ActionSection("Result")]
		public FsmEvent indexOutOfRangeEvent;
	}
}
