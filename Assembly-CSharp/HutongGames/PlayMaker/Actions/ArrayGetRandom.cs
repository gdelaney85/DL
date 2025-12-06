using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061D RID: 1565
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Get a Random item from an Array.")]
	public class ArrayGetRandom : FsmStateAction
	{
		// Token: 0x0600343E RID: 13374 RVA: 0x000E4514 File Offset: 0x000E2714
		public override void Reset()
		{
			this.array = null;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x000E452C File Offset: 0x000E272C
		public override void OnEnter()
		{
			this.DoGetRandomValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000E4548 File Offset: 0x000E2748
		public override void OnUpdate()
		{
			this.DoGetRandomValue();
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x000E4550 File Offset: 0x000E2750
		private void DoGetRandomValue()
		{
			if (this.storeValue.IsNone)
			{
				return;
			}
			this.storeValue.SetValue(this.array.Get(UnityEngine.Random.Range(0, this.array.Length)));
		}

		// Token: 0x0400252F RID: 9519
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array to use.")]
		[RequiredField]
		public FsmArray array;

		// Token: 0x04002530 RID: 9520
		[Tooltip("Store the value in a variable.")]
		[MatchElementType("array")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVar storeValue;

		// Token: 0x04002531 RID: 9521
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
