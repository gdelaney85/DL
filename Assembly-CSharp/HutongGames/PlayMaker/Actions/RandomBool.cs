using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B7 RID: 1975
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets a Bool Variable to True or False randomly.")]
	public class RandomBool : FsmStateAction
	{
		// Token: 0x06003AF2 RID: 15090 RVA: 0x000FC280 File Offset: 0x000FA480
		public override void Reset()
		{
			this.storeResult = null;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x000FC28C File Offset: 0x000FA48C
		public override void OnEnter()
		{
			this.storeResult.Value = (UnityEngine.Random.Range(0, 100) < 50);
			base.Finish();
		}

		// Token: 0x04002C85 RID: 11397
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
