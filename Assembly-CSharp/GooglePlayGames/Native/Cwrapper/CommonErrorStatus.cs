using System;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000135 RID: 309
	internal static class CommonErrorStatus
	{
		// Token: 0x02000136 RID: 310
		internal enum ResponseStatus
		{
			// Token: 0x040007ED RID: 2029
			VALID = 1,
			// Token: 0x040007EE RID: 2030
			VALID_BUT_STALE,
			// Token: 0x040007EF RID: 2031
			ERROR_LICENSE_CHECK_FAILED = -1,
			// Token: 0x040007F0 RID: 2032
			ERROR_INTERNAL = -2,
			// Token: 0x040007F1 RID: 2033
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x040007F2 RID: 2034
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x040007F3 RID: 2035
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000137 RID: 311
		internal enum FlushStatus
		{
			// Token: 0x040007F5 RID: 2037
			FLUSHED = 4,
			// Token: 0x040007F6 RID: 2038
			ERROR_INTERNAL = -2,
			// Token: 0x040007F7 RID: 2039
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x040007F8 RID: 2040
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x040007F9 RID: 2041
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000138 RID: 312
		internal enum AuthStatus
		{
			// Token: 0x040007FB RID: 2043
			VALID = 1,
			// Token: 0x040007FC RID: 2044
			ERROR_INTERNAL = -2,
			// Token: 0x040007FD RID: 2045
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x040007FE RID: 2046
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x040007FF RID: 2047
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000139 RID: 313
		internal enum UIStatus
		{
			// Token: 0x04000801 RID: 2049
			VALID = 1,
			// Token: 0x04000802 RID: 2050
			ERROR_INTERNAL = -2,
			// Token: 0x04000803 RID: 2051
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000804 RID: 2052
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x04000805 RID: 2053
			ERROR_TIMEOUT = -5,
			// Token: 0x04000806 RID: 2054
			ERROR_CANCELED = -6,
			// Token: 0x04000807 RID: 2055
			ERROR_UI_BUSY = -12,
			// Token: 0x04000808 RID: 2056
			ERROR_LEFT_ROOM = -18
		}

		// Token: 0x0200013A RID: 314
		internal enum MultiplayerStatus
		{
			// Token: 0x0400080A RID: 2058
			VALID = 1,
			// Token: 0x0400080B RID: 2059
			VALID_BUT_STALE,
			// Token: 0x0400080C RID: 2060
			ERROR_INTERNAL = -2,
			// Token: 0x0400080D RID: 2061
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x0400080E RID: 2062
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x0400080F RID: 2063
			ERROR_TIMEOUT = -5,
			// Token: 0x04000810 RID: 2064
			ERROR_MATCH_ALREADY_REMATCHED = -7,
			// Token: 0x04000811 RID: 2065
			ERROR_INACTIVE_MATCH = -8,
			// Token: 0x04000812 RID: 2066
			ERROR_INVALID_RESULTS = -9,
			// Token: 0x04000813 RID: 2067
			ERROR_INVALID_MATCH = -10,
			// Token: 0x04000814 RID: 2068
			ERROR_MATCH_OUT_OF_DATE = -11,
			// Token: 0x04000815 RID: 2069
			ERROR_REAL_TIME_ROOM_NOT_JOINED = -17
		}

		// Token: 0x0200013B RID: 315
		internal enum QuestAcceptStatus
		{
			// Token: 0x04000817 RID: 2071
			VALID = 1,
			// Token: 0x04000818 RID: 2072
			ERROR_INTERNAL = -2,
			// Token: 0x04000819 RID: 2073
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x0400081A RID: 2074
			ERROR_TIMEOUT = -5,
			// Token: 0x0400081B RID: 2075
			ERROR_QUEST_NO_LONGER_AVAILABLE = -13,
			// Token: 0x0400081C RID: 2076
			ERROR_QUEST_NOT_STARTED = -14
		}

		// Token: 0x0200013C RID: 316
		internal enum QuestClaimMilestoneStatus
		{
			// Token: 0x0400081E RID: 2078
			VALID = 1,
			// Token: 0x0400081F RID: 2079
			ERROR_INTERNAL = -2,
			// Token: 0x04000820 RID: 2080
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000821 RID: 2081
			ERROR_TIMEOUT = -5,
			// Token: 0x04000822 RID: 2082
			ERROR_MILESTONE_ALREADY_CLAIMED = -15,
			// Token: 0x04000823 RID: 2083
			ERROR_MILESTONE_CLAIM_FAILED = -16
		}

		// Token: 0x0200013D RID: 317
		internal enum SnapshotOpenStatus
		{
			// Token: 0x04000825 RID: 2085
			VALID = 1,
			// Token: 0x04000826 RID: 2086
			VALID_WITH_CONFLICT = 3,
			// Token: 0x04000827 RID: 2087
			ERROR_INTERNAL = -2,
			// Token: 0x04000828 RID: 2088
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000829 RID: 2089
			ERROR_TIMEOUT = -5
		}
	}
}
