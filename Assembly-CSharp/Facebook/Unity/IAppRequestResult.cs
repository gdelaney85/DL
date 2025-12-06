using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x020000B0 RID: 176
	public interface IAppRequestResult : IResult
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060006C2 RID: 1730
		string RequestID { get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060006C3 RID: 1731
		IEnumerable<string> To { get; }
	}
}
