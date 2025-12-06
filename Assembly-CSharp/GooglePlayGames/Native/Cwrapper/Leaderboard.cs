using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000144 RID: 324
	internal static class Leaderboard
	{
		// Token: 0x06000ABE RID: 2750
		[DllImport("gpg")]
		internal static extern UIntPtr Leaderboard_Name(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000ABF RID: 2751
		[DllImport("gpg")]
		internal static extern UIntPtr Leaderboard_Id(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AC0 RID: 2752
		[DllImport("gpg")]
		internal static extern UIntPtr Leaderboard_IconUrl(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000AC1 RID: 2753
		[DllImport("gpg")]
		internal static extern void Leaderboard_Dispose(HandleRef self);

		// Token: 0x06000AC2 RID: 2754
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool Leaderboard_Valid(HandleRef self);

		// Token: 0x06000AC3 RID: 2755
		[DllImport("gpg")]
		internal static extern Types.LeaderboardOrder Leaderboard_Order(HandleRef self);
	}
}
