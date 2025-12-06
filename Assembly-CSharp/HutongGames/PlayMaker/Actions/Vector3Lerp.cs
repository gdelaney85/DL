using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200087A RID: 2170
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Linearly interpolates between 2 vectors.")]
	public class Vector3Lerp : FsmStateAction
	{
		// Token: 0x06003E49 RID: 15945 RVA: 0x00107BF8 File Offset: 0x00105DF8
		public override void Reset()
		{
			this.fromVector = new FsmVector3
			{
				UseVariable = true
			};
			this.toVector = new FsmVector3
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x00107C3C File Offset: 0x00105E3C
		public override void OnEnter()
		{
			this.DoVector3Lerp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x00107C58 File Offset: 0x00105E58
		public override void OnUpdate()
		{
			this.DoVector3Lerp();
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x00107C60 File Offset: 0x00105E60
		private void DoVector3Lerp()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector.Value, this.toVector.Value, this.amount.Value);
		}

		// Token: 0x04002FFF RID: 12287
		[RequiredField]
		[Tooltip("First Vector.")]
		public FsmVector3 fromVector;

		// Token: 0x04003000 RID: 12288
		[Tooltip("Second Vector.")]
		[RequiredField]
		public FsmVector3 toVector;

		// Token: 0x04003001 RID: 12289
		[Tooltip("Interpolate between From Vector and ToVector by this amount. Value is clamped to 0-1 range. 0 = From Vector; 1 = To Vector; 0.5 = half way between.")]
		[RequiredField]
		public FsmFloat amount;

		// Token: 0x04003002 RID: 12290
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in this vector variable.")]
		public FsmVector3 storeResult;

		// Token: 0x04003003 RID: 12291
		[Tooltip("Repeat every frame. Useful if any of the values are changing.")]
		public bool everyFrame;
	}
}
