using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x020000A8 RID: 168
	internal class AppLinkResult : ResultBase, IAppLinkResult, IResult
	{
		// Token: 0x060006A5 RID: 1701 RVA: 0x0001FF9C File Offset: 0x0001E19C
		public AppLinkResult(string result) : base(result)
		{
			if (this.ResultDictionary != null)
			{
				string url;
				if (this.ResultDictionary.TryGetValue("url", out url))
				{
					this.Url = url;
				}
				string targetUrl;
				if (this.ResultDictionary.TryGetValue("target_url", out targetUrl))
				{
					this.TargetUrl = targetUrl;
				}
				string @ref;
				if (this.ResultDictionary.TryGetValue("ref", out @ref))
				{
					this.Ref = @ref;
				}
				IDictionary<string, object> extras;
				if (this.ResultDictionary.TryGetValue("extras", out extras))
				{
					this.Extras = extras;
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00020034 File Offset: 0x0001E234
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0002003C File Offset: 0x0001E23C
		public string Url { get; private set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00020048 File Offset: 0x0001E248
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00020050 File Offset: 0x0001E250
		public string TargetUrl { get; private set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0002005C File Offset: 0x0001E25C
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00020064 File Offset: 0x0001E264
		public string Ref { get; private set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00020070 File Offset: 0x0001E270
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00020078 File Offset: 0x0001E278
		public IDictionary<string, object> Extras { get; private set; }
	}
}
