using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000170 RID: 368
	internal static class TurnBasedMultiplayerManager
	{
		// Token: 0x06000C27 RID: 3111
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, [MarshalAs(UnmanagedType.I1)] bool allow_automatch, TurnBasedMultiplayerManager.PlayerSelectUICallback callback, IntPtr callback_arg);

		// Token: 0x06000C28 RID: 3112
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_CancelMatch(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg);

		// Token: 0x06000C29 RID: 3113
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_DismissMatch(HandleRef self, IntPtr match);

		// Token: 0x06000C2A RID: 3114
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_ShowMatchInboxUI(HandleRef self, TurnBasedMultiplayerManager.MatchInboxUICallback callback, IntPtr callback_arg);

		// Token: 0x06000C2B RID: 3115
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_SynchronizeData(HandleRef self);

		// Token: 0x06000C2C RID: 3116
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_Rematch(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C2D RID: 3117
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation);

		// Token: 0x06000C2E RID: 3118
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_FetchMatch(HandleRef self, string match_id, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C2F RID: 3119
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation);

		// Token: 0x06000C30 RID: 3120
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_FinishMatchDuringMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C31 RID: 3121
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_FetchMatches(HandleRef self, TurnBasedMultiplayerManager.TurnBasedMatchesCallback callback, IntPtr callback_arg);

		// Token: 0x06000C32 RID: 3122
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_CreateTurnBasedMatch(HandleRef self, IntPtr config, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C33 RID: 3123
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C34 RID: 3124
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_TakeMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, IntPtr next_participant, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C35 RID: 3125
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_ConfirmPendingCompletion(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg);

		// Token: 0x06000C36 RID: 3126
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringMyTurn(HandleRef self, IntPtr match, IntPtr next_participant, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg);

		// Token: 0x06000C37 RID: 3127
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringTheirTurn(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg);

		// Token: 0x06000C38 RID: 3128
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchResponse_Dispose(HandleRef self);

		// Token: 0x06000C39 RID: 3129
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetStatus(HandleRef self);

		// Token: 0x06000C3A RID: 3130
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetMatch(HandleRef self);

		// Token: 0x06000C3B RID: 3131
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchesResponse_Dispose(HandleRef self);

		// Token: 0x06000C3C RID: 3132
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetStatus(HandleRef self);

		// Token: 0x06000C3D RID: 3133
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_Length(HandleRef self);

		// Token: 0x06000C3E RID: 3134
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000C3F RID: 3135
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_Length(HandleRef self);

		// Token: 0x06000C40 RID: 3136
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000C41 RID: 3137
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_Length(HandleRef self);

		// Token: 0x06000C42 RID: 3138
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000C43 RID: 3139
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_Length(HandleRef self);

		// Token: 0x06000C44 RID: 3140
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000C45 RID: 3141
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_MatchInboxUIResponse_Dispose(HandleRef self);

		// Token: 0x06000C46 RID: 3142
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_MatchInboxUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000C47 RID: 3143
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMultiplayerManager_MatchInboxUIResponse_GetMatch(HandleRef self);

		// Token: 0x06000C48 RID: 3144
		[DllImport("gpg")]
		internal static extern void TurnBasedMultiplayerManager_PlayerSelectUIResponse_Dispose(HandleRef self);

		// Token: 0x06000C49 RID: 3145
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000C4A RID: 3146
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_Length(HandleRef self);

		// Token: 0x06000C4B RID: 3147
		[DllImport("gpg")]
		internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_GetElement(HandleRef self, UIntPtr index, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000C4C RID: 3148
		[DllImport("gpg")]
		internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMinimumAutomatchingPlayers(HandleRef self);

		// Token: 0x06000C4D RID: 3149
		[DllImport("gpg")]
		internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMaximumAutomatchingPlayers(HandleRef self);

		// Token: 0x02000E14 RID: 3604
		// (Invoke) Token: 0x06006E0E RID: 28174
		internal delegate void TurnBasedMatchCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E15 RID: 3605
		// (Invoke) Token: 0x06006E12 RID: 28178
		internal delegate void MultiplayerStatusCallback(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1);

		// Token: 0x02000E16 RID: 3606
		// (Invoke) Token: 0x06006E16 RID: 28182
		internal delegate void TurnBasedMatchesCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E17 RID: 3607
		// (Invoke) Token: 0x06006E1A RID: 28186
		internal delegate void MatchInboxUICallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E18 RID: 3608
		// (Invoke) Token: 0x06006E1E RID: 28190
		internal delegate void PlayerSelectUICallback(IntPtr arg0, IntPtr arg1);
	}
}
