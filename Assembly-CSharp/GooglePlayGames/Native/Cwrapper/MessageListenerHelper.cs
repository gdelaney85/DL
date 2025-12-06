using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000146 RID: 326
	internal static class MessageListenerHelper
	{
		// Token: 0x06000ADE RID: 2782
		[DllImport("gpg")]
		internal static extern void MessageListenerHelper_SetOnMessageReceivedCallback(HandleRef self, MessageListenerHelper.OnMessageReceivedCallback callback, IntPtr callback_arg);

		// Token: 0x06000ADF RID: 2783
		[DllImport("gpg")]
		internal static extern void MessageListenerHelper_SetOnDisconnectedCallback(HandleRef self, MessageListenerHelper.OnDisconnectedCallback callback, IntPtr callback_arg);

		// Token: 0x06000AE0 RID: 2784
		[DllImport("gpg")]
		internal static extern IntPtr MessageListenerHelper_Construct();

		// Token: 0x06000AE1 RID: 2785
		[DllImport("gpg")]
		internal static extern void MessageListenerHelper_Dispose(HandleRef self);

		// Token: 0x02000DF3 RID: 3571
		// (Invoke) Token: 0x06006D8A RID: 28042
		internal delegate void OnMessageReceivedCallback(long arg0, string arg1, IntPtr arg2, UIntPtr arg3, [MarshalAs(UnmanagedType.I1)] bool arg4, IntPtr arg5);

		// Token: 0x02000DF4 RID: 3572
		// (Invoke) Token: 0x06006D8E RID: 28046
		internal delegate void OnDisconnectedCallback(long arg0, string arg1, IntPtr arg2);
	}
}
