using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086A RID: 2154
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Linearly interpolates between 2 vectors.")]
	public class Vector2Lerp : FsmStateAction
	{
		// Token: 0x06003E08 RID: 15880 RVA: 0x00106D6C File Offset: 0x00104F6C
		public override void Reset()
		{
			this.fromVector = new FsmVector2
			{
				UseVariable = true
			};
			this.toVector = new FsmVector2
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x00106DB0 File Offset: 0x00104FB0
		public override void OnEnter()
		{
			this.DoVector2Lerp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x00106DCC File Offset: 0x00104FCC
		public override void OnUpdate()
		{
			this.DoVector2Lerp();
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x00106DD4 File Offset: 0x00104FD4
		private void DoVector2Lerp()
		{
			this.storeResult.Value = Vector2.Lerp(this.fromVector.Value, this.toVector.Value, this.amount.Value);
		}

		// Token: 0x04002FB8 RID: 12216
		[Tooltip("First Vector.")]
		[RequiredField]
		public FsmVector2 fromVector;

		// Token: 0x04002FB9 RID: 12217
		[Tooltip("Second Vector.")]
		[RequiredField]
		public FsmVector2 toVector;

		// Token: 0x04002FBA RID: 12218
		[Tooltip("Interpolate between From Vector and ToVector by this amount. Value is clamped to 0-1 range. 0 = From Vector; 1 = To Vector; 0.5 = half way between.")]
		[RequiredField]
		public FsmFloat amount;

		// Token: 0x04002FBB RID: 12219
		[Tooltip("Store the result in this vector variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector2 storeResult;

		// Token: 0x04002FBC RID: 12220
		[Tooltip("Repeat every frame. Useful if any of the values are changing.")]
		public bool everyFrame;
	}
}
