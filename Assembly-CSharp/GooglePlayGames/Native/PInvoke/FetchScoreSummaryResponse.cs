using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B0 RID: 432
	internal class FetchScoreSummaryResponse : BaseReferenceHolder
	{
		// Token: 0x06000DF3 RID: 3571 RVA: 0x0002D870 File Offset: 0x0002BA70
		internal FetchScoreSummaryResponse(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0002D87C File Offset: 0x0002BA7C
		protected override void CallDispose(HandleRef selfPointer)
		{
			LeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_Dispose(selfPointer);
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0002D884 File Offset: 0x0002BA84
		internal CommonErrorStatus.ResponseStatus GetStatus()
		{
			return LeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0002D894 File Offset: 0x0002BA94
		internal NativeScoreSummary GetScoreSummary()
		{
			return NativeScoreSummary.FromPointer(LeaderboardManager.LeaderboardManager_FetchScoreSummaryResponse_GetData(base.SelfPtr()));
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0002D8A8 File Offset: 0x0002BAA8
		internal static FetchScoreSummaryResponse FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new FetchScoreSummaryResponse(pointer);
		}
	}
}
