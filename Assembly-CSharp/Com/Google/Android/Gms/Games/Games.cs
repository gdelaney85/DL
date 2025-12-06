using System;
using Com.Google.Android.Gms.Common.Api;
using Com.Google.Android.Gms.Games.Stats;
using Google.Developers;

namespace Com.Google.Android.Gms.Games
{
	// Token: 0x02000126 RID: 294
	public class Games : JavaObjWrapper
	{
		// Token: 0x06000A2D RID: 2605 RVA: 0x00026D10 File Offset: 0x00024F10
		public Games(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00026D1C File Offset: 0x00024F1C
		public static string EXTRA_PLAYER_IDS
		{
			get
			{
				return JavaObjWrapper.GetStaticStringField("com/google/android/gms/games/Games", "EXTRA_PLAYER_IDS");
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00026D30 File Offset: 0x00024F30
		public static string EXTRA_STATUS
		{
			get
			{
				return JavaObjWrapper.GetStaticStringField("com/google/android/gms/games/Games", "EXTRA_STATUS");
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00026D44 File Offset: 0x00024F44
		public static object SCOPE_GAMES
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "SCOPE_GAMES", "Lcom/google/android/gms/common/api/Scope;");
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00026D5C File Offset: 0x00024F5C
		public static object API
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "API", "Lcom/google/android/gms/common/api/Api;");
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00026D74 File Offset: 0x00024F74
		public static object GamesMetadata
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "GamesMetadata", "Lcom/google/android/gms/games/GamesMetadata;");
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00026D8C File Offset: 0x00024F8C
		public static object Achievements
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Achievements", "Lcom/google/android/gms/games/achievement/Achievements;");
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x00026DA4 File Offset: 0x00024FA4
		public static object Events
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Events", "Lcom/google/android/gms/games/event/Events;");
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00026DBC File Offset: 0x00024FBC
		public static object Leaderboards
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Leaderboards", "Lcom/google/android/gms/games/leaderboard/Leaderboards;");
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00026DD4 File Offset: 0x00024FD4
		public static object Invitations
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Invitations", "Lcom/google/android/gms/games/multiplayer/Invitations;");
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00026DEC File Offset: 0x00024FEC
		public static object TurnBasedMultiplayer
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "TurnBasedMultiplayer", "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer;");
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00026E04 File Offset: 0x00025004
		public static object RealTimeMultiplayer
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "RealTimeMultiplayer", "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMultiplayer;");
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00026E1C File Offset: 0x0002501C
		public static object Players
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Players", "Lcom/google/android/gms/games/Players;");
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00026E34 File Offset: 0x00025034
		public static object Notifications
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Notifications", "Lcom/google/android/gms/games/Notifications;");
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00026E4C File Offset: 0x0002504C
		public static object Quests
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Quests", "Lcom/google/android/gms/games/quest/Quests;");
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00026E64 File Offset: 0x00025064
		public static object Requests
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Requests", "Lcom/google/android/gms/games/request/Requests;");
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00026E7C File Offset: 0x0002507C
		public static object Snapshots
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/games/Games", "Snapshots", "Lcom/google/android/gms/games/snapshot/Snapshots;");
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00026E94 File Offset: 0x00025094
		public static StatsObject Stats
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<StatsObject>("com/google/android/gms/games/Games", "Stats", "Lcom/google/android/gms/games/stats/Stats;");
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00026EAC File Offset: 0x000250AC
		public static string getAppId(GoogleApiClient arg_GoogleApiClient_1)
		{
			return JavaObjWrapper.StaticInvokeCall<string>("com/google/android/gms/games/Games", "getAppId", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Ljava/lang/String;", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00026ECC File Offset: 0x000250CC
		public static string getCurrentAccountName(GoogleApiClient arg_GoogleApiClient_1)
		{
			return JavaObjWrapper.StaticInvokeCall<string>("com/google/android/gms/games/Games", "getCurrentAccountName", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Ljava/lang/String;", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00026EEC File Offset: 0x000250EC
		public static int getSdkVariant(GoogleApiClient arg_GoogleApiClient_1)
		{
			return JavaObjWrapper.StaticInvokeCall<int>("com/google/android/gms/games/Games", "getSdkVariant", "(Lcom/google/android/gms/common/api/GoogleApiClient;)I", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00026F0C File Offset: 0x0002510C
		public static object getSettingsIntent(GoogleApiClient arg_GoogleApiClient_1)
		{
			return JavaObjWrapper.StaticInvokeCall<object>("com/google/android/gms/games/Games", "getSettingsIntent", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Landroid/content/Intent;", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00026F2C File Offset: 0x0002512C
		public static void setGravityForPopups(GoogleApiClient arg_GoogleApiClient_1, int arg_int_2)
		{
			JavaObjWrapper.StaticInvokeCallVoid("com/google/android/gms/games/Games", "setGravityForPopups", "(Lcom/google/android/gms/common/api/GoogleApiClient;I)V", new object[]
			{
				arg_GoogleApiClient_1,
				arg_int_2
			});
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00026F58 File Offset: 0x00025158
		public static void setViewForPopups(GoogleApiClient arg_GoogleApiClient_1, object arg_object_2)
		{
			JavaObjWrapper.StaticInvokeCallVoid("com/google/android/gms/games/Games", "setViewForPopups", "(Lcom/google/android/gms/common/api/GoogleApiClient;Landroid/view/View;)V", new object[]
			{
				arg_GoogleApiClient_1,
				arg_object_2
			});
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00026F88 File Offset: 0x00025188
		public static PendingResult<Status> signOut(GoogleApiClient arg_GoogleApiClient_1)
		{
			return JavaObjWrapper.StaticInvokeCall<PendingResult<Status>>("com/google/android/gms/games/Games", "signOut", "(Lcom/google/android/gms/common/api/GoogleApiClient;)Lcom/google/android/gms/common/api/PendingResult;", new object[]
			{
				arg_GoogleApiClient_1
			});
		}

		// Token: 0x040007E7 RID: 2023
		private const string CLASS_NAME = "com/google/android/gms/games/Games";
	}
}
