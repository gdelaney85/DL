using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x0200012F RID: 303
	internal static class CallbackUtils
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x0002716C File Offset: 0x0002536C
		internal static Action<T> ToOnGameThread<T>(Action<T> toConvert)
		{
			if (toConvert == null)
			{
				return delegate(T A_0)
				{
				};
			}
			return delegate(T val)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toConvert(val);
				});
			};
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x000271AC File Offset: 0x000253AC
		internal static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			if (toConvert == null)
			{
				return delegate(T1 A_0, T2 A_1)
				{
				};
			}
			return delegate(T1 val1, T2 val2)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toConvert(val1, val2);
				});
			};
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000271EC File Offset: 0x000253EC
		internal static Action<T1, T2, T3> ToOnGameThread<T1, T2, T3>(Action<T1, T2, T3> toConvert)
		{
			if (toConvert == null)
			{
				return delegate(T1 A_0, T2 A_1, T3 A_2)
				{
				};
			}
			return delegate(T1 val1, T2 val2, T3 val3)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toConvert(val1, val2, val3);
				});
			};
		}
	}
}
