using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x020000B7 RID: 183
	public interface IResult
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060006C9 RID: 1737
		string Error { get; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060006CA RID: 1738
		IDictionary<string, object> ResultDictionary { get; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060006CB RID: 1739
		string RawResult { get; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060006CC RID: 1740
		bool Cancelled { get; }
	}
}
