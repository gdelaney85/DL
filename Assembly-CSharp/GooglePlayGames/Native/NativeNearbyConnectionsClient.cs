using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x0200018B RID: 395
	internal class NativeNearbyConnectionsClient : INearbyConnectionClient
	{
		// Token: 0x06000C8D RID: 3213 RVA: 0x00028D4C File Offset: 0x00026F4C
		internal NativeNearbyConnectionsClient(NearbyConnectionsManager manager)
		{
			this.mManager = Misc.CheckNotNull<NearbyConnectionsManager>(manager);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00028D60 File Offset: 0x00026F60
		public int MaxUnreliableMessagePayloadLength()
		{
			return 1168;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x00028D68 File Offset: 0x00026F68
		public int MaxReliableMessagePayloadLength()
		{
			return 4096;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00028D70 File Offset: 0x00026F70
		public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
		{
			this.InternalSend(recipientEndpointIds, payload, true);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00028D7C File Offset: 0x00026F7C
		public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
		{
			this.InternalSend(recipientEndpointIds, payload, false);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00028D88 File Offset: 0x00026F88
		private void InternalSend(List<string> recipientEndpointIds, byte[] payload, bool isReliable)
		{
			if (recipientEndpointIds == null)
			{
				throw new ArgumentNullException("recipientEndpointIds");
			}
			if (payload == null)
			{
				throw new ArgumentNullException("payload");
			}
			if (recipientEndpointIds.Contains(null))
			{
				throw new InvalidOperationException("Cannot send a message to a null recipient");
			}
			if (recipientEndpointIds.Count == 0)
			{
				Logger.w("Attempted to send a reliable message with no recipients");
				return;
			}
			if (isReliable)
			{
				if (payload.Length > this.MaxReliableMessagePayloadLength())
				{
					throw new InvalidOperationException("cannot send more than " + this.MaxReliableMessagePayloadLength() + " bytes");
				}
			}
			else if (payload.Length > this.MaxUnreliableMessagePayloadLength())
			{
				throw new InvalidOperationException("cannot send more than " + this.MaxUnreliableMessagePayloadLength() + " bytes");
			}
			foreach (string remoteEndpointId in recipientEndpointIds)
			{
				if (isReliable)
				{
					this.mManager.SendReliable(remoteEndpointId, payload);
				}
				else
				{
					this.mManager.SendUnreliable(remoteEndpointId, payload);
				}
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00028EC0 File Offset: 0x000270C0
		public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> requestCallback)
		{
			Misc.CheckNotNull<List<string>>(appIdentifiers, "appIdentifiers");
			Misc.CheckNotNull<Action<AdvertisingResult>>(resultCallback, "resultCallback");
			Misc.CheckNotNull<Action<ConnectionRequest>>(requestCallback, "connectionRequestCallback");
			if (advertisingDuration != null && advertisingDuration.Value.Ticks < 0L)
			{
				throw new InvalidOperationException("advertisingDuration must be positive");
			}
			resultCallback = Callbacks.AsOnGameThreadCallback<AdvertisingResult>(resultCallback);
			requestCallback = Callbacks.AsOnGameThreadCallback<ConnectionRequest>(requestCallback);
			this.mManager.StartAdvertising(name, appIdentifiers.Select(new Func<string, NativeAppIdentifier>(NativeAppIdentifier.FromString)).ToList<NativeAppIdentifier>(), NativeNearbyConnectionsClient.ToTimeoutMillis(advertisingDuration), delegate(long localClientId, NativeStartAdvertisingResult result)
			{
				resultCallback(result.AsResult());
			}, delegate(long localClientId, NativeConnectionRequest request)
			{
				requestCallback(request.AsRequest());
			});
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00028FA4 File Offset: 0x000271A4
		private static long ToTimeoutMillis(TimeSpan? span)
		{
			return (span == null) ? 0L : PInvokeUtilities.ToMilliseconds(span.Value);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00028FC8 File Offset: 0x000271C8
		public void StopAdvertising()
		{
			this.mManager.StopAdvertising();
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00028FD8 File Offset: 0x000271D8
		public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
		{
			Misc.CheckNotNull<string>(remoteEndpointId, "remoteEndpointId");
			Misc.CheckNotNull<byte[]>(payload, "payload");
			Misc.CheckNotNull<Action<ConnectionResponse>>(responseCallback, "responseCallback");
			Misc.CheckNotNull<IMessageListener>(listener, "listener");
			responseCallback = Callbacks.AsOnGameThreadCallback<ConnectionResponse>(responseCallback);
			using (NativeMessageListenerHelper nativeMessageListenerHelper = NativeNearbyConnectionsClient.ToMessageListener(listener))
			{
				this.mManager.SendConnectionRequest(name, remoteEndpointId, payload, delegate(long localClientId, NativeConnectionResponse response)
				{
					responseCallback(response.AsResponse(localClientId));
				}, nativeMessageListenerHelper);
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0002908C File Offset: 0x0002728C
		private static NativeMessageListenerHelper ToMessageListener(IMessageListener listener)
		{
			listener = new NativeNearbyConnectionsClient.OnGameThreadMessageListener(listener);
			NativeMessageListenerHelper nativeMessageListenerHelper = new NativeMessageListenerHelper();
			nativeMessageListenerHelper.SetOnMessageReceivedCallback(delegate(long localClientId, string endpointId, byte[] data, bool isReliable)
			{
				listener.OnMessageReceived(endpointId, data, isReliable);
			});
			nativeMessageListenerHelper.SetOnDisconnectedCallback(delegate(long localClientId, string endpointId)
			{
				listener.OnRemoteEndpointDisconnected(endpointId);
			});
			return nativeMessageListenerHelper;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000290E4 File Offset: 0x000272E4
		public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
		{
			Misc.CheckNotNull<string>(remoteEndpointId, "remoteEndpointId");
			Misc.CheckNotNull<byte[]>(payload, "payload");
			Misc.CheckNotNull<IMessageListener>(listener, "listener");
			Logger.d("Calling AcceptConncectionRequest");
			this.mManager.AcceptConnectionRequest(remoteEndpointId, payload, NativeNearbyConnectionsClient.ToMessageListener(listener));
			Logger.d("Called!");
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0002913C File Offset: 0x0002733C
		public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
		{
			Misc.CheckNotNull<string>(serviceId, "serviceId");
			Misc.CheckNotNull<IDiscoveryListener>(listener, "listener");
			using (NativeEndpointDiscoveryListenerHelper nativeEndpointDiscoveryListenerHelper = NativeNearbyConnectionsClient.ToDiscoveryListener(listener))
			{
				this.mManager.StartDiscovery(serviceId, NativeNearbyConnectionsClient.ToTimeoutMillis(advertisingTimeout), nativeEndpointDiscoveryListenerHelper);
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000291AC File Offset: 0x000273AC
		private static NativeEndpointDiscoveryListenerHelper ToDiscoveryListener(IDiscoveryListener listener)
		{
			listener = new NativeNearbyConnectionsClient.OnGameThreadDiscoveryListener(listener);
			NativeEndpointDiscoveryListenerHelper nativeEndpointDiscoveryListenerHelper = new NativeEndpointDiscoveryListenerHelper();
			nativeEndpointDiscoveryListenerHelper.SetOnEndpointFound(delegate(long localClientId, NativeEndpointDetails endpoint)
			{
				listener.OnEndpointFound(endpoint.ToDetails());
			});
			nativeEndpointDiscoveryListenerHelper.SetOnEndpointLostCallback(delegate(long localClientId, string lostEndpointId)
			{
				listener.OnEndpointLost(lostEndpointId);
			});
			return nativeEndpointDiscoveryListenerHelper;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00029204 File Offset: 0x00027404
		public void StopDiscovery(string serviceId)
		{
			Misc.CheckNotNull<string>(serviceId, "serviceId");
			this.mManager.StopDiscovery(serviceId);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00029220 File Offset: 0x00027420
		public void RejectConnectionRequest(string requestingEndpointId)
		{
			Misc.CheckNotNull<string>(requestingEndpointId, "requestingEndpointId");
			this.mManager.RejectConnectionRequest(requestingEndpointId);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0002923C File Offset: 0x0002743C
		public void DisconnectFromEndpoint(string remoteEndpointId)
		{
			this.mManager.DisconnectFromEndpoint(remoteEndpointId);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0002924C File Offset: 0x0002744C
		public void StopAllConnections()
		{
			this.mManager.StopAllConnections();
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0002925C File Offset: 0x0002745C
		public string LocalEndpointId()
		{
			return this.mManager.LocalEndpointId();
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0002926C File Offset: 0x0002746C
		public string LocalDeviceId()
		{
			return this.mManager.LocalDeviceId();
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0002927C File Offset: 0x0002747C
		public string GetAppBundleId()
		{
			return this.mManager.AppBundleId;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0002928C File Offset: 0x0002748C
		public string GetServiceId()
		{
			return NearbyConnectionsManager.ServiceId;
		}

		// Token: 0x040008F4 RID: 2292
		private readonly NearbyConnectionsManager mManager;

		// Token: 0x0200018C RID: 396
		protected class OnGameThreadMessageListener : IMessageListener
		{
			// Token: 0x06000CA3 RID: 3235 RVA: 0x00029294 File Offset: 0x00027494
			public OnGameThreadMessageListener(IMessageListener listener)
			{
				this.mListener = Misc.CheckNotNull<IMessageListener>(listener);
			}

			// Token: 0x06000CA4 RID: 3236 RVA: 0x000292A8 File Offset: 0x000274A8
			public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnMessageReceived(remoteEndpointId, data, isReliableMessage);
				});
			}

			// Token: 0x06000CA5 RID: 3237 RVA: 0x000292E8 File Offset: 0x000274E8
			public void OnRemoteEndpointDisconnected(string remoteEndpointId)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnRemoteEndpointDisconnected(remoteEndpointId);
				});
			}

			// Token: 0x040008F5 RID: 2293
			private readonly IMessageListener mListener;
		}

		// Token: 0x0200018D RID: 397
		protected class OnGameThreadDiscoveryListener : IDiscoveryListener
		{
			// Token: 0x06000CA6 RID: 3238 RVA: 0x0002931C File Offset: 0x0002751C
			public OnGameThreadDiscoveryListener(IDiscoveryListener listener)
			{
				this.mListener = Misc.CheckNotNull<IDiscoveryListener>(listener);
			}

			// Token: 0x06000CA7 RID: 3239 RVA: 0x00029330 File Offset: 0x00027530
			public void OnEndpointFound(EndpointDetails discoveredEndpoint)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnEndpointFound(discoveredEndpoint);
				});
			}

			// Token: 0x06000CA8 RID: 3240 RVA: 0x00029364 File Offset: 0x00027564
			public void OnEndpointLost(string lostEndpointId)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnEndpointLost(lostEndpointId);
				});
			}

			// Token: 0x040008F6 RID: 2294
			private readonly IDiscoveryListener mListener;
		}
	}
}
