using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x020000B1 RID: 177
	public interface IGraphResult : IResult
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060006C4 RID: 1732
		IList<object> ResultList { get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060006C5 RID: 1733
		Texture2D Texture { get; }
	}
}
