using System;
using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000569 RID: 1385
	public class PushEnabledCommand : Command
	{
		// Token: 0x06002F6A RID: 12138 RVA: 0x000D3BBC File Offset: 0x000D1DBC
		public PushEnabledCommand(string token) : base(PushEnabledCommand.TypeName, null, false, true)
		{
			this.Atomic = true;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(PushEnabledCommand.TokenKey, token);
			this.Arguments = attrDic;
		}

		// Token: 0x040021A3 RID: 8611
		private static readonly string TypeName = "push_enabled";

		// Token: 0x040021A4 RID: 8612
		private static readonly string TokenKey = "token";
	}
}
