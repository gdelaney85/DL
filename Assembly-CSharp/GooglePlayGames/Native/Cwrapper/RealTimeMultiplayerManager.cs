using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000156 RID: 342
	internal static class RealTimeMultiplayerManager
	{
		// Token: 0x06000B77 RID: 2935
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_CreateRealTimeRoom(HandleRef self, IntPtr config, IntPtr helper, RealTimeMultiplayerManager.RealTimeRoomCallback callback, IntPtr callback_arg);

		// Token: 0x06000B78 RID: 2936
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_LeaveRoom(HandleRef self, IntPtr room, RealTimeMultiplayerManager.LeaveRoomCallback callback, IntPtr callback_arg);

		// Token: 0x06000B79 RID: 2937
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_SendUnreliableMessage(HandleRef self, IntPtr room, IntPtr[] participants, UIntPtr participants_size, byte[] data, UIntPtr data_size);

		// Token: 0x06000B7A RID: 2938
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_ShowWaitingRoomUI(HandleRef self, IntPtr room, uint min_participants_to_start, RealTimeMultiplayerManager.WaitingRoomUICallback callback, IntPtr callback_arg);

		// Token: 0x06000B7B RID: 2939
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, [MarshalAs(UnmanagedType.I1)] bool allow_automatch, RealTimeMultiplayerManager.PlayerSelectUICallback callback, IntPtr callback_arg);

		// Token: 0x06000B7C RID: 2940
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation);

		// Token: 0x06000B7D RID: 2941
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation);

		// Token: 0x06000B7E RID: 2942
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_SendReliableMessage(HandleRef self, IntPtr room, IntPtr participant, byte[] data, UIntPtr data_size, RealTimeMultiplayerManager.SendReliableMessageCallback callback, IntPtr callback_arg);

		// Token: 0x06000B7F RID: 2943
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, IntPtr helper, RealTimeMultiplayerManager.RealTimeRoomCallback callback, IntPtr callback_arg);

		// Token: 0x06000B80 RID: 2944
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_FetchInvitations(HandleRef self, RealTimeMultiplayerManager.FetchInvitationsCallback callback, IntPtr callback_arg);

		// Token: 0x06000B81 RID: 2945
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_SendUnreliableMessageToOthers(HandleRef self, IntPtr room, byte[] data, UIntPtr data_size);

		// Token: 0x06000B82 RID: 2946
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_ShowRoomInboxUI(HandleRef self, RealTimeMultiplayerManager.RoomInboxUICallback callback, IntPtr callback_arg);

		// Token: 0x06000B83 RID: 2947
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_RealTimeRoomResponse_Dispose(HandleRef self);

		// Token: 0x06000B84 RID: 2948
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.MultiplayerStatus RealTimeMultiplayerManager_RealTimeRoomResponse_GetStatus(HandleRef self);

		// Token: 0x06000B85 RID: 2949
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeMultiplayerManager_RealTimeRoomResponse_GetRoom(HandleRef self);

		// Token: 0x06000B86 RID: 2950
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_RoomInboxUIResponse_Dispose(HandleRef self);

		// Token: 0x06000B87 RID: 2951
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_RoomInboxUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000B88 RID: 2952
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeMultiplayerManager_RoomInboxUIResponse_GetInvitation(HandleRef self);

		// Token: 0x06000B89 RID: 2953
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_WaitingRoomUIResponse_Dispose(HandleRef self);

		// Token: 0x06000B8A RID: 2954
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus RealTimeMultiplayerManager_WaitingRoomUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000B8B RID: 2955
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeMultiplayerManager_WaitingRoomUIResponse_GetRoom(HandleRef self);

		// Token: 0x06000B8C RID: 2956
		[DllImport("gpg")]
		internal static extern void RealTimeMultiplayerManager_FetchInvitationsResponse_Dispose(HandleRef self);

		// Token: 0x06000B8D RID: 2957
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus RealTimeMultiplayerManager_FetchInvitationsResponse_GetStatus(HandleRef self);

		// Token: 0x06000B8E RID: 2958
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_Length(HandleRef self);

		// Token: 0x06000B8F RID: 2959
		[DllImport("gpg")]
		internal static extern IntPtr RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x02000E08 RID: 3592
		// (Invoke) Token: 0x06006DDE RID: 28126
		internal delegate void RealTimeRoomCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E09 RID: 3593
		// (Invoke) Token: 0x06006DE2 RID: 28130
		internal delegate void LeaveRoomCallback(CommonErrorStatus.ResponseStatus arg0, IntPtr arg1);

		// Token: 0x02000E0A RID: 3594
		// (Invoke) Token: 0x06006DE6 RID: 28134
		internal delegate void SendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1);

		// Token: 0x02000E0B RID: 3595
		// (Invoke) Token: 0x06006DEA RID: 28138
		internal delegate void RoomInboxUICallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E0C RID: 3596
		// (Invoke) Token: 0x06006DEE RID: 28142
		internal delegate void PlayerSelectUICallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E0D RID: 3597
		// (Invoke) Token: 0x06006DF2 RID: 28146
		internal delegate void WaitingRoomUICallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E0E RID: 3598
		// (Invoke) Token: 0x06006DF6 RID: 28150
		internal delegate void FetchInvitationsCallback(IntPtr arg0, IntPtr arg1);
	}
}
