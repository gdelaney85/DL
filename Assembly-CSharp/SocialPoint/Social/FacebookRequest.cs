using System;
using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	// Token: 0x0200056D RID: 1389
	public class FacebookRequest
	{
		// Token: 0x06002F94 RID: 12180 RVA: 0x000D3FC8 File Offset: 0x000D21C8
		public FacebookRequest()
		{
			this.AdditionalData = new AttrDic(null);
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x000D3FDC File Offset: 0x000D21DC
		// (set) Token: 0x06002F96 RID: 12182 RVA: 0x000D3FE4 File Offset: 0x000D21E4
		public AttrDic AdditionalData { get; private set; }

		// Token: 0x06002F97 RID: 12183 RVA: 0x000D3FF0 File Offset: 0x000D21F0
		public string AdditionalDataToString()
		{
			return this.AdditionalData.ToString();
		}
	}
}
