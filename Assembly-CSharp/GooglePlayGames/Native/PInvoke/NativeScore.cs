using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C0 RID: 448
	internal class NativeScore : BaseReferenceHolder
	{
		// Token: 0x06000EA0 RID: 3744 RVA: 0x0002EA9C File Offset: 0x0002CC9C
		internal NativeScore(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0002EAA8 File Offset: 0x0002CCA8
		protected override void CallDispose(HandleRef selfPointer)
		{
			Score.Score_Dispose(base.SelfPtr());
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0002EAB8 File Offset: 0x0002CCB8
		internal ulong GetDate()
		{
			return ulong.MaxValue;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0002EABC File Offset: 0x0002CCBC
		internal string GetMetadata()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Score.Score_Metadata(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0002EAD0 File Offset: 0x0002CCD0
		internal ulong GetRank()
		{
			return Score.Score_Rank(base.SelfPtr());
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		internal ulong GetValue()
		{
			return Score.Score_Value(base.SelfPtr());
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0002EAF0 File Offset: 0x0002CCF0
		internal PlayGamesScore AsScore(string leaderboardId, string selfPlayerId)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			ulong num = this.GetDate();
			if (num == 18446744073709551615UL)
			{
				num = 0UL;
			}
			DateTime date = dateTime.AddMilliseconds(num);
			return new PlayGamesScore(date, leaderboardId, this.GetRank(), selfPlayerId, this.GetValue(), this.GetMetadata());
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0002EB4C File Offset: 0x0002CD4C
		internal static NativeScore FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeScore(pointer);
		}

		// Token: 0x04000940 RID: 2368
		private const ulong MinusOne = 18446744073709551615UL;
	}
}
