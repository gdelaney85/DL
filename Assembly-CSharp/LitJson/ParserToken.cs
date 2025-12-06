using System;

namespace LitJson
{
	// Token: 0x0200027C RID: 636
	internal enum ParserToken
	{
		// Token: 0x04000E6D RID: 3693
		None = 65536,
		// Token: 0x04000E6E RID: 3694
		Number,
		// Token: 0x04000E6F RID: 3695
		True,
		// Token: 0x04000E70 RID: 3696
		False,
		// Token: 0x04000E71 RID: 3697
		Null,
		// Token: 0x04000E72 RID: 3698
		CharSeq,
		// Token: 0x04000E73 RID: 3699
		Char,
		// Token: 0x04000E74 RID: 3700
		Text,
		// Token: 0x04000E75 RID: 3701
		Object,
		// Token: 0x04000E76 RID: 3702
		ObjectPrime,
		// Token: 0x04000E77 RID: 3703
		Pair,
		// Token: 0x04000E78 RID: 3704
		PairRest,
		// Token: 0x04000E79 RID: 3705
		Array,
		// Token: 0x04000E7A RID: 3706
		ArrayPrime,
		// Token: 0x04000E7B RID: 3707
		Value,
		// Token: 0x04000E7C RID: 3708
		ValueRest,
		// Token: 0x04000E7D RID: 3709
		String,
		// Token: 0x04000E7E RID: 3710
		End,
		// Token: 0x04000E7F RID: 3711
		Epsilon
	}
}
