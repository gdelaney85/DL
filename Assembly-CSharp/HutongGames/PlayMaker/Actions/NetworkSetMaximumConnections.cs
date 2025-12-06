using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000763 RID: 1891
	[Tooltip("Set the maximum amount of connections/players allowed.\n\nThis cannot be set higher than the connection count given in Launch Server.\n\nSetting it to 0 means no new connections can be made but the existing ones stay connected.\n\nSetting it to -1 means the maximum connections count is set to the same number of current open connections. In that case, if a players drops then the slot is still open for him.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetMaximumConnections : FsmStateAction
	{
		// Token: 0x0600395B RID: 14683 RVA: 0x000F5ECC File Offset: 0x000F40CC
		public override void Reset()
		{
			this.maximumConnections = 32;
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x000F5EDC File Offset: 0x000F40DC
		public override void OnEnter()
		{
			if (this.maximumConnections.Value < -1)
			{
				this.LogWarning("Network Maximum connections can not be less than -1");
				this.maximumConnections.Value = -1;
			}
			Network.maxConnections = this.maximumConnections.Value;
			base.Finish();
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x000F5F28 File Offset: 0x000F4128
		public override string ErrorCheck()
		{
			if (this.maximumConnections.Value < -1)
			{
				return "Network Maximum connections can not be less than -1";
			}
			return string.Empty;
		}

		// Token: 0x04002ACC RID: 10956
		[Tooltip("The maximum amount of connections/players allowed.")]
		public FsmInt maximumConnections;
	}
}
