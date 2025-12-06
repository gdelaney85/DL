using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000134 RID: 308
	internal static class Builder
	{
		// Token: 0x06000A90 RID: 2704
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnAuthActionStarted(HandleRef self, Builder.OnAuthActionStartedCallback callback, IntPtr callback_arg);

		// Token: 0x06000A91 RID: 2705
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_AddOauthScope(HandleRef self, string scope);

		// Token: 0x06000A92 RID: 2706
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetLogging(HandleRef self, Builder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);

		// Token: 0x06000A93 RID: 2707
		[DllImport("gpg")]
		internal static extern IntPtr GameServices_Builder_Construct();

		// Token: 0x06000A94 RID: 2708
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_EnableSnapshots(HandleRef self);

		// Token: 0x06000A95 RID: 2709
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnLog(HandleRef self, Builder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level);

		// Token: 0x06000A96 RID: 2710
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level);

		// Token: 0x06000A97 RID: 2711
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnAuthActionFinished(HandleRef self, Builder.OnAuthActionFinishedCallback callback, IntPtr callback_arg);

		// Token: 0x06000A98 RID: 2712
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnTurnBasedMatchEvent(HandleRef self, Builder.OnTurnBasedMatchEventCallback callback, IntPtr callback_arg);

		// Token: 0x06000A99 RID: 2713
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnQuestCompleted(HandleRef self, Builder.OnQuestCompletedCallback callback, IntPtr callback_arg);

		// Token: 0x06000A9A RID: 2714
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_SetOnMultiplayerInvitationEvent(HandleRef self, Builder.OnMultiplayerInvitationEventCallback callback, IntPtr callback_arg);

		// Token: 0x06000A9B RID: 2715
		[DllImport("gpg")]
		internal static extern IntPtr GameServices_Builder_Create(HandleRef self, IntPtr platform);

		// Token: 0x06000A9C RID: 2716
		[DllImport("gpg")]
		internal static extern void GameServices_Builder_Dispose(HandleRef self);

		// Token: 0x02000DE1 RID: 3553
		// (Invoke) Token: 0x06006D42 RID: 27970
		internal delegate void OnLogCallback(Types.LogLevel arg0, string arg1, IntPtr arg2);

		// Token: 0x02000DE2 RID: 3554
		// (Invoke) Token: 0x06006D46 RID: 27974
		internal delegate void OnAuthActionStartedCallback(Types.AuthOperation arg0, IntPtr arg1);

		// Token: 0x02000DE3 RID: 3555
		// (Invoke) Token: 0x06006D4A RID: 27978
		internal delegate void OnAuthActionFinishedCallback(Types.AuthOperation arg0, CommonErrorStatus.AuthStatus arg1, IntPtr arg2);

		// Token: 0x02000DE4 RID: 3556
		// (Invoke) Token: 0x06006D4E RID: 27982
		internal delegate void OnMultiplayerInvitationEventCallback(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3);

		// Token: 0x02000DE5 RID: 3557
		// (Invoke) Token: 0x06006D52 RID: 27986
		internal delegate void OnTurnBasedMatchEventCallback(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3);

		// Token: 0x02000DE6 RID: 3558
		// (Invoke) Token: 0x06006D56 RID: 27990
		internal delegate void OnQuestCompletedCallback(IntPtr arg0, IntPtr arg1);
	}
}
