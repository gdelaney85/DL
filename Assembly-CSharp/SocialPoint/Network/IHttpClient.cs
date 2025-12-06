using System;

namespace SocialPoint.Network
{
	// Token: 0x02000530 RID: 1328
	public interface IHttpClient : IDisposable
	{
		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06002D1D RID: 11549
		// (remove) Token: 0x06002D1E RID: 11550
		event HttpRequestDelegate RequestSetup;

		// Token: 0x06002D1F RID: 11551
		IHttpConnection Send(HttpRequest request, HttpResponseDelegate del = null);

		// Token: 0x17000739 RID: 1849
		// (set) Token: 0x06002D20 RID: 11552
		[Obsolete("Please use the RequestSetup event to set default request values")]
		string DefaultProxy { set; }
	}
}
