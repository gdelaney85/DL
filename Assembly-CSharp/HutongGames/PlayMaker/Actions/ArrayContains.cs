using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000618 RID: 1560
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Check if an Array contains a value. Optionally get its index.")]
	public class ArrayContains : FsmStateAction
	{
		// Token: 0x06003422 RID: 13346 RVA: 0x000E3EAC File Offset: 0x000E20AC
		public override void Reset()
		{
			this.array = null;
			this.value = null;
			this.index = null;
			this.isContained = null;
			this.isContainedEvent = null;
			this.isNotContainedEvent = null;
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000E3EE4 File Offset: 0x000E20E4
		public override void OnEnter()
		{
			this.DoCheckContainsValue();
			base.Finish();
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000E3EF4 File Offset: 0x000E20F4
		private void DoCheckContainsValue()
		{
			this.value.UpdateValue();
			int num = Array.IndexOf<object>(this.array.Values, this.value.GetValue());
			bool flag = num != -1;
			this.isContained.Value = flag;
			this.index.Value = num;
			if (flag)
			{
				base.Fsm.Event(this.isContainedEvent);
			}
			else
			{
				base.Fsm.Event(this.isNotContainedEvent);
			}
		}

		// Token: 0x04002514 RID: 9492
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array Variable to use.")]
		public FsmArray array;

		// Token: 0x04002515 RID: 9493
		[RequiredField]
		[Tooltip("The value to check against in the array.")]
		[MatchElementType("array")]
		public FsmVar value;

		// Token: 0x04002516 RID: 9494
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		[Tooltip("The index of the value in the array.")]
		public FsmInt index;

		// Token: 0x04002517 RID: 9495
		[Tooltip("Store in a bool whether it contains that element or not (described below)")]
		[UIHint(UIHint.Variable)]
		public FsmBool isContained;

		// Token: 0x04002518 RID: 9496
		[Tooltip("Event sent if the array contains that element (described below)")]
		public FsmEvent isContainedEvent;

		// Token: 0x04002519 RID: 9497
		[Tooltip("Event sent if the array does not contains that element (described below)")]
		public FsmEvent isNotContainedEvent;
	}
}
