using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000151 RID: 337
	internal static class PlayerManager
	{
		// Token: 0x06000B31 RID: 2865
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchInvitable(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg);

		// Token: 0x06000B32 RID: 2866
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchConnected(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg);

		// Token: 0x06000B33 RID: 2867
		[DllImport("gpg")]
		internal static extern void PlayerManager_Fetch(HandleRef self, Types.DataSource data_source, string player_id, PlayerManager.FetchCallback callback, IntPtr callback_arg);

		// Token: 0x06000B34 RID: 2868
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchRecentlyPlayed(HandleRef self, Types.DataSource data_source, PlayerManager.FetchListCallback callback, IntPtr callback_arg);

		// Token: 0x06000B35 RID: 2869
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchSelf(HandleRef self, Types.DataSource data_source, PlayerManager.FetchSelfCallback callback, IntPtr callback_arg);

		// Token: 0x06000B36 RID: 2870
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchSelfResponse_Dispose(HandleRef self);

		// Token: 0x06000B37 RID: 2871
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchSelfResponse_GetStatus(HandleRef self);

		// Token: 0x06000B38 RID: 2872
		[DllImport("gpg")]
		internal static extern IntPtr PlayerManager_FetchSelfResponse_GetData(HandleRef self);

		// Token: 0x06000B39 RID: 2873
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchResponse_Dispose(HandleRef self);

		// Token: 0x06000B3A RID: 2874
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchResponse_GetStatus(HandleRef self);

		// Token: 0x06000B3B RID: 2875
		[DllImport("gpg")]
		internal static extern IntPtr PlayerManager_FetchResponse_GetData(HandleRef self);

		// Token: 0x06000B3C RID: 2876
		[DllImport("gpg")]
		internal static extern void PlayerManager_FetchListResponse_Dispose(HandleRef self);

		// Token: 0x06000B3D RID: 2877
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus PlayerManager_FetchListResponse_GetStatus(HandleRef self);

		// Token: 0x06000B3E RID: 2878
		[DllImport("gpg")]
		internal static extern UIntPtr PlayerManager_FetchListResponse_GetData_Length(HandleRef self);

		// Token: 0x06000B3F RID: 2879
		[DllImport("gpg")]
		internal static extern IntPtr PlayerManager_FetchListResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x02000DFA RID: 3578
		// (Invoke) Token: 0x06006DA6 RID: 28070
		internal delegate void FetchSelfCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DFB RID: 3579
		// (Invoke) Token: 0x06006DAA RID: 28074
		internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000DFC RID: 3580
		// (Invoke) Token: 0x06006DAE RID: 28078
		internal delegate void FetchListCallback(IntPtr arg0, IntPtr arg1);
	}
}
