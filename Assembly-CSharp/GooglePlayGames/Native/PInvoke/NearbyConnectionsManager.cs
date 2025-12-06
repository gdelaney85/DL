using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using UnityEngine;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001CA RID: 458
	internal class NearbyConnectionsManager : BaseReferenceHolder
	{
		// Token: 0x06000EFD RID: 3837 RVA: 0x0002F540 File Offset: 0x0002D740
		internal NearbyConnectionsManager(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0002F558 File Offset: 0x0002D758
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnections.NearbyConnections_Dispose(selfPointer);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0002F560 File Offset: 0x0002D760
		internal void SendUnreliable(string remoteEndpointId, byte[] payload)
		{
			NearbyConnections.NearbyConnections_SendUnreliableMessage(base.SelfPtr(), remoteEndpointId, payload, new UIntPtr((ulong)((long)payload.Length)));
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0002F578 File Offset: 0x0002D778
		internal void SendReliable(string remoteEndpointId, byte[] payload)
		{
			NearbyConnections.NearbyConnections_SendReliableMessage(base.SelfPtr(), remoteEndpointId, payload, new UIntPtr((ulong)((long)payload.Length)));
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0002F590 File Offset: 0x0002D790
		internal void StartAdvertising(string name, List<NativeAppIdentifier> appIds, long advertisingDuration, Action<long, NativeStartAdvertisingResult> advertisingCallback, Action<long, NativeConnectionRequest> connectionRequestCallback)
		{
			NearbyConnections.NearbyConnections_StartAdvertising(base.SelfPtr(), name, (from id in appIds
			select id.AsPointer()).ToArray<IntPtr>(), new UIntPtr((ulong)((long)appIds.Count)), advertisingDuration, new NearbyConnectionTypes.StartAdvertisingCallback(NearbyConnectionsManager.InternalStartAdvertisingCallback), Callbacks.ToIntPtr<long, NativeStartAdvertisingResult>(advertisingCallback, new Func<IntPtr, NativeStartAdvertisingResult>(NativeStartAdvertisingResult.FromPointer)), new NearbyConnectionTypes.ConnectionRequestCallback(NearbyConnectionsManager.InternalConnectionRequestCallback), Callbacks.ToIntPtr<long, NativeConnectionRequest>(connectionRequestCallback, new Func<IntPtr, NativeConnectionRequest>(NativeConnectionRequest.FromPointer)));
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0002F61C File Offset: 0x0002D81C
		[MonoPInvokeCallback(typeof(NearbyConnectionTypes.StartAdvertisingCallback))]
		private static void InternalStartAdvertisingCallback(long id, IntPtr result, IntPtr userData)
		{
			Callbacks.PerformInternalCallback<long>("NearbyConnectionsManager#InternalStartAdvertisingCallback", Callbacks.Type.Permanent, id, result, userData);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0002F62C File Offset: 0x0002D82C
		[MonoPInvokeCallback(typeof(NearbyConnectionTypes.ConnectionRequestCallback))]
		private static void InternalConnectionRequestCallback(long id, IntPtr result, IntPtr userData)
		{
			Callbacks.PerformInternalCallback<long>("NearbyConnectionsManager#InternalConnectionRequestCallback", Callbacks.Type.Permanent, id, result, userData);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0002F63C File Offset: 0x0002D83C
		internal void StopAdvertising()
		{
			NearbyConnections.NearbyConnections_StopAdvertising(base.SelfPtr());
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0002F64C File Offset: 0x0002D84C
		internal void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<long, NativeConnectionResponse> callback, NativeMessageListenerHelper listener)
		{
			NearbyConnections.NearbyConnections_SendConnectionRequest(base.SelfPtr(), name, remoteEndpointId, payload, new UIntPtr((ulong)((long)payload.Length)), new NearbyConnectionTypes.ConnectionResponseCallback(NearbyConnectionsManager.InternalConnectResponseCallback), Callbacks.ToIntPtr<long, NativeConnectionResponse>(callback, new Func<IntPtr, NativeConnectionResponse>(NativeConnectionResponse.FromPointer)), listener.AsPointer());
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0002F698 File Offset: 0x0002D898
		[MonoPInvokeCallback(typeof(NearbyConnectionTypes.ConnectionResponseCallback))]
		private static void InternalConnectResponseCallback(long localClientId, IntPtr response, IntPtr userData)
		{
			Callbacks.PerformInternalCallback<long>("NearbyConnectionManager#InternalConnectResponseCallback", Callbacks.Type.Temporary, localClientId, response, userData);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0002F6A8 File Offset: 0x0002D8A8
		internal void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, NativeMessageListenerHelper listener)
		{
			NearbyConnections.NearbyConnections_AcceptConnectionRequest(base.SelfPtr(), remoteEndpointId, payload, new UIntPtr((ulong)((long)payload.Length)), listener.AsPointer());
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0002F6D4 File Offset: 0x0002D8D4
		internal void DisconnectFromEndpoint(string remoteEndpointId)
		{
			NearbyConnections.NearbyConnections_Disconnect(base.SelfPtr(), remoteEndpointId);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0002F6E4 File Offset: 0x0002D8E4
		internal void StopAllConnections()
		{
			NearbyConnections.NearbyConnections_Stop(base.SelfPtr());
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0002F6F4 File Offset: 0x0002D8F4
		internal void StartDiscovery(string serviceId, long duration, NativeEndpointDiscoveryListenerHelper listener)
		{
			NearbyConnections.NearbyConnections_StartDiscovery(base.SelfPtr(), serviceId, duration, listener.AsPointer());
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0002F714 File Offset: 0x0002D914
		internal void StopDiscovery(string serviceId)
		{
			NearbyConnections.NearbyConnections_StopDiscovery(base.SelfPtr(), serviceId);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x0002F724 File Offset: 0x0002D924
		internal void RejectConnectionRequest(string remoteEndpointId)
		{
			NearbyConnections.NearbyConnections_RejectConnectionRequest(base.SelfPtr(), remoteEndpointId);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0002F734 File Offset: 0x0002D934
		internal void Shutdown()
		{
			NearbyConnections.NearbyConnections_Stop(base.SelfPtr());
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0002F744 File Offset: 0x0002D944
		internal string LocalEndpointId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnections.NearbyConnections_GetLocalEndpointId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0002F758 File Offset: 0x0002D958
		internal string LocalDeviceId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnections.NearbyConnections_GetLocalDeviceId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0002F76C File Offset: 0x0002D96C
		public string AppBundleId
		{
			get
			{
				string result;
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					result = @static.Call<string>("getPackageName", new object[0]);
				}
				return result;
			}
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
		internal static string ReadServiceId()
		{
			Debug.Log("Initializing ServiceId property!!!!");
			string result;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					string text = @static.Call<string>("getPackageName", new object[0]);
					AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]);
					AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationInfo", new object[]
					{
						text,
						128
					});
					AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("metaData");
					string text2 = androidJavaObject3.Call<string>("getString", new object[]
					{
						"com.google.android.gms.nearby.connection.SERVICE_ID"
					});
					Debug.Log("SystemId from Manifest: " + text2);
					result = text2;
				}
			}
			return result;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0002F8EC File Offset: 0x0002DAEC
		public static string ServiceId
		{
			get
			{
				return NearbyConnectionsManager.sServiceId;
			}
		}

		// Token: 0x04000942 RID: 2370
		private static readonly string sServiceId = NearbyConnectionsManager.ReadServiceId();
	}
}
