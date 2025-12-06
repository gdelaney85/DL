using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061F RID: 1567
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Resize an array.")]
	public class ArrayResize : FsmStateAction
	{
		// Token: 0x06003447 RID: 13383 RVA: 0x000E4604 File Offset: 0x000E2804
		public override void OnEnter()
		{
			if (this.newSize.Value >= 0)
			{
				this.array.Resize(this.newSize.Value);
			}
			else
			{
				this.LogError("Size out of range: " + this.newSize.Value);
				base.Fsm.Event(this.sizeOutOfRangeEvent);
			}
			base.Finish();
		}

		// Token: 0x04002535 RID: 9525
		[Tooltip("The Array Variable to resize")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmArray array;

		// Token: 0x04002536 RID: 9526
		[Tooltip("The new size of the array.")]
		public FsmInt newSize;

		// Token: 0x04002537 RID: 9527
		[Tooltip("The event to trigger if the new size is out of range")]
		public FsmEvent sizeOutOfRangeEvent;
	}
}
