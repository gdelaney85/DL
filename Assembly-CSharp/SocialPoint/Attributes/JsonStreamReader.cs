using System;

namespace SocialPoint.Attributes
{
	// Token: 0x0200048D RID: 1165
	public class JsonStreamReader : FastJsonStreamReader
	{
		// Token: 0x0600263A RID: 9786 RVA: 0x000B390C File Offset: 0x000B1B0C
		public JsonStreamReader(byte[] data) : base(data)
		{
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x000B3918 File Offset: 0x000B1B18
		public JsonStreamReader(string data) : base(data)
		{
		}
	}
}
