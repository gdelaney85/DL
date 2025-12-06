using System;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x02000171 RID: 369
	internal static class Types
	{
		// Token: 0x02000172 RID: 370
		internal enum DataSource
		{
			// Token: 0x04000879 RID: 2169
			CACHE_OR_NETWORK = 1,
			// Token: 0x0400087A RID: 2170
			NETWORK_ONLY
		}

		// Token: 0x02000173 RID: 371
		internal enum LogLevel
		{
			// Token: 0x0400087C RID: 2172
			VERBOSE = 1,
			// Token: 0x0400087D RID: 2173
			INFO,
			// Token: 0x0400087E RID: 2174
			WARNING,
			// Token: 0x0400087F RID: 2175
			ERROR
		}

		// Token: 0x02000174 RID: 372
		internal enum AuthOperation
		{
			// Token: 0x04000881 RID: 2177
			SIGN_IN = 1,
			// Token: 0x04000882 RID: 2178
			SIGN_OUT
		}

		// Token: 0x02000175 RID: 373
		internal enum ImageResolution
		{
			// Token: 0x04000884 RID: 2180
			ICON = 1,
			// Token: 0x04000885 RID: 2181
			HI_RES
		}

		// Token: 0x02000176 RID: 374
		internal enum AchievementType
		{
			// Token: 0x04000887 RID: 2183
			STANDARD = 1,
			// Token: 0x04000888 RID: 2184
			INCREMENTAL
		}

		// Token: 0x02000177 RID: 375
		internal enum AchievementState
		{
			// Token: 0x0400088A RID: 2186
			HIDDEN = 1,
			// Token: 0x0400088B RID: 2187
			REVEALED,
			// Token: 0x0400088C RID: 2188
			UNLOCKED
		}

		// Token: 0x02000178 RID: 376
		internal enum EventVisibility
		{
			// Token: 0x0400088E RID: 2190
			HIDDEN = 1,
			// Token: 0x0400088F RID: 2191
			REVEALED
		}

		// Token: 0x02000179 RID: 377
		internal enum LeaderboardOrder
		{
			// Token: 0x04000891 RID: 2193
			LARGER_IS_BETTER = 1,
			// Token: 0x04000892 RID: 2194
			SMALLER_IS_BETTER
		}

		// Token: 0x0200017A RID: 378
		internal enum LeaderboardStart
		{
			// Token: 0x04000894 RID: 2196
			TOP_SCORES = 1,
			// Token: 0x04000895 RID: 2197
			PLAYER_CENTERED
		}

		// Token: 0x0200017B RID: 379
		internal enum LeaderboardTimeSpan
		{
			// Token: 0x04000897 RID: 2199
			DAILY = 1,
			// Token: 0x04000898 RID: 2200
			WEEKLY,
			// Token: 0x04000899 RID: 2201
			ALL_TIME
		}

		// Token: 0x0200017C RID: 380
		internal enum LeaderboardCollection
		{
			// Token: 0x0400089B RID: 2203
			PUBLIC = 1,
			// Token: 0x0400089C RID: 2204
			SOCIAL
		}

		// Token: 0x0200017D RID: 381
		internal enum ParticipantStatus
		{
			// Token: 0x0400089E RID: 2206
			INVITED = 1,
			// Token: 0x0400089F RID: 2207
			JOINED,
			// Token: 0x040008A0 RID: 2208
			DECLINED,
			// Token: 0x040008A1 RID: 2209
			LEFT,
			// Token: 0x040008A2 RID: 2210
			NOT_INVITED_YET,
			// Token: 0x040008A3 RID: 2211
			FINISHED,
			// Token: 0x040008A4 RID: 2212
			UNRESPONSIVE
		}

		// Token: 0x0200017E RID: 382
		internal enum MatchResult
		{
			// Token: 0x040008A6 RID: 2214
			DISAGREED = 1,
			// Token: 0x040008A7 RID: 2215
			DISCONNECTED,
			// Token: 0x040008A8 RID: 2216
			LOSS,
			// Token: 0x040008A9 RID: 2217
			NONE,
			// Token: 0x040008AA RID: 2218
			TIE,
			// Token: 0x040008AB RID: 2219
			WIN
		}

		// Token: 0x0200017F RID: 383
		internal enum MatchStatus
		{
			// Token: 0x040008AD RID: 2221
			INVITED = 1,
			// Token: 0x040008AE RID: 2222
			THEIR_TURN,
			// Token: 0x040008AF RID: 2223
			MY_TURN,
			// Token: 0x040008B0 RID: 2224
			PENDING_COMPLETION,
			// Token: 0x040008B1 RID: 2225
			COMPLETED,
			// Token: 0x040008B2 RID: 2226
			CANCELED,
			// Token: 0x040008B3 RID: 2227
			EXPIRED
		}

		// Token: 0x02000180 RID: 384
		internal enum QuestState
		{
			// Token: 0x040008B5 RID: 2229
			UPCOMING = 1,
			// Token: 0x040008B6 RID: 2230
			OPEN,
			// Token: 0x040008B7 RID: 2231
			ACCEPTED,
			// Token: 0x040008B8 RID: 2232
			COMPLETED,
			// Token: 0x040008B9 RID: 2233
			EXPIRED,
			// Token: 0x040008BA RID: 2234
			FAILED
		}

		// Token: 0x02000181 RID: 385
		internal enum QuestMilestoneState
		{
			// Token: 0x040008BC RID: 2236
			NOT_STARTED = 1,
			// Token: 0x040008BD RID: 2237
			NOT_COMPLETED,
			// Token: 0x040008BE RID: 2238
			COMPLETED_NOT_CLAIMED,
			// Token: 0x040008BF RID: 2239
			CLAIMED
		}

		// Token: 0x02000182 RID: 386
		internal enum MultiplayerEvent
		{
			// Token: 0x040008C1 RID: 2241
			UPDATED = 1,
			// Token: 0x040008C2 RID: 2242
			UPDATED_FROM_APP_LAUNCH,
			// Token: 0x040008C3 RID: 2243
			REMOVED
		}

		// Token: 0x02000183 RID: 387
		internal enum MultiplayerInvitationType
		{
			// Token: 0x040008C5 RID: 2245
			TURN_BASED = 1,
			// Token: 0x040008C6 RID: 2246
			REAL_TIME
		}

		// Token: 0x02000184 RID: 388
		internal enum RealTimeRoomStatus
		{
			// Token: 0x040008C8 RID: 2248
			INVITING = 1,
			// Token: 0x040008C9 RID: 2249
			CONNECTING,
			// Token: 0x040008CA RID: 2250
			AUTO_MATCHING,
			// Token: 0x040008CB RID: 2251
			ACTIVE,
			// Token: 0x040008CC RID: 2252
			DELETED
		}

		// Token: 0x02000185 RID: 389
		internal enum SnapshotConflictPolicy
		{
			// Token: 0x040008CE RID: 2254
			MANUAL = 1,
			// Token: 0x040008CF RID: 2255
			LONGEST_PLAYTIME,
			// Token: 0x040008D0 RID: 2256
			LAST_KNOWN_GOOD,
			// Token: 0x040008D1 RID: 2257
			MOST_RECENTLY_MODIFIED
		}
	}
}
