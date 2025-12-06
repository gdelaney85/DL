using System;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000162 RID: 354
	internal static class Status
	{
		// Token: 0x02000163 RID: 355
		internal enum ResponseStatus
		{
			// Token: 0x04000836 RID: 2102
			VALID = 1,
			// Token: 0x04000837 RID: 2103
			VALID_BUT_STALE,
			// Token: 0x04000838 RID: 2104
			ERROR_LICENSE_CHECK_FAILED = -1,
			// Token: 0x04000839 RID: 2105
			ERROR_INTERNAL = -2,
			// Token: 0x0400083A RID: 2106
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x0400083B RID: 2107
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x0400083C RID: 2108
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000164 RID: 356
		internal enum FlushStatus
		{
			// Token: 0x0400083E RID: 2110
			FLUSHED = 4,
			// Token: 0x0400083F RID: 2111
			ERROR_INTERNAL = -2,
			// Token: 0x04000840 RID: 2112
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000841 RID: 2113
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x04000842 RID: 2114
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000165 RID: 357
		internal enum AuthStatus
		{
			// Token: 0x04000844 RID: 2116
			VALID = 1,
			// Token: 0x04000845 RID: 2117
			ERROR_INTERNAL = -2,
			// Token: 0x04000846 RID: 2118
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000847 RID: 2119
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x04000848 RID: 2120
			ERROR_TIMEOUT = -5
		}

		// Token: 0x02000166 RID: 358
		internal enum UIStatus
		{
			// Token: 0x0400084A RID: 2122
			VALID = 1,
			// Token: 0x0400084B RID: 2123
			ERROR_INTERNAL = -2,
			// Token: 0x0400084C RID: 2124
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x0400084D RID: 2125
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x0400084E RID: 2126
			ERROR_TIMEOUT = -5,
			// Token: 0x0400084F RID: 2127
			ERROR_CANCELED = -6,
			// Token: 0x04000850 RID: 2128
			ERROR_UI_BUSY = -12,
			// Token: 0x04000851 RID: 2129
			ERROR_LEFT_ROOM = -18
		}

		// Token: 0x02000167 RID: 359
		internal enum MultiplayerStatus
		{
			// Token: 0x04000853 RID: 2131
			VALID = 1,
			// Token: 0x04000854 RID: 2132
			VALID_BUT_STALE,
			// Token: 0x04000855 RID: 2133
			ERROR_INTERNAL = -2,
			// Token: 0x04000856 RID: 2134
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000857 RID: 2135
			ERROR_VERSION_UPDATE_REQUIRED = -4,
			// Token: 0x04000858 RID: 2136
			ERROR_TIMEOUT = -5,
			// Token: 0x04000859 RID: 2137
			ERROR_MATCH_ALREADY_REMATCHED = -7,
			// Token: 0x0400085A RID: 2138
			ERROR_INACTIVE_MATCH = -8,
			// Token: 0x0400085B RID: 2139
			ERROR_INVALID_RESULTS = -9,
			// Token: 0x0400085C RID: 2140
			ERROR_INVALID_MATCH = -10,
			// Token: 0x0400085D RID: 2141
			ERROR_MATCH_OUT_OF_DATE = -11,
			// Token: 0x0400085E RID: 2142
			ERROR_REAL_TIME_ROOM_NOT_JOINED = -17
		}

		// Token: 0x02000168 RID: 360
		internal enum QuestAcceptStatus
		{
			// Token: 0x04000860 RID: 2144
			VALID = 1,
			// Token: 0x04000861 RID: 2145
			ERROR_INTERNAL = -2,
			// Token: 0x04000862 RID: 2146
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000863 RID: 2147
			ERROR_TIMEOUT = -5,
			// Token: 0x04000864 RID: 2148
			ERROR_QUEST_NO_LONGER_AVAILABLE = -13,
			// Token: 0x04000865 RID: 2149
			ERROR_QUEST_NOT_STARTED = -14
		}

		// Token: 0x02000169 RID: 361
		internal enum QuestClaimMilestoneStatus
		{
			// Token: 0x04000867 RID: 2151
			VALID = 1,
			// Token: 0x04000868 RID: 2152
			ERROR_INTERNAL = -2,
			// Token: 0x04000869 RID: 2153
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x0400086A RID: 2154
			ERROR_TIMEOUT = -5,
			// Token: 0x0400086B RID: 2155
			ERROR_MILESTONE_ALREADY_CLAIMED = -15,
			// Token: 0x0400086C RID: 2156
			ERROR_MILESTONE_CLAIM_FAILED = -16
		}

		// Token: 0x0200016A RID: 362
		internal enum CommonErrorStatus
		{
			// Token: 0x0400086E RID: 2158
			ERROR_INTERNAL = -2,
			// Token: 0x0400086F RID: 2159
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000870 RID: 2160
			ERROR_TIMEOUT = -5
		}

		// Token: 0x0200016B RID: 363
		internal enum SnapshotOpenStatus
		{
			// Token: 0x04000872 RID: 2162
			VALID = 1,
			// Token: 0x04000873 RID: 2163
			VALID_WITH_CONFLICT = 3,
			// Token: 0x04000874 RID: 2164
			ERROR_INTERNAL = -2,
			// Token: 0x04000875 RID: 2165
			ERROR_NOT_AUTHORIZED = -3,
			// Token: 0x04000876 RID: 2166
			ERROR_TIMEOUT = -5
		}
	}
}
