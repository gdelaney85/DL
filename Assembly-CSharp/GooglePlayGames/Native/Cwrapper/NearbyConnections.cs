using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200014B RID: 331
	internal static class NearbyConnections
	{
		// Token: 0x06000B0B RID: 2827
		[DllImport("gpg")]
		internal static extern void NearbyConnections_StartDiscovery(HandleRef self, string service_id, long duration, IntPtr helper);

		// Token: 0x06000B0C RID: 2828
		[DllImport("gpg")]
		internal static extern void NearbyConnections_RejectConnectionRequest(HandleRef self, string remote_endpoint_id);

		// Token: 0x06000B0D RID: 2829
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Disconnect(HandleRef self, string remote_endpoint_id);

		// Token: 0x06000B0E RID: 2830
		[DllImport("gpg")]
		internal static extern void NearbyConnections_SendUnreliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);

		// Token: 0x06000B0F RID: 2831
		[DllImport("gpg")]
		internal static extern UIntPtr NearbyConnections_GetLocalDeviceId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B10 RID: 2832
		[DllImport("gpg")]
		internal static extern void NearbyConnections_StopAdvertising(HandleRef self);

		// Token: 0x06000B11 RID: 2833
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Dispose(HandleRef self);

		// Token: 0x06000B12 RID: 2834
		[DllImport("gpg")]
		internal static extern UIntPtr NearbyConnections_GetLocalEndpointId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B13 RID: 2835
		[DllImport("gpg")]
		internal static extern void NearbyConnections_SendReliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);

		// Token: 0x06000B14 RID: 2836
		[DllImport("gpg")]
		internal static extern void NearbyConnections_StopDiscovery(HandleRef self, string service_id);

		// Token: 0x06000B15 RID: 2837
		[DllImport("gpg")]
		internal static extern void NearbyConnections_SendConnectionRequest(HandleRef self, string name, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, NearbyConnectionTypes.ConnectionResponseCallback callback, IntPtr callback_arg, IntPtr helper);

		// Token: 0x06000B16 RID: 2838
		[DllImport("gpg")]
		internal static extern void NearbyConnections_StartAdvertising(HandleRef self, string name, IntPtr[] app_identifiers, UIntPtr app_identifiers_size, long duration, NearbyConnectionTypes.StartAdvertisingCallback start_advertising_callback, IntPtr start_advertising_callback_arg, NearbyConnectionTypes.ConnectionRequestCallback request_callback, IntPtr request_callback_arg);

		// Token: 0x06000B17 RID: 2839
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Stop(HandleRef self);

		// Token: 0x06000B18 RID: 2840
		[DllImport("gpg")]
		internal static extern void NearbyConnections_AcceptConnectionRequest(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, IntPtr helper);
	}
}
