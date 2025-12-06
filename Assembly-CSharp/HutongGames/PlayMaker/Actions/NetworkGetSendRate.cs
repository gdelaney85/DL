using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000758 RID: 1880
	[Tooltip("Store the current send rate for all NetworkViews")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetSendRate : FsmStateAction
	{
		// Token: 0x06003935 RID: 14645 RVA: 0x000F587C File Offset: 0x000F3A7C
		public override void Reset()
		{
			this.sendRate = null;
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x000F5888 File Offset: 0x000F3A88
		public override void OnEnter()
		{
			this.DoGetSendRate();
			base.Finish();
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000F5898 File Offset: 0x000F3A98
		private void DoGetSendRate()
		{
			this.sendRate.Value = Network.sendRate;
		}

		// Token: 0x04002AAB RID: 10923
		[Tooltip("Store the current send rate for NetworkViews")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat sendRate;
	}
}
