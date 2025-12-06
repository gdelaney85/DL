using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000488 RID: 1160
	public interface IStreamReader
	{
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06002624 RID: 9764
		StreamToken Token { get; }

		// Token: 0x06002625 RID: 9765
		bool Read();

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06002626 RID: 9766
		object Value { get; }
	}
}
