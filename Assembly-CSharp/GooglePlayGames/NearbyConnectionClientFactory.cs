using System;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames
{
	// Token: 0x020001F0 RID: 496
	public static class NearbyConnectionClientFactory
	{
		// Token: 0x06001049 RID: 4169 RVA: 0x00031D88 File Offset: 0x0002FF88
		public static void Create(Action<INearbyConnectionClient> callback)
		{
			if (Application.isEditor)
			{
				GooglePlayGames.OurUtils.Logger.d("Creating INearbyConnection in editor, using DummyClient.");
				callback(new DummyNearbyConnectionClient());
			}
			GooglePlayGames.OurUtils.Logger.d("Creating real INearbyConnectionClient");
			NativeNearbyConnectionClientFactory.Create(callback);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00031DBC File Offset: 0x0002FFBC
		private static InitializationStatus ToStatus(NearbyConnectionsStatus.InitializationStatus status)
		{
			switch (status + 4)
			{
			case (NearbyConnectionsStatus.InitializationStatus)0:
				return InitializationStatus.VersionUpdateRequired;
			case (NearbyConnectionsStatus.InitializationStatus)2:
				return InitializationStatus.InternalError;
			case (NearbyConnectionsStatus.InitializationStatus)5:
				return InitializationStatus.Success;
			}
			GooglePlayGames.OurUtils.Logger.w("Unknown initialization status: " + status);
			return InitializationStatus.InternalError;
		}
	}
}
