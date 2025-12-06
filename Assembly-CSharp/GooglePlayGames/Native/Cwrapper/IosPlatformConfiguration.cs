using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000143 RID: 323
	internal static class IosPlatformConfiguration
	{
		// Token: 0x06000ABA RID: 2746
		[DllImport("gpg")]
		internal static extern IntPtr IosPlatformConfiguration_Construct();

		// Token: 0x06000ABB RID: 2747
		[DllImport("gpg")]
		internal static extern void IosPlatformConfiguration_Dispose(HandleRef self);

		// Token: 0x06000ABC RID: 2748
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool IosPlatformConfiguration_Valid(HandleRef self);

		// Token: 0x06000ABD RID: 2749
		[DllImport("gpg")]
		internal static extern void IosPlatformConfiguration_SetClientID(HandleRef self, string client_id);
	}
}
