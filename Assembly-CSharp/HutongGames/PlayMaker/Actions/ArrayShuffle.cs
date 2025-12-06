using System;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000622 RID: 1570
	[Tooltip("Shuffle values in an array. Optionally set a start index and range to shuffle only part of the array.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArrayShuffle : FsmStateAction
	{
		// Token: 0x06003451 RID: 13393 RVA: 0x000E47AC File Offset: 0x000E29AC
		public override void Reset()
		{
			this.array = null;
			this.startIndex = new FsmInt
			{
				UseVariable = true
			};
			this.shufflingRange = new FsmInt
			{
				UseVariable = true
			};
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x000E47E8 File Offset: 0x000E29E8
		public override void OnEnter()
		{
			List<object> list = new List<object>(this.array.Values);
			int num = 0;
			int num2 = list.Count - 1;
			if (this.startIndex.Value > 0)
			{
				num = Mathf.Min(this.startIndex.Value, num2);
			}
			if (this.shufflingRange.Value > 0)
			{
				num2 = Mathf.Min(list.Count - 1, num + this.shufflingRange.Value);
			}
			for (int i = num2; i > num; i--)
			{
				int index = UnityEngine.Random.Range(num, i + 1);
				object value = list[i];
				list[i] = list[index];
				list[index] = value;
			}
			this.array.Values = list.ToArray();
			base.Finish();
		}

		// Token: 0x0400253E RID: 9534
		[RequiredField]
		[Tooltip("The Array to shuffle.")]
		[UIHint(UIHint.Variable)]
		public FsmArray array;

		// Token: 0x0400253F RID: 9535
		[Tooltip("Optional start Index for the shuffling. Leave it to none or 0 for no effect")]
		public FsmInt startIndex;

		// Token: 0x04002540 RID: 9536
		[Tooltip("Optional range for the shuffling, starting at the start index if greater than 0. Leave it to none or 0 for no effect, it will shuffle the whole array")]
		public FsmInt shufflingRange;
	}
}
