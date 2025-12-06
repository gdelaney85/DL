using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B9 RID: 1977
	[Tooltip("Sets a Float Variable to a random value between Min/Max.")]
	[ActionCategory(ActionCategory.Math)]
	public class RandomFloat : FsmStateAction
	{
		// Token: 0x06003AFA RID: 15098 RVA: 0x000FC400 File Offset: 0x000FA600
		public override void Reset()
		{
			this.min = 0f;
			this.max = 1f;
			this.storeResult = null;
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x000FC42C File Offset: 0x000FA62C
		public override void OnEnter()
		{
			this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value);
			base.Finish();
		}

		// Token: 0x04002C8B RID: 11403
		[RequiredField]
		public FsmFloat min;

		// Token: 0x04002C8C RID: 11404
		[RequiredField]
		public FsmFloat max;

		// Token: 0x04002C8D RID: 11405
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;
	}
}
