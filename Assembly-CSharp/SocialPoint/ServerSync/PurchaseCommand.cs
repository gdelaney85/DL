using System;
using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000568 RID: 1384
	public class PurchaseCommand : Command
	{
		// Token: 0x06002F68 RID: 12136 RVA: 0x000D3B50 File Offset: 0x000D1D50
		public PurchaseCommand(string receipt, string store) : base(PurchaseCommand.TypeName, null, false, true)
		{
			this.Atomic = false;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(PurchaseCommand.ReceiptKey, receipt);
			attrDic.SetValue(PurchaseCommand.GatewayKey, store);
			this.Arguments = attrDic;
		}

		// Token: 0x040021A0 RID: 8608
		private static readonly string TypeName = "purchase";

		// Token: 0x040021A1 RID: 8609
		private static readonly string ReceiptKey = "receipt";

		// Token: 0x040021A2 RID: 8610
		private static readonly string GatewayKey = "gateway";
	}
}
