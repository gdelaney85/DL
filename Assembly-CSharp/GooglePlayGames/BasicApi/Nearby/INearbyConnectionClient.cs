using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F4 RID: 244
	public interface INearbyConnectionClient
	{
		// Token: 0x06000882 RID: 2178
		int MaxUnreliableMessagePayloadLength();

		// Token: 0x06000883 RID: 2179
		int MaxReliableMessagePayloadLength();

		// Token: 0x06000884 RID: 2180
		void SendReliable(List<string> recipientEndpointIds, byte[] payload);

		// Token: 0x06000885 RID: 2181
		void SendUnreliable(List<string> recipientEndpointIds, byte[] payload);

		// Token: 0x06000886 RID: 2182
		void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback);

		// Token: 0x06000887 RID: 2183
		void StopAdvertising();

		// Token: 0x06000888 RID: 2184
		void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener);

		// Token: 0x06000889 RID: 2185
		void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener);

		// Token: 0x0600088A RID: 2186
		void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener);

		// Token: 0x0600088B RID: 2187
		void StopDiscovery(string serviceId);

		// Token: 0x0600088C RID: 2188
		void RejectConnectionRequest(string requestingEndpointId);

		// Token: 0x0600088D RID: 2189
		void DisconnectFromEndpoint(string remoteEndpointId);

		// Token: 0x0600088E RID: 2190
		void StopAllConnections();

		// Token: 0x0600088F RID: 2191
		string LocalEndpointId();

		// Token: 0x06000890 RID: 2192
		string LocalDeviceId();

		// Token: 0x06000891 RID: 2193
		string GetAppBundleId();

		// Token: 0x06000892 RID: 2194
		string GetServiceId();
	}
}
