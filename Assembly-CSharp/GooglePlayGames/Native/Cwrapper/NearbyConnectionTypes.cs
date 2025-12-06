using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000149 RID: 329
	internal static class NearbyConnectionTypes
	{
		// Token: 0x06000AF8 RID: 2808
		[DllImport("gpg")]
		internal static extern void AppIdentifier_Dispose(HandleRef self);

		// Token: 0x06000AF9 RID: 2809
		[DllImport("gpg")]
		internal static extern UIntPtr AppIdentifier_GetIdentifier(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AFA RID: 2810
		[DllImport("gpg")]
		internal static extern void StartAdvertisingResult_Dispose(HandleRef self);

		// Token: 0x06000AFB RID: 2811
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I4)]
		internal static extern int StartAdvertisingResult_GetStatus(HandleRef self);

		// Token: 0x06000AFC RID: 2812
		[DllImport("gpg")]
		internal static extern UIntPtr StartAdvertisingResult_GetLocalEndpointName(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AFD RID: 2813
		[DllImport("gpg")]
		internal static extern void EndpointDetails_Dispose(HandleRef self);

		// Token: 0x06000AFE RID: 2814
		[DllImport("gpg")]
		internal static extern UIntPtr EndpointDetails_GetEndpointId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AFF RID: 2815
		[DllImport("gpg")]
		internal static extern UIntPtr EndpointDetails_GetDeviceId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B00 RID: 2816
		[DllImport("gpg")]
		internal static extern UIntPtr EndpointDetails_GetName(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B01 RID: 2817
		[DllImport("gpg")]
		internal static extern UIntPtr EndpointDetails_GetServiceId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B02 RID: 2818
		[DllImport("gpg")]
		internal static extern void ConnectionRequest_Dispose(HandleRef self);

		// Token: 0x06000B03 RID: 2819
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionRequest_GetRemoteEndpointId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B04 RID: 2820
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionRequest_GetRemoteDeviceId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B05 RID: 2821
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionRequest_GetRemoteEndpointName(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B06 RID: 2822
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionRequest_GetPayload(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x06000B07 RID: 2823
		[DllImport("gpg")]
		internal static extern void ConnectionResponse_Dispose(HandleRef self);

		// Token: 0x06000B08 RID: 2824
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionResponse_GetRemoteEndpointId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B09 RID: 2825
		[DllImport("gpg")]
		internal static extern NearbyConnectionTypes.ConnectionResponse_ResponseCode ConnectionResponse_GetStatus(HandleRef self);

		// Token: 0x06000B0A RID: 2826
		[DllImport("gpg")]
		internal static extern UIntPtr ConnectionResponse_GetPayload(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x0200014A RID: 330
		internal enum ConnectionResponse_ResponseCode
		{
			// Token: 0x0400082B RID: 2091
			ACCEPTED = 1,
			// Token: 0x0400082C RID: 2092
			REJECTED,
			// Token: 0x0400082D RID: 2093
			ERROR_INTERNAL = -1,
			// Token: 0x0400082E RID: 2094
			ERROR_NETWORK_NOT_CONNECTED = -2,
			// Token: 0x0400082F RID: 2095
			ERROR_ENDPOINT_ALREADY_CONNECTED = -3,
			// Token: 0x04000830 RID: 2096
			ERROR_ENDPOINT_NOT_CONNECTED = -4
		}

		// Token: 0x02000DF5 RID: 3573
		// (Invoke) Token: 0x06006D92 RID: 28050
		internal delegate void ConnectionRequestCallback(long arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000DF6 RID: 3574
		// (Invoke) Token: 0x06006D96 RID: 28054
		internal delegate void StartAdvertisingCallback(long arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000DF7 RID: 3575
		// (Invoke) Token: 0x06006D9A RID: 28058
		internal delegate void ConnectionResponseCallback(long arg0, IntPtr arg1, IntPtr arg2);
	}
}
