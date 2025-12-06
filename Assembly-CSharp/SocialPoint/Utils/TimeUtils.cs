using System;
using System.Collections;

namespace SocialPoint.Utils
{
	// Token: 0x020005B3 RID: 1459
	public static class TimeUtils
	{
		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06003228 RID: 12840 RVA: 0x000D9B64 File Offset: 0x000D7D64
		// (remove) Token: 0x06003229 RID: 12841 RVA: 0x000D9B7C File Offset: 0x000D7D7C
		public static event TimeUtils.OffsetChangeDelegate OffsetChanged;

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x0600322A RID: 12842 RVA: 0x000D9B94 File Offset: 0x000D7D94
		// (set) Token: 0x0600322B RID: 12843 RVA: 0x000D9B9C File Offset: 0x000D7D9C
		public static TimeSpan Offset
		{
			get
			{
				return TimeUtils._offset;
			}
			set
			{
				if (TimeUtils._offset != value)
				{
					TimeSpan change = value - TimeUtils._offset;
					TimeUtils._offset = value;
					if (TimeUtils.OffsetChanged != null)
					{
						TimeUtils.OffsetChanged(change);
					}
				}
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x000D9BE0 File Offset: 0x000D7DE0
		private static long SecondsOffset
		{
			get
			{
				return TimeUtils.GetTimestamp(TimeUtils.Offset);
			}
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x000D9BEC File Offset: 0x000D7DEC
		public static long GetTimestamp(TimeSpan span)
		{
			return (long)TimeUtils.Offset.TotalSeconds;
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x000D9C08 File Offset: 0x000D7E08
		public static long GetTimestamp(DateTime dt)
		{
			return (long)dt.Subtract(TimeUtils.Epoch).TotalSeconds;
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x000D9C2C File Offset: 0x000D7E2C
		public static DateTime GetDateTime(long ts)
		{
			return TimeUtils.Epoch.AddSeconds((double)ts);
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x000D9C48 File Offset: 0x000D7E48
		public static double GetTimestampDouble(DateTime dt)
		{
			return dt.Subtract(TimeUtils.Epoch).TotalSeconds;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x000D9C6C File Offset: 0x000D7E6C
		public static long GetTimestampMilliseconds(DateTime dt)
		{
			return (long)dt.Subtract(TimeUtils.Epoch).TotalMilliseconds;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x000D9C90 File Offset: 0x000D7E90
		public static DateTime GetTime(double timestamp)
		{
			return TimeUtils.Epoch.AddSeconds(timestamp).ToLocalTime();
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06003233 RID: 12851 RVA: 0x000D9CB4 File Offset: 0x000D7EB4
		public static DateTime Now
		{
			get
			{
				return DateTime.UtcNow + TimeUtils.Offset;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000D9CC8 File Offset: 0x000D7EC8
		[Obsolete("Use the Timestamp property instead")]
		public static long TimeStamp
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000D9CD0 File Offset: 0x000D7ED0
		[Obsolete("Use the TimestampDouble property instead")]
		public static long TimeStampD
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x000D9CD8 File Offset: 0x000D7ED8
		public static long Timestamp
		{
			get
			{
				return TimeUtils.GetTimestamp(TimeUtils.Now);
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x000D9CE4 File Offset: 0x000D7EE4
		public static double TimestampDouble
		{
			get
			{
				return TimeUtils.GetTimestampDouble(TimeUtils.Now);
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000D9CF0 File Offset: 0x000D7EF0
		public static long TimestampMilliseconds
		{
			get
			{
				return TimeUtils.GetTimestampMilliseconds(TimeUtils.Now);
			}
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000D9CFC File Offset: 0x000D7EFC
		public static string FormatTime(long timeInSeconds)
		{
			return TimeUtils.FormatTime((float)timeInSeconds);
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000D9D08 File Offset: 0x000D7F08
		public static string FormatTime(float time)
		{
			TimeSpan ts = TimeSpan.FromSeconds((double)time);
			if (ts.Days > 0)
			{
				if (ts.Hours > 0)
				{
					return ts.FormatTime("{0}d {1}h");
				}
				return ts.FormatTime("{0}d");
			}
			else if (ts.Hours > 0)
			{
				if (ts.Minutes > 0)
				{
					return ts.FormatTime("{1}h {2}m");
				}
				return ts.FormatTime("{1}h");
			}
			else
			{
				if (ts.Minutes <= 0)
				{
					return ts.FormatTime("{3}s");
				}
				if (ts.Seconds > 0)
				{
					return ts.FormatTime("{2}m {3}s");
				}
				return ts.FormatTime("{2}m ");
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x000D9DC0 File Offset: 0x000D7FC0
		public static string FormatTime(this TimeSpan ts, string formatString)
		{
			return string.Format(formatString, new object[]
			{
				ts.Days,
				ts.Hours,
				ts.Minutes,
				ts.Seconds
			});
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x000D9E18 File Offset: 0x000D8018
		public static IEnumerator WaitForRealSeconds(float time)
		{
			double start = TimeUtils.TimestampDouble;
			while (TimeUtils.TimestampDouble < start + (double)time)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x000D9E3C File Offset: 0x000D803C
		public static DateTime ToDateTime(this int timestamp)
		{
			return timestamp.ToDateTime();
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x000D9E44 File Offset: 0x000D8044
		public static DateTime ToDateTime(this long timestamp)
		{
			return TimeUtils.Epoch.AddSeconds((double)timestamp).ToLocalTime();
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x000D9E68 File Offset: 0x000D8068
		public static DateTime ToUtcDateTime(long ts)
		{
			return TimeUtils.Epoch.AddSeconds((double)ts);
		}

		// Token: 0x040022AF RID: 8879
		private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x040022B0 RID: 8880
		private static TimeSpan _offset = default(TimeSpan);

		// Token: 0x02000E70 RID: 3696
		// (Invoke) Token: 0x06006F7E RID: 28542
		public delegate void OffsetChangeDelegate(TimeSpan change);
	}
}
