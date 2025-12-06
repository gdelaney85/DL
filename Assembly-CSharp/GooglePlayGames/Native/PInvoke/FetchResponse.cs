using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AF RID: 431
	internal class FetchResponse : BaseReferenceHolder
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x0002D810 File Offset: 0x0002BA10
		internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0002D81C File Offset: 0x0002BA1C
		protected override void CallDispose(HandleRef selfPointer)
		{
			LeaderboardManager.LeaderboardManager_FetchResponse_Dispose(base.SelfPtr());
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0002D82C File Offset: 0x0002BA2C
		internal NativeLeaderboard Leaderboard()
		{
			return NativeLeaderboard.FromPointer(LeaderboardManager.LeaderboardManager_FetchResponse_GetData(base.SelfPtr()));
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0002D840 File Offset: 0x0002BA40
		internal CommonErrorStatus.ResponseStatus GetStatus()
		{
			return LeaderboardManager.LeaderboardManager_FetchResponse_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0002D850 File Offset: 0x0002BA50
		internal static FetchResponse FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new FetchResponse(pointer);
		}
	}
}
