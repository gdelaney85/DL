using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200014C RID: 332
	internal static class NearbyConnectionsBuilder
	{
		// Token: 0x06000B19 RID: 2841
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Builder_SetOnInitializationFinished(HandleRef self, NearbyConnectionsBuilder.OnInitializationFinishedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B1A RID: 2842
		[DllImport("gpg")]
		internal static extern IntPtr NearbyConnections_Builder_Construct();

		// Token: 0x06000B1B RID: 2843
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Builder_SetClientId(HandleRef self, long client_id);

		// Token: 0x06000B1C RID: 2844
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Builder_SetOnLog(HandleRef self, NearbyConnectionsBuilder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);

		// Token: 0x06000B1D RID: 2845
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level);

		// Token: 0x06000B1E RID: 2846
		[DllImport("gpg")]
		internal static extern IntPtr NearbyConnections_Builder_Create(HandleRef self, IntPtr platform);

		// Token: 0x06000B1F RID: 2847
		[DllImport("gpg")]
		internal static extern void NearbyConnections_Builder_Dispose(HandleRef self);

		// Token: 0x02000DF8 RID: 3576
		// (Invoke) Token: 0x06006D9E RID: 28062
		internal delegate void OnInitializationFinishedCallback(NearbyConnectionsStatus.InitializationStatus arg0, IntPtr arg1);

		// Token: 0x02000DF9 RID: 3577
		// (Invoke) Token: 0x06006DA2 RID: 28066
		internal delegate void OnLogCallback(Types.LogLevel arg0, string arg1, IntPtr arg2);
	}
}
