using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x020000AF RID: 175
	public interface IAppLinkResult : IResult
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060006BE RID: 1726
		string Url { get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060006BF RID: 1727
		string TargetUrl { get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060006C0 RID: 1728
		string Ref { get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060006C1 RID: 1729
		IDictionary<string, object> Extras { get; }
	}
}
