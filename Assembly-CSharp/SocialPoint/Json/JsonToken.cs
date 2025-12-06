using System;

namespace SocialPoint.Json
{
	// Token: 0x0200059C RID: 1436
	public enum JsonToken
	{
		// Token: 0x04002270 RID: 8816
		None,
		// Token: 0x04002271 RID: 8817
		ObjectStart,
		// Token: 0x04002272 RID: 8818
		PropertyName,
		// Token: 0x04002273 RID: 8819
		ObjectEnd,
		// Token: 0x04002274 RID: 8820
		ArrayStart,
		// Token: 0x04002275 RID: 8821
		ArrayEnd,
		// Token: 0x04002276 RID: 8822
		Int,
		// Token: 0x04002277 RID: 8823
		Long,
		// Token: 0x04002278 RID: 8824
		Double,
		// Token: 0x04002279 RID: 8825
		String,
		// Token: 0x0400227A RID: 8826
		Boolean,
		// Token: 0x0400227B RID: 8827
		Null
	}
}
