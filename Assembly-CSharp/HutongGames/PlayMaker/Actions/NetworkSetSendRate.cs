using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000765 RID: 1893
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Set the send rate for all networkViews. Default is 15")]
	public class NetworkSetSendRate : FsmStateAction
	{
		// Token: 0x06003962 RID: 14690 RVA: 0x000F5F80 File Offset: 0x000F4180
		public override void Reset()
		{
			this.sendRate = 15f;
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x000F5F94 File Offset: 0x000F4194
		public override void OnEnter()
		{
			this.DoSetSendRate();
			base.Finish();
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x000F5FA4 File Offset: 0x000F41A4
		private void DoSetSendRate()
		{
			Network.sendRate = this.sendRate.Value;
		}

		// Token: 0x04002ACE RID: 10958
		[Tooltip("The send rate for all networkViews")]
		[RequiredField]
		public FsmFloat sendRate;
	}
}
