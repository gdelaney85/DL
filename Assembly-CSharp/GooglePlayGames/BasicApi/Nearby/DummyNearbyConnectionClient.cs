using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F2 RID: 242
	public class DummyNearbyConnectionClient : INearbyConnectionClient
	{
		// Token: 0x0600086C RID: 2156 RVA: 0x00022E80 File Offset: 0x00021080
		public int MaxUnreliableMessagePayloadLength()
		{
			return 1168;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00022E88 File Offset: 0x00021088
		public int MaxReliableMessagePayloadLength()
		{
			return 4096;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00022E90 File Offset: 0x00021090
		public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
		{
			Debug.LogError("SendReliable called from dummy implementation");
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00022E9C File Offset: 0x0002109C
		public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
		{
			Debug.LogError("SendUnreliable called from dummy implementation");
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00022EA8 File Offset: 0x000210A8
		public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback)
		{
			AdvertisingResult obj = new AdvertisingResult(ResponseStatus.LicenseCheckFailed, string.Empty);
			resultCallback(obj);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00022ECC File Offset: 0x000210CC
		public void StopAdvertising()
		{
			Debug.LogError("StopAvertising in dummy implementation called");
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00022ED8 File Offset: 0x000210D8
		public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
		{
			Debug.LogError("SendConnectionRequest called from dummy implementation");
			if (responseCallback != null)
			{
				ConnectionResponse obj = ConnectionResponse.Rejected(0L, string.Empty);
				responseCallback(obj);
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00022F0C File Offset: 0x0002110C
		public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
		{
			Debug.LogError("AcceptConnectionRequest in dummy implementation called");
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00022F18 File Offset: 0x00021118
		public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
		{
			Debug.LogError("StartDiscovery in dummy implementation called");
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00022F24 File Offset: 0x00021124
		public void StopDiscovery(string serviceId)
		{
			Debug.LogError("StopDiscovery in dummy implementation called");
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00022F30 File Offset: 0x00021130
		public void RejectConnectionRequest(string requestingEndpointId)
		{
			Debug.LogError("RejectConnectionRequest in dummy implementation called");
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00022F3C File Offset: 0x0002113C
		public void DisconnectFromEndpoint(string remoteEndpointId)
		{
			Debug.LogError("DisconnectFromEndpoint in dummy implementation called");
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00022F48 File Offset: 0x00021148
		public void StopAllConnections()
		{
			Debug.LogError("StopAllConnections in dummy implementation called");
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00022F54 File Offset: 0x00021154
		public string LocalEndpointId()
		{
			return string.Empty;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00022F5C File Offset: 0x0002115C
		public string LocalDeviceId()
		{
			return "DummyDevice";
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00022F64 File Offset: 0x00021164
		public string GetAppBundleId()
		{
			return "dummy.bundle.id";
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00022F6C File Offset: 0x0002116C
		public string GetServiceId()
		{
			return "dummy.service.id";
		}
	}
}
