using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000481 RID: 1153
	public class FastJsonAttrParser : StreamReaderAttrParser
	{
		// Token: 0x06002608 RID: 9736 RVA: 0x000B2E9C File Offset: 0x000B109C
		protected override IStreamReader CreateStreamReader(string data)
		{
			return new FastJsonStreamReader(data);
		}
	}
}
