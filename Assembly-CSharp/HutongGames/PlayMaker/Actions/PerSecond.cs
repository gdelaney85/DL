using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076C RID: 1900
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Multiplies a Float by Time.deltaTime to use in frame-rate independent operations. E.g., 10 becomes 10 units per second.")]
	public class PerSecond : FsmStateAction
	{
		// Token: 0x0600397E RID: 14718 RVA: 0x000F6374 File Offset: 0x000F4574
		public override void Reset()
		{
			this.floatValue = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000F638C File Offset: 0x000F458C
		public override void OnEnter()
		{
			this.DoPerSecond();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000F63A8 File Offset: 0x000F45A8
		public override void OnUpdate()
		{
			this.DoPerSecond();
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x000F63B0 File Offset: 0x000F45B0
		private void DoPerSecond()
		{
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.floatValue.Value * Time.deltaTime;
		}

		// Token: 0x04002AE5 RID: 10981
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002AE6 RID: 10982
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x04002AE7 RID: 10983
		public bool everyFrame;
	}
}
