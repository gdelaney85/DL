using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000621 RID: 1569
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Set the value at an index. Index must be between 0 and the number of items -1. First item is index 0.")]
	public class ArraySet : FsmStateAction
	{
		// Token: 0x0600344C RID: 13388 RVA: 0x000E46CC File Offset: 0x000E28CC
		public override void Reset()
		{
			this.array = null;
			this.index = null;
			this.value = null;
			this.everyFrame = false;
			this.indexOutOfRange = null;
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x000E46F4 File Offset: 0x000E28F4
		public override void OnEnter()
		{
			this.DoGetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x000E4710 File Offset: 0x000E2910
		public override void OnUpdate()
		{
			this.DoGetValue();
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x000E4718 File Offset: 0x000E2918
		private void DoGetValue()
		{
			if (this.array.IsNone)
			{
				return;
			}
			if (this.index.Value >= 0 && this.index.Value < this.array.Length)
			{
				this.value.UpdateValue();
				this.array.Set(this.index.Value, this.value.GetValue());
			}
			else
			{
				base.Fsm.Event(this.indexOutOfRange);
			}
		}

		// Token: 0x04002539 RID: 9529
		[Tooltip("The Array Variable to use.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmArray array;

		// Token: 0x0400253A RID: 9530
		[Tooltip("The index into the array.")]
		public FsmInt index;

		// Token: 0x0400253B RID: 9531
		[MatchElementType("array")]
		[Tooltip("Set the value of the array at the specified index.")]
		[RequiredField]
		public FsmVar value;

		// Token: 0x0400253C RID: 9532
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x0400253D RID: 9533
		[Tooltip("The event to trigger if the index is out of range")]
		[ActionSection("Events")]
		public FsmEvent indexOutOfRange;
	}
}
