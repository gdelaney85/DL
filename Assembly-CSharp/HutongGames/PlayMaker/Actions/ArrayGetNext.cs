using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061C RID: 1564
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Each time this action is called it gets the next item from a Array. \nThis lets you quickly loop through all the items of an array to perform actions on them.")]
	public class ArrayGetNext : FsmStateAction
	{
		// Token: 0x0600343A RID: 13370 RVA: 0x000E4350 File Offset: 0x000E2550
		public override void Reset()
		{
			this.array = null;
			this.startIndex = null;
			this.endIndex = null;
			this.currentIndex = null;
			this.loopEvent = null;
			this.finishedEvent = null;
			this.result = null;
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x000E4384 File Offset: 0x000E2584
		public override void OnEnter()
		{
			if (this.nextItemIndex == 0 && this.startIndex.Value > 0)
			{
				this.nextItemIndex = this.startIndex.Value;
			}
			this.DoGetNextItem();
			base.Finish();
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000E43C0 File Offset: 0x000E25C0
		private void DoGetNextItem()
		{
			if (this.nextItemIndex >= this.array.Length)
			{
				this.nextItemIndex = 0;
				this.currentIndex.Value = this.array.Length - 1;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.result.SetValue(this.array.Get(this.nextItemIndex));
			if (this.nextItemIndex >= this.array.Length)
			{
				this.nextItemIndex = 0;
				this.currentIndex.Value = this.array.Length - 1;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			if (this.endIndex.Value > 0 && this.nextItemIndex >= this.endIndex.Value)
			{
				this.nextItemIndex = 0;
				this.currentIndex.Value = this.endIndex.Value;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.nextItemIndex++;
			this.currentIndex.Value = this.nextItemIndex - 1;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x04002527 RID: 9511
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array Variable to use.")]
		[RequiredField]
		public FsmArray array;

		// Token: 0x04002528 RID: 9512
		[Tooltip("From where to start iteration, leave as 0 to start from the beginning")]
		public FsmInt startIndex;

		// Token: 0x04002529 RID: 9513
		[Tooltip("When to end iteration, leave as 0 to iterate until the end")]
		public FsmInt endIndex;

		// Token: 0x0400252A RID: 9514
		[Tooltip("Event to send to get the next item.")]
		public FsmEvent loopEvent;

		// Token: 0x0400252B RID: 9515
		[Tooltip("Event to send when there are no more items.")]
		public FsmEvent finishedEvent;

		// Token: 0x0400252C RID: 9516
		[MatchElementType("array")]
		[ActionSection("Result")]
		public FsmVar result;

		// Token: 0x0400252D RID: 9517
		[UIHint(UIHint.Variable)]
		public FsmInt currentIndex;

		// Token: 0x0400252E RID: 9518
		private int nextItemIndex;
	}
}
