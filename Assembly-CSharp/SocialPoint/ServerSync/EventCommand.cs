using System;
using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000564 RID: 1380
	public class EventCommand : Command
	{
		// Token: 0x06002F4A RID: 12106 RVA: 0x000D35C8 File Offset: 0x000D17C8
		public EventCommand(string name, Attr data) : base(EventCommand.TypeName, null, false, true)
		{
			this.Atomic = false;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(EventCommand.NameKey, name);
			attrDic.Set(EventCommand.DataKey, data);
			this.Arguments = attrDic;
		}

		// Token: 0x04002193 RID: 8595
		private static readonly string TypeName = "event";

		// Token: 0x04002194 RID: 8596
		private static readonly string NameKey = "type";

		// Token: 0x04002195 RID: 8597
		private static readonly string DataKey = "data";
	}
}
