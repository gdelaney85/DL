using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200016F RID: 367
	internal static class TurnBasedMatchConfigBuilder
	{
		// Token: 0x06000C1E RID: 3102
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, IntPtr response);

		// Token: 0x06000C1F RID: 3103
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_SetVariant(HandleRef self, uint variant);

		// Token: 0x06000C20 RID: 3104
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_AddPlayerToInvite(HandleRef self, string player_id);

		// Token: 0x06000C21 RID: 3105
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatchConfig_Builder_Construct();

		// Token: 0x06000C22 RID: 3106
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_SetExclusiveBitMask(HandleRef self, ulong exclusive_bit_mask);

		// Token: 0x06000C23 RID: 3107
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, uint maximum_automatching_players);

		// Token: 0x06000C24 RID: 3108
		[DllImport("gpg")]
		internal static extern IntPtr TurnBasedMatchConfig_Builder_Create(HandleRef self);

		// Token: 0x06000C25 RID: 3109
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, uint minimum_automatching_players);

		// Token: 0x06000C26 RID: 3110
		[DllImport("gpg")]
		internal static extern void TurnBasedMatchConfig_Builder_Dispose(HandleRef self);
	}
}
