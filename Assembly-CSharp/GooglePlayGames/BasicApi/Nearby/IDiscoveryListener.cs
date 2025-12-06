using System;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F6 RID: 246
	public interface IDiscoveryListener
	{
		// Token: 0x06000895 RID: 2197
		void OnEndpointFound(EndpointDetails discoveredEndpoint);

		// Token: 0x06000896 RID: 2198
		void OnEndpointLost(string lostEndpointId);
	}
}
