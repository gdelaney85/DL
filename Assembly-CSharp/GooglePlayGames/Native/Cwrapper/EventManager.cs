using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000140 RID: 320
	internal static class EventManager
	{
		// Token: 0x06000AAA RID: 2730
		[DllImport("gpg")]
		internal static extern void EventManager_FetchAll(HandleRef self, Types.DataSource data_source, EventManager.FetchAllCallback callback, IntPtr callback_arg);

		// Token: 0x06000AAB RID: 2731
		[DllImport("gpg")]
		internal static extern void EventManager_Fetch(HandleRef self, Types.DataSource data_source, string event_id, EventManager.FetchCallback callback, IntPtr callback_arg);

		// Token: 0x06000AAC RID: 2732
		[DllImport("gpg")]
		internal static extern void EventManager_Increment(HandleRef self, string event_id, uint steps);

		// Token: 0x06000AAD RID: 2733
		[DllImport("gpg")]
		internal static extern void EventManager_FetchAllResponse_Dispose(HandleRef self);

		// Token: 0x06000AAE RID: 2734
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchAllResponse_GetStatus(HandleRef self);

		// Token: 0x06000AAF RID: 2735
		[DllImport("gpg")]
		internal static extern UIntPtr EventManager_FetchAllResponse_GetData(HandleRef self, IntPtr[] out_arg, UIntPtr out_size);

		// Token: 0x06000AB0 RID: 2736
		[DllImport("gpg")]
		internal static extern void EventManager_FetchResponse_Dispose(HandleRef self);

		// Token: 0x06000AB1 RID: 2737
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus EventManager_FetchResponse_GetStatus(HandleRef self);

		// Token: 0x06000AB2 RID: 2738
		[DllImport("gpg")]
		internal static extern IntPtr EventManager_FetchResponse_GetData(HandleRef self);

		// Token: 0x02000DE9 RID: 3561
		// (Invoke) Token: 0x06006D62 RID: 28002
		internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DEA RID: 3562
		// (Invoke) Token: 0x06006D66 RID: 28006
		internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);
	}
}
