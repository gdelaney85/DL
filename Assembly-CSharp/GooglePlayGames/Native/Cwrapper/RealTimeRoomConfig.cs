using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000158 RID: 344
	internal static class RealTimeRoomConfig
	{
		// Token: 0x06000B9C RID: 2972
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_Length(HandleRef self);

		// Token: 0x06000B9D RID: 2973
		[DllImport("gpg")]
		internal static extern UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_GetElement(HandleRef self, UIntPtr index, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000B9E RID: 2974
		[DllImport("gpg")]
		internal static extern uint RealTimeRoomConfig_Variant(HandleRef self);

		// Token: 0x06000B9F RID: 2975
		[DllImport("gpg")]
		internal static extern long RealTimeRoomConfig_ExclusiveBitMask(HandleRef self);

		// Token: 0x06000BA0 RID: 2976
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool RealTimeRoomConfig_Valid(HandleRef self);

		// Token: 0x06000BA1 RID: 2977
		[DllImport("gpg")]
		internal static extern uint RealTimeRoomConfig_MaximumAutomatchingPlayers(HandleRef self);

		// Token: 0x06000BA2 RID: 2978
		[DllImport("gpg")]
		internal static extern uint RealTimeRoomConfig_MinimumAutomatchingPlayers(HandleRef self);

		// Token: 0x06000BA3 RID: 2979
		[DllImport("gpg")]
		internal static extern void RealTimeRoomConfig_Dispose(HandleRef self);
	}
}
