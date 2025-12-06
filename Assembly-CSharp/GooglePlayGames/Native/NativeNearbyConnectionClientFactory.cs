using System;
using GooglePlayGames.Android;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Native
{
	// Token: 0x0200018A RID: 394
	public class NativeNearbyConnectionClientFactory
	{
		// Token: 0x06000C89 RID: 3209 RVA: 0x00028C28 File Offset: 0x00026E28
		internal static NearbyConnectionsManager GetManager()
		{
			return NativeNearbyConnectionClientFactory.sManager;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00028C34 File Offset: 0x00026E34
		public static void Create(Action<INearbyConnectionClient> callback)
		{
			if (NativeNearbyConnectionClientFactory.sManager == null)
			{
				NativeNearbyConnectionClientFactory.sCreationCallback = callback;
				NativeNearbyConnectionClientFactory.InitializeFactory();
			}
			else
			{
				callback(new NativeNearbyConnectionsClient(NativeNearbyConnectionClientFactory.GetManager()));
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00028C70 File Offset: 0x00026E70
		internal static void InitializeFactory()
		{
			PlayGamesHelperObject.CreateObject();
			NearbyConnectionsManager.ReadServiceId();
			NearbyConnectionsManagerBuilder nearbyConnectionsManagerBuilder = new NearbyConnectionsManagerBuilder();
			nearbyConnectionsManagerBuilder.SetOnInitializationFinished(new Action<NearbyConnectionsStatus.InitializationStatus>(NativeNearbyConnectionClientFactory.OnManagerInitialized));
			PlatformConfiguration configuration = new AndroidClient().CreatePlatformConfiguration();
			Debug.Log("Building manager Now");
			NativeNearbyConnectionClientFactory.sManager = nearbyConnectionsManagerBuilder.Build(configuration);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00028CC4 File Offset: 0x00026EC4
		internal static void OnManagerInitialized(NearbyConnectionsStatus.InitializationStatus status)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Nearby Init Complete: ",
				status,
				" sManager = ",
				NativeNearbyConnectionClientFactory.sManager
			}));
			if (status == NearbyConnectionsStatus.InitializationStatus.VALID)
			{
				if (NativeNearbyConnectionClientFactory.sCreationCallback != null)
				{
					NativeNearbyConnectionClientFactory.sCreationCallback(new NativeNearbyConnectionsClient(NativeNearbyConnectionClientFactory.GetManager()));
					NativeNearbyConnectionClientFactory.sCreationCallback = null;
				}
			}
			else
			{
				Debug.LogError("ERROR: NearbyConnectionManager not initialized: " + status);
			}
		}

		// Token: 0x040008F2 RID: 2290
		private static volatile NearbyConnectionsManager sManager;

		// Token: 0x040008F3 RID: 2291
		private static Action<INearbyConnectionClient> sCreationCallback;
	}
}
