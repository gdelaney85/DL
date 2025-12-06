using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061E RID: 1566
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Gets the number of items in an Array.")]
	public class ArrayLength : FsmStateAction
	{
		// Token: 0x06003443 RID: 13379 RVA: 0x000E45A0 File Offset: 0x000E27A0
		public override void Reset()
		{
			this.array = null;
			this.length = null;
			this.everyFrame = false;
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x000E45B8 File Offset: 0x000E27B8
		public override void OnEnter()
		{
			this.length.Value = this.array.Length;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000E45E4 File Offset: 0x000E27E4
		public override void OnUpdate()
		{
			this.length.Value = this.array.Length;
		}

		// Token: 0x04002532 RID: 9522
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array Variable.")]
		public FsmArray array;

		// Token: 0x04002533 RID: 9523
		[Tooltip("Store the length in an Int Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmInt length;

		// Token: 0x04002534 RID: 9524
		[Tooltip("Repeat every frame. Useful if the array is changing and you're waiting for a particular length.")]
		public bool everyFrame;
	}
}
