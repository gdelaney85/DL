using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200015B RID: 347
	internal static class ScorePage
	{
		// Token: 0x06000BB2 RID: 2994
		[DllImport("gpg")]
		internal static extern void ScorePage_Dispose(HandleRef self);

		// Token: 0x06000BB3 RID: 2995
		[DllImport("gpg")]
		internal static extern Types.LeaderboardTimeSpan ScorePage_TimeSpan(HandleRef self);

		// Token: 0x06000BB4 RID: 2996
		[DllImport("gpg")]
		internal static extern UIntPtr ScorePage_LeaderboardId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000BB5 RID: 2997
		[DllImport("gpg")]
		internal static extern Types.LeaderboardCollection ScorePage_Collection(HandleRef self);

		// Token: 0x06000BB6 RID: 2998
		[DllImport("gpg")]
		internal static extern Types.LeaderboardStart ScorePage_Start(HandleRef self);

		// Token: 0x06000BB7 RID: 2999
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ScorePage_Valid(HandleRef self);

		// Token: 0x06000BB8 RID: 3000
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ScorePage_HasPreviousScorePage(HandleRef self);

		// Token: 0x06000BB9 RID: 3001
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ScorePage_HasNextScorePage(HandleRef self);

		// Token: 0x06000BBA RID: 3002
		[DllImport("gpg")]
		internal static extern IntPtr ScorePage_PreviousScorePageToken(HandleRef self);

		// Token: 0x06000BBB RID: 3003
		[DllImport("gpg")]
		internal static extern IntPtr ScorePage_NextScorePageToken(HandleRef self);

		// Token: 0x06000BBC RID: 3004
		[DllImport("gpg")]
		internal static extern UIntPtr ScorePage_Entries_Length(HandleRef self);

		// Token: 0x06000BBD RID: 3005
		[DllImport("gpg")]
		internal static extern IntPtr ScorePage_Entries_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000BBE RID: 3006
		[DllImport("gpg")]
		internal static extern void ScorePage_Entry_Dispose(HandleRef self);

		// Token: 0x06000BBF RID: 3007
		[DllImport("gpg")]
		internal static extern UIntPtr ScorePage_Entry_PlayerId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000BC0 RID: 3008
		[DllImport("gpg")]
		internal static extern ulong ScorePage_Entry_LastModified(HandleRef self);

		// Token: 0x06000BC1 RID: 3009
		[DllImport("gpg")]
		internal static extern IntPtr ScorePage_Entry_Score(HandleRef self);

		// Token: 0x06000BC2 RID: 3010
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ScorePage_Entry_Valid(HandleRef self);

		// Token: 0x06000BC3 RID: 3011
		[DllImport("gpg")]
		internal static extern ulong ScorePage_Entry_LastModifiedTime(HandleRef self);

		// Token: 0x06000BC4 RID: 3012
		[DllImport("gpg")]
		[return: MarshalAs(UnmanagedType.I1)]
		internal static extern bool ScorePage_ScorePageToken_Valid(HandleRef self);

		// Token: 0x06000BC5 RID: 3013
		[DllImport("gpg")]
		internal static extern void ScorePage_ScorePageToken_Dispose(HandleRef self);
	}
}
