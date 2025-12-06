using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000484 RID: 1156
	public interface IAttrParser
	{
		// Token: 0x0600261C RID: 9756
		Attr Parse(byte[] data);

		// Token: 0x0600261D RID: 9757
		Attr ParseString(string data);
	}
}
