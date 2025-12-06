using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace Com.Google.Android.Gms.Games
{
	// Token: 0x02000127 RID: 295
	public class Games_BaseGamesApiMethodImpl<R> : JavaObjWrapper where R : Result
	{
		// Token: 0x06000A46 RID: 2630 RVA: 0x00026FA8 File Offset: 0x000251A8
		public Games_BaseGamesApiMethodImpl(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00026FB4 File Offset: 0x000251B4
		public Games_BaseGamesApiMethodImpl(GoogleApiClient arg_GoogleApiClient_1)
		{
			base.CreateInstance("com/google/android/gms/games/Games$BaseGamesApiMethodImpl", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x040007E8 RID: 2024
		private const string CLASS_NAME = "com/google/android/gms/games/Games$BaseGamesApiMethodImpl";
	}
}
