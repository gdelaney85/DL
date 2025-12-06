using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C1 RID: 449
	internal class NativeScoreEntry : BaseReferenceHolder
	{
		// Token: 0x06000EA9 RID: 3753 RVA: 0x0002EB7C File Offset: 0x0002CD7C
		internal NativeScoreEntry(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0002EB88 File Offset: 0x0002CD88
		protected override void CallDispose(HandleRef selfPointer)
		{
			ScorePage.ScorePage_Entry_Dispose(selfPointer);
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x0002EB90 File Offset: 0x0002CD90
		internal ulong GetLastModifiedTime()
		{
			return ScorePage.ScorePage_Entry_LastModifiedTime(base.SelfPtr());
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0002EBA0 File Offset: 0x0002CDA0
		internal string GetPlayerId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => ScorePage.ScorePage_Entry_PlayerId(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0002EBB4 File Offset: 0x0002CDB4
		internal NativeScore GetScore()
		{
			return new NativeScore(ScorePage.ScorePage_Entry_Score(base.SelfPtr()));
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x0002EBC8 File Offset: 0x0002CDC8
		internal PlayGamesScore AsScore(string leaderboardId)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			ulong num = this.GetLastModifiedTime();
			if (num == 18446744073709551615UL)
			{
				num = 0UL;
			}
			DateTime date = dateTime.AddMilliseconds(num);
			return new PlayGamesScore(date, leaderboardId, this.GetScore().GetRank(), this.GetPlayerId(), this.GetScore().GetValue(), this.GetScore().GetMetadata());
		}

		// Token: 0x04000941 RID: 2369
		private const ulong MinusOne = 18446744073709551615UL;
	}
}
