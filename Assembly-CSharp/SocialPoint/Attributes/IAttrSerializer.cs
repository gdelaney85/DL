using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000485 RID: 1157
	public interface IAttrSerializer
	{
		// Token: 0x0600261E RID: 9758
		byte[] Serialize(Attr attr);

		// Token: 0x0600261F RID: 9759
		string SerializeString(Attr attr);
	}
}
