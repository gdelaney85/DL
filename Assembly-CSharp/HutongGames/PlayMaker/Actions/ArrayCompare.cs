using System;
using System.Linq;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000617 RID: 1559
	[Tooltip("Tests if 2 Array Variables have the same values.")]
	[ActionCategory(ActionCategory.Logic)]
	public class ArrayCompare : FsmStateAction
	{
		// Token: 0x0600341E RID: 13342 RVA: 0x000E3DE8 File Offset: 0x000E1FE8
		public override void Reset()
		{
			this.array1 = null;
			this.array2 = null;
			this.SequenceEqual = null;
			this.SequenceNotEqual = null;
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x000E3E08 File Offset: 0x000E2008
		public override void OnEnter()
		{
			this.DoSequenceEqual();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000E3E24 File Offset: 0x000E2024
		private void DoSequenceEqual()
		{
			if (this.array1.Values == null || this.array2.Values == null)
			{
				return;
			}
			this.storeResult.Value = this.array1.Values.SequenceEqual(this.array2.Values);
			base.Fsm.Event((!this.storeResult.Value) ? this.SequenceNotEqual : this.SequenceEqual);
		}

		// Token: 0x0400250E RID: 9486
		[RequiredField]
		[Tooltip("The first Array Variable to test.")]
		[UIHint(UIHint.Variable)]
		public FsmArray array1;

		// Token: 0x0400250F RID: 9487
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The second Array Variable to test.")]
		public FsmArray array2;

		// Token: 0x04002510 RID: 9488
		[Tooltip("Event to send if the 2 arrays have the same values.")]
		public FsmEvent SequenceEqual;

		// Token: 0x04002511 RID: 9489
		[Tooltip("Event to send if the 2 arrays have different values.")]
		public FsmEvent SequenceNotEqual;

		// Token: 0x04002512 RID: 9490
		[Tooltip("Store the result in a Bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002513 RID: 9491
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
