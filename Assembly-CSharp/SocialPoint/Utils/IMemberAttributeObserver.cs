using System;

namespace SocialPoint.Utils
{
	// Token: 0x020005A1 RID: 1441
	public interface IMemberAttributeObserver<A> : IDisposable, ICloneable where A : Attribute
	{
		// Token: 0x0600317D RID: 12669
		bool Supports(object obj, A attr);

		// Token: 0x0600317E RID: 12670
		object Apply(object obj, A attr);
	}
}
