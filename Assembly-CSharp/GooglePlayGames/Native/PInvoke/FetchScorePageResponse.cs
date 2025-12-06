using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AE RID: 430
	internal class FetchScorePageResponse : BaseReferenceHolder
	{
		// Token: 0x06000DE9 RID: 3561 RVA: 0x0002D7B0 File Offset: 0x0002B9B0
		internal FetchScorePageResponse(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0002D7BC File Offset: 0x0002B9BC
		protected override void CallDispose(HandleRef selfPointer)
		{
			LeaderboardManager.LeaderboardManager_FetchScorePageResponse_Dispose(base.SelfPtr());
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0002D7CC File Offset: 0x0002B9CC
		internal CommonErrorStatus.ResponseStatus GetStatus()
		{
			return LeaderboardManager.LeaderboardManager_FetchScorePageResponse_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0002D7DC File Offset: 0x0002B9DC
		internal NativeScorePage GetScorePage()
		{
			return NativeScorePage.FromPointer(LeaderboardManager.LeaderboardManager_FetchScorePageResponse_GetData(base.SelfPtr()));
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0002D7F0 File Offset: 0x0002B9F0
		internal static FetchScorePageResponse FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new FetchScorePageResponse(pointer);
		}
	}
}
