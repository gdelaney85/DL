using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061B RID: 1563
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Get a value at an index. Index must be between 0 and the number of items -1. First item is index 0.")]
	public class ArrayGet : FsmStateAction
	{
		// Token: 0x06003435 RID: 13365 RVA: 0x000E4268 File Offset: 0x000E2468
		public override void Reset()
		{
			this.array = null;
			this.index = null;
			this.everyFrame = false;
			this.storeValue = null;
			this.indexOutOfRange = null;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x000E4290 File Offset: 0x000E2490
		public override void OnEnter()
		{
			this.DoGetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x000E42AC File Offset: 0x000E24AC
		public override void OnUpdate()
		{
			this.DoGetValue();
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x000E42B4 File Offset: 0x000E24B4
		private void DoGetValue()
		{
			if (this.array.IsNone || this.storeValue.IsNone)
			{
				return;
			}
			if (this.index.Value >= 0 && this.index.Value < this.array.Length)
			{
				this.storeValue.SetValue(this.array.Get(this.index.Value));
			}
			else
			{
				base.Fsm.Event(this.indexOutOfRange);
			}
		}

		// Token: 0x04002522 RID: 9506
		[Tooltip("The Array Variable to use.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmArray array;

		// Token: 0x04002523 RID: 9507
		[Tooltip("The index into the array.")]
		public FsmInt index;

		// Token: 0x04002524 RID: 9508
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[MatchElementType("array")]
		[Tooltip("Store the value in a variable.")]
		public FsmVar storeValue;

		// Token: 0x04002525 RID: 9509
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002526 RID: 9510
		[ActionSection("Events")]
		[Tooltip("The event to trigger if the index is out of range")]
		public FsmEvent indexOutOfRange;
	}
}
