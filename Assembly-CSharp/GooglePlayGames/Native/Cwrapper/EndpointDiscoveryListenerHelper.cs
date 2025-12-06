using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200013E RID: 318
	internal static class EndpointDiscoveryListenerHelper
	{
		// Token: 0x06000A9D RID: 2717
		[DllImport("gpg")]
		internal static extern IntPtr EndpointDiscoveryListenerHelper_Construct();

		// Token: 0x06000A9E RID: 2718
		[DllImport("gpg")]
		internal static extern void EndpointDiscoveryListenerHelper_SetOnEndpointLostCallback(HandleRef self, EndpointDiscoveryListenerHelper.OnEndpointLostCallback callback, IntPtr callback_arg);

		// Token: 0x06000A9F RID: 2719
		[DllImport("gpg")]
		internal static extern void EndpointDiscoveryListenerHelper_SetOnEndpointFoundCallback(HandleRef self, EndpointDiscoveryListenerHelper.OnEndpointFoundCallback callback, IntPtr callback_arg);

		// Token: 0x06000AA0 RID: 2720
		[DllImport("gpg")]
		internal static extern void EndpointDiscoveryListenerHelper_Dispose(HandleRef self);

		// Token: 0x02000DE7 RID: 3559
		// (Invoke) Token: 0x06006D5A RID: 27994
		internal delegate void OnEndpointFoundCallback(long arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000DE8 RID: 3560
		// (Invoke) Token: 0x06006D5E RID: 27998
		internal delegate void OnEndpointLostCallback(long arg0, string arg1, IntPtr arg2);
	}
}
