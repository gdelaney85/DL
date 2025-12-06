using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BA RID: 1978
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets an Integer Variable to a random value between Min/Max.")]
	public class RandomInt : FsmStateAction
	{
		// Token: 0x06003AFD RID: 15101 RVA: 0x000FC470 File Offset: 0x000FA670
		public override void Reset()
		{
			this.min = 0;
			this.max = 100;
			this.storeResult = null;
			this.inclusiveMax = false;
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x000FC49C File Offset: 0x000FA69C
		public override void OnEnter()
		{
			this.storeResult.Value = ((!this.inclusiveMax) ? UnityEngine.Random.Range(this.min.Value, this.max.Value) : UnityEngine.Random.Range(this.min.Value, this.max.Value + 1));
			base.Finish();
		}

		// Token: 0x04002C8E RID: 11406
		[RequiredField]
		public FsmInt min;

		// Token: 0x04002C8F RID: 11407
		[RequiredField]
		public FsmInt max;

		// Token: 0x04002C90 RID: 11408
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;

		// Token: 0x04002C91 RID: 11409
		[Tooltip("Should the Max value be included in the possible results?")]
		public bool inclusiveMax;
	}
}
