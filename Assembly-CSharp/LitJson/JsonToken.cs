using System;

namespace LitJson
{
	// Token: 0x02000275 RID: 629
	public enum JsonToken
	{
		// Token: 0x04000E29 RID: 3625
		None,
		// Token: 0x04000E2A RID: 3626
		ObjectStart,
		// Token: 0x04000E2B RID: 3627
		PropertyName,
		// Token: 0x04000E2C RID: 3628
		ObjectEnd,
		// Token: 0x04000E2D RID: 3629
		ArrayStart,
		// Token: 0x04000E2E RID: 3630
		ArrayEnd,
		// Token: 0x04000E2F RID: 3631
		Int,
		// Token: 0x04000E30 RID: 3632
		Long,
		// Token: 0x04000E31 RID: 3633
		Double,
		// Token: 0x04000E32 RID: 3634
		String,
		// Token: 0x04000E33 RID: 3635
		Boolean,
		// Token: 0x04000E34 RID: 3636
		Null
	}
}
