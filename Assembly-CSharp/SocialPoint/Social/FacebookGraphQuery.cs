using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Social
{
	// Token: 0x02000571 RID: 1393
	public class FacebookGraphQuery : FacebookRequest
	{
		// Token: 0x06002FD4 RID: 12244 RVA: 0x000D4484 File Offset: 0x000D2684
		public FacebookGraphQuery()
		{
			this.Response = new AttrDic(null);
			this.Params = new AttrDic(null);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000D44A4 File Offset: 0x000D26A4
		public FacebookGraphQuery(string path, FacebookGraphQuery.MethodType method) : this()
		{
			this.Path = path;
			this.Method = method;
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002FD6 RID: 12246 RVA: 0x000D44BC File Offset: 0x000D26BC
		// (set) Token: 0x06002FD7 RID: 12247 RVA: 0x000D44C4 File Offset: 0x000D26C4
		public string Path { get; set; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002FD8 RID: 12248 RVA: 0x000D44D0 File Offset: 0x000D26D0
		// (set) Token: 0x06002FD9 RID: 12249 RVA: 0x000D44D8 File Offset: 0x000D26D8
		public FacebookGraphQuery.MethodType Method { get; set; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x000D44E4 File Offset: 0x000D26E4
		// (set) Token: 0x06002FDB RID: 12251 RVA: 0x000D44EC File Offset: 0x000D26EC
		public AttrDic Response { get; set; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002FDC RID: 12252 RVA: 0x000D44F8 File Offset: 0x000D26F8
		// (set) Token: 0x06002FDD RID: 12253 RVA: 0x000D4500 File Offset: 0x000D2700
		public AttrDic Params { get; set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002FDE RID: 12254 RVA: 0x000D450C File Offset: 0x000D270C
		public Dictionary<string, string> FlatParams
		{
			get
			{
				byte[] array = new UrlQueryAttrSerializer().Serialize(this.Params);
				return StringUtils.QueryToDictionary(array.ToString());
			}
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000D4538 File Offset: 0x000D2738
		public void AddParam(string key, string value)
		{
			this.Params.SetValue(key, value);
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000D4548 File Offset: 0x000D2748
		public bool HasResponse()
		{
			return this.Response.Count > 0;
		}

		// Token: 0x02000572 RID: 1394
		public enum MethodType
		{
			// Token: 0x040021D5 RID: 8661
			GET,
			// Token: 0x040021D6 RID: 8662
			POST,
			// Token: 0x040021D7 RID: 8663
			DELETE
		}
	}
}
