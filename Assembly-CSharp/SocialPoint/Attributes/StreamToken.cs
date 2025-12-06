using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000487 RID: 1159
	public enum StreamToken
	{
		// Token: 0x04001B9B RID: 7067
		None,
		// Token: 0x04001B9C RID: 7068
		ObjectStart,
		// Token: 0x04001B9D RID: 7069
		PropertyName,
		// Token: 0x04001B9E RID: 7070
		ObjectEnd,
		// Token: 0x04001B9F RID: 7071
		ArrayStart,
		// Token: 0x04001BA0 RID: 7072
		ArrayEnd,
		// Token: 0x04001BA1 RID: 7073
		Int,
		// Token: 0x04001BA2 RID: 7074
		Long,
		// Token: 0x04001BA3 RID: 7075
		Double,
		// Token: 0x04001BA4 RID: 7076
		String,
		// Token: 0x04001BA5 RID: 7077
		Boolean,
		// Token: 0x04001BA6 RID: 7078
		Null
	}
}
