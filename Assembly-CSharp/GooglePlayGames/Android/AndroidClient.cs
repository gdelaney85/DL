using System;
using Com.Google.Android.Gms.Common.Api;
using Com.Google.Android.Gms.Games;
using Com.Google.Android.Gms.Games.Stats;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x02000118 RID: 280
	internal class AndroidClient : IClientImpl
	{
		// Token: 0x0600099E RID: 2462 RVA: 0x00025230 File Offset: 0x00023430
		public PlatformConfiguration CreatePlatformConfiguration()
		{
			AndroidPlatformConfiguration androidPlatformConfiguration = AndroidPlatformConfiguration.Create();
			using (AndroidJavaObject activity = AndroidTokenClient.GetActivity())
			{
				androidPlatformConfiguration.SetActivity(activity.GetRawObject());
				androidPlatformConfiguration.SetOptionalIntentHandlerForUI(delegate(IntPtr intent)
				{
					IntPtr intentRef = AndroidJNI.NewGlobalRef(intent);
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						try
						{
							AndroidClient.LaunchBridgeIntent(intentRef);
						}
						finally
						{
							AndroidJNI.DeleteGlobalRef(intentRef);
						}
					});
				});
			}
			return androidPlatformConfiguration;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000252A8 File Offset: 0x000234A8
		public TokenClient CreateTokenClient(bool reset)
		{
			if (this.tokenClient == null || reset)
			{
				this.tokenClient = new AndroidTokenClient();
			}
			return this.tokenClient;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000252D8 File Offset: 0x000234D8
		private static void LaunchBridgeIntent(IntPtr bridgedIntent)
		{
			object[] args = new object[2];
			jvalue[] array = AndroidJNIHelper.CreateJNIArgArray(args);
			try
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.NativeBridgeActivity"))
				{
					using (AndroidJavaObject activity = AndroidTokenClient.GetActivity())
					{
						IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(androidJavaClass.GetRawClass(), "launchBridgeIntent", "(Landroid/app/Activity;Landroid/content/Intent;)V");
						array[0].l = activity.GetRawObject();
						array[1].l = bridgedIntent;
						AndroidJNI.CallStaticVoidMethod(androidJavaClass.GetRawClass(), staticMethodID, array);
					}
				}
			}
			catch (Exception ex)
			{
				GooglePlayGames.OurUtils.Logger.e("Exception launching bridge intent: " + ex.Message);
				GooglePlayGames.OurUtils.Logger.e(ex.ToString());
			}
			finally
			{
				AndroidJNIHelper.DeleteJNIArgArray(args, array);
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00025408 File Offset: 0x00023608
		public void GetPlayerStats(IntPtr apiClient, Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback)
		{
			GoogleApiClient arg_GoogleApiClient_ = new GoogleApiClient(apiClient);
			AndroidClient.StatsResultCallback resultCallback;
			try
			{
				resultCallback = new AndroidClient.StatsResultCallback(delegate(int result, PlayerStats stats)
				{
					Debug.Log("Result for getStats: " + result);
					PlayGamesLocalUser.PlayerStats playerStats = null;
					if (stats != null)
					{
						playerStats = new PlayGamesLocalUser.PlayerStats();
						playerStats.AvgSessonLength = stats.getAverageSessionLength();
						playerStats.DaysSinceLastPlayed = stats.getDaysSinceLastPlayed();
						playerStats.NumberOfPurchases = stats.getNumberOfPurchases();
						playerStats.NumOfSessions = stats.getNumberOfSessions();
						playerStats.SessPercentile = stats.getSessionPercentile();
						playerStats.SpendPercentile = stats.getSpendPercentile();
						playerStats.ChurnProbability = stats.getChurnProbability();
					}
					callback((CommonStatusCodes)result, playerStats);
				});
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				callback(CommonStatusCodes.DeveloperError, null);
				return;
			}
			PendingResult<Stats_LoadPlayerStatsResultObject> pendingResult = Games.Stats.loadPlayerStats(arg_GoogleApiClient_, true);
			pendingResult.setResultCallback(resultCallback);
		}

		// Token: 0x040007CF RID: 1999
		internal const string BridgeActivityClass = "com.google.games.bridge.NativeBridgeActivity";

		// Token: 0x040007D0 RID: 2000
		private const string LaunchBridgeMethod = "launchBridgeIntent";

		// Token: 0x040007D1 RID: 2001
		private const string LaunchBridgeSignature = "(Landroid/app/Activity;Landroid/content/Intent;)V";

		// Token: 0x040007D2 RID: 2002
		private TokenClient tokenClient;

		// Token: 0x02000119 RID: 281
		private class StatsResultCallback : ResultCallbackProxy<Stats_LoadPlayerStatsResultObject>
		{
			// Token: 0x060009A3 RID: 2467 RVA: 0x000254C4 File Offset: 0x000236C4
			public StatsResultCallback(Action<int, PlayerStats> callback)
			{
				this.callback = callback;
			}

			// Token: 0x060009A4 RID: 2468 RVA: 0x000254D4 File Offset: 0x000236D4
			public override void OnResult(Stats_LoadPlayerStatsResultObject arg_Result_1)
			{
				this.callback(arg_Result_1.getStatus().getStatusCode(), arg_Result_1.getPlayerStats());
			}

			// Token: 0x040007D4 RID: 2004
			private Action<int, PlayerStats> callback;
		}
	}
}
