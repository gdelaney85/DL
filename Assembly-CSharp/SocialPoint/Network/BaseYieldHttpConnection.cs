using System;
using System.Collections;

namespace SocialPoint.Network
{
	// Token: 0x02000522 RID: 1314
	public abstract class BaseYieldHttpConnection : IHttpConnection
	{
		// Token: 0x06002C9F RID: 11423
		public abstract IEnumerator Update();

		// Token: 0x06002CA0 RID: 11424
		public abstract void Cancel();

		// Token: 0x06002CA1 RID: 11425
		public abstract void RemoveEvent();
	}
}
