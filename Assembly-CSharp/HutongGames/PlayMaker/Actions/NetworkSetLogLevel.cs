using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000762 RID: 1890
	[Tooltip("Set the log level for network messages. Default is Off.\n\nOff: Only report errors, otherwise silent.\n\nInformational: Report informational messages like connectivity events.\n\nFull: Full debug level logging down to each individual message being reported.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetLogLevel : FsmStateAction
	{
		// Token: 0x06003958 RID: 14680 RVA: 0x000F5EA4 File Offset: 0x000F40A4
		public override void Reset()
		{
			this.logLevel = NetworkLogLevel.Off;
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x000F5EB0 File Offset: 0x000F40B0
		public override void OnEnter()
		{
			Network.logLevel = this.logLevel;
			base.Finish();
		}

		// Token: 0x04002ACB RID: 10955
		[Tooltip("The log level")]
		public NetworkLogLevel logLevel;
	}
}
