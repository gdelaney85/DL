using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000486 RID: 1158
	public interface IAttrStorage
	{
		// Token: 0x06002620 RID: 9760
		Attr Load(string key);

		// Token: 0x06002621 RID: 9761
		void Save(string key, Attr attr);

		// Token: 0x06002622 RID: 9762
		void Remove(string key);

		// Token: 0x06002623 RID: 9763
		bool Has(string key);
	}
}
