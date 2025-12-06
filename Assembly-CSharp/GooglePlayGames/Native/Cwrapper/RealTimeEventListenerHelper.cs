using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000155 RID: 341
	internal static class RealTimeEventListenerHelper
	{
		// Token: 0x06000B6F RID: 2927
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnParticipantStatusChangedCallback(HandleRef self, RealTimeEventListenerHelper.OnParticipantStatusChangedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B70 RID: 2928
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeEventListenerHelper_Construct();

		// Token: 0x06000B71 RID: 2929
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnP2PDisconnectedCallback(HandleRef self, RealTimeEventListenerHelper.OnP2PDisconnectedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B72 RID: 2930
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnDataReceivedCallback(HandleRef self, RealTimeEventListenerHelper.OnDataReceivedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B73 RID: 2931
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnRoomStatusChangedCallback(HandleRef self, RealTimeEventListenerHelper.OnRoomStatusChangedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B74 RID: 2932
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnP2PConnectedCallback(HandleRef self, RealTimeEventListenerHelper.OnP2PConnectedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B75 RID: 2933
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_SetOnRoomConnectedSetChangedCallback(HandleRef self, RealTimeEventListenerHelper.OnRoomConnectedSetChangedCallback callback, IntPtr callback_arg);

		// Token: 0x06000B76 RID: 2934
		[DllImport("gpg")]
		internal static extern void RealTimeEventListenerHelper_Dispose(HandleRef self);

		// Token: 0x02000E02 RID: 3586
		// (Invoke) Token: 0x06006DC6 RID: 28102
		internal delegate void OnRoomStatusChangedCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E03 RID: 3587
		// (Invoke) Token: 0x06006DCA RID: 28106
		internal delegate void OnRoomConnectedSetChangedCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E04 RID: 3588
		// (Invoke) Token: 0x06006DCE RID: 28110
		internal delegate void OnP2PConnectedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000E05 RID: 3589
		// (Invoke) Token: 0x06006DD2 RID: 28114
		internal delegate void OnP2PDisconnectedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000E06 RID: 3590
		// (Invoke) Token: 0x06006DD6 RID: 28118
		internal delegate void OnParticipantStatusChangedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2);

		// Token: 0x02000E07 RID: 3591
		// (Invoke) Token: 0x06006DDA RID: 28122
		internal delegate void OnDataReceivedCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2, UIntPtr arg3, [MarshalAs(UnmanagedType.I1)] bool arg4, IntPtr arg5);
	}
}
