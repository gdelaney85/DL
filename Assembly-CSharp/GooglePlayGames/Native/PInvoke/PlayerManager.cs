using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001CF RID: 463
	internal class PlayerManager
	{
		// Token: 0x06000F31 RID: 3889 RVA: 0x0002FC34 File Offset: 0x0002DE34
		internal PlayerManager(GameServices services)
		{
			this.mGameServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0002FC48 File Offset: 0x0002DE48
		internal void FetchSelf(Action<PlayerManager.FetchSelfResponse> callback)
		{
			PlayerManager.PlayerManager_FetchSelf(this.mGameServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, new PlayerManager.FetchSelfCallback(PlayerManager.InternalFetchSelfCallback), Callbacks.ToIntPtr<PlayerManager.FetchSelfResponse>(callback, new Func<IntPtr, PlayerManager.FetchSelfResponse>(PlayerManager.FetchSelfResponse.FromPointer)));
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0002FC84 File Offset: 0x0002DE84
		[MonoPInvokeCallback(typeof(PlayerManager.FetchSelfCallback))]
		private static void InternalFetchSelfCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("PlayerManager#InternalFetchSelfCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0002FC94 File Offset: 0x0002DE94
		internal void FetchList(string[] userIds, Action<NativePlayer[]> callback)
		{
			PlayerManager.FetchResponseCollector coll = new PlayerManager.FetchResponseCollector();
			coll.pendingCount = userIds.Length;
			coll.callback = callback;
			foreach (string player_id in userIds)
			{
				PlayerManager.PlayerManager_Fetch(this.mGameServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, player_id, new PlayerManager.FetchCallback(PlayerManager.InternalFetchCallback), Callbacks.ToIntPtr<PlayerManager.FetchResponse>(delegate(PlayerManager.FetchResponse rsp)
				{
					this.HandleFetchResponse(coll, rsp);
				}, new Func<IntPtr, PlayerManager.FetchResponse>(PlayerManager.FetchResponse.FromPointer)));
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0002FD28 File Offset: 0x0002DF28
		[MonoPInvokeCallback(typeof(PlayerManager.FetchCallback))]
		private static void InternalFetchCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("PlayerManager#InternalFetchCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0002FD38 File Offset: 0x0002DF38
		internal void HandleFetchResponse(PlayerManager.FetchResponseCollector collector, PlayerManager.FetchResponse resp)
		{
			if (resp.Status() == CommonErrorStatus.ResponseStatus.VALID || resp.Status() == CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
			{
				NativePlayer player = resp.GetPlayer();
				collector.results.Add(player);
			}
			collector.pendingCount--;
			if (collector.pendingCount == 0)
			{
				collector.callback(collector.results.ToArray());
			}
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
		internal void FetchFriends(Action<ResponseStatus, List<GooglePlayGames.BasicApi.Multiplayer.Player>> callback)
		{
			PlayerManager.PlayerManager_FetchConnected(this.mGameServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, new PlayerManager.FetchListCallback(PlayerManager.InternalFetchConnectedCallback), Callbacks.ToIntPtr<PlayerManager.FetchListResponse>(delegate(PlayerManager.FetchListResponse rsp)
			{
				this.HandleFetchCollected(rsp, callback);
			}, new Func<IntPtr, PlayerManager.FetchListResponse>(PlayerManager.FetchListResponse.FromPointer)));
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0002FDFC File Offset: 0x0002DFFC
		[MonoPInvokeCallback(typeof(PlayerManager.FetchListCallback))]
		private static void InternalFetchConnectedCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("PlayerManager#InternalFetchConnectedCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0002FE0C File Offset: 0x0002E00C
		internal void HandleFetchCollected(PlayerManager.FetchListResponse rsp, Action<ResponseStatus, List<GooglePlayGames.BasicApi.Multiplayer.Player>> callback)
		{
			List<GooglePlayGames.BasicApi.Multiplayer.Player> list = new List<GooglePlayGames.BasicApi.Multiplayer.Player>();
			if (rsp.Status() == CommonErrorStatus.ResponseStatus.VALID || rsp.Status() == CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
			{
				Logger.d("Got " + rsp.Length().ToUInt64() + " players");
				foreach (NativePlayer nativePlayer in rsp)
				{
					list.Add(nativePlayer.AsPlayer());
				}
			}
			callback((ResponseStatus)rsp.Status(), list);
		}

		// Token: 0x04000945 RID: 2373
		private readonly GameServices mGameServices;

		// Token: 0x020001D0 RID: 464
		internal class FetchListResponse : BaseReferenceHolder, IEnumerable, IEnumerable<NativePlayer>
		{
			// Token: 0x06000F3A RID: 3898 RVA: 0x0002FEC4 File Offset: 0x0002E0C4
			internal FetchListResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F3B RID: 3899 RVA: 0x0002FED0 File Offset: 0x0002E0D0
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F3C RID: 3900 RVA: 0x0002FED8 File Offset: 0x0002E0D8
			protected override void CallDispose(HandleRef selfPointer)
			{
				PlayerManager.PlayerManager_FetchListResponse_Dispose(base.SelfPtr());
			}

			// Token: 0x06000F3D RID: 3901 RVA: 0x0002FEE8 File Offset: 0x0002E0E8
			internal CommonErrorStatus.ResponseStatus Status()
			{
				return PlayerManager.PlayerManager_FetchListResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F3E RID: 3902 RVA: 0x0002FEF8 File Offset: 0x0002E0F8
			public IEnumerator<NativePlayer> GetEnumerator()
			{
				return PInvokeUtilities.ToEnumerator<NativePlayer>(this.Length(), (UIntPtr index) => this.GetElement(index));
			}

			// Token: 0x06000F3F RID: 3903 RVA: 0x0002FF14 File Offset: 0x0002E114
			internal UIntPtr Length()
			{
				return PlayerManager.PlayerManager_FetchListResponse_GetData_Length(base.SelfPtr());
			}

			// Token: 0x06000F40 RID: 3904 RVA: 0x0002FF24 File Offset: 0x0002E124
			internal NativePlayer GetElement(UIntPtr index)
			{
				if (index.ToUInt64() >= this.Length().ToUInt64())
				{
					throw new ArgumentOutOfRangeException();
				}
				return new NativePlayer(PlayerManager.PlayerManager_FetchListResponse_GetData_GetElement(base.SelfPtr(), index));
			}

			// Token: 0x06000F41 RID: 3905 RVA: 0x0002FF64 File Offset: 0x0002E164
			internal static PlayerManager.FetchListResponse FromPointer(IntPtr selfPointer)
			{
				if (PInvokeUtilities.IsNull(selfPointer))
				{
					return null;
				}
				return new PlayerManager.FetchListResponse(selfPointer);
			}
		}

		// Token: 0x020001D1 RID: 465
		internal class FetchResponseCollector
		{
			// Token: 0x04000946 RID: 2374
			internal int pendingCount;

			// Token: 0x04000947 RID: 2375
			internal List<NativePlayer> results = new List<NativePlayer>();

			// Token: 0x04000948 RID: 2376
			internal Action<NativePlayer[]> callback;
		}

		// Token: 0x020001D2 RID: 466
		internal class FetchResponse : BaseReferenceHolder
		{
			// Token: 0x06000F44 RID: 3908 RVA: 0x0002FF9C File Offset: 0x0002E19C
			internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F45 RID: 3909 RVA: 0x0002FFA8 File Offset: 0x0002E1A8
			protected override void CallDispose(HandleRef selfPointer)
			{
				PlayerManager.PlayerManager_FetchResponse_Dispose(base.SelfPtr());
			}

			// Token: 0x06000F46 RID: 3910 RVA: 0x0002FFB8 File Offset: 0x0002E1B8
			internal NativePlayer GetPlayer()
			{
				return new NativePlayer(PlayerManager.PlayerManager_FetchResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000F47 RID: 3911 RVA: 0x0002FFCC File Offset: 0x0002E1CC
			internal CommonErrorStatus.ResponseStatus Status()
			{
				return PlayerManager.PlayerManager_FetchResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F48 RID: 3912 RVA: 0x0002FFDC File Offset: 0x0002E1DC
			internal static PlayerManager.FetchResponse FromPointer(IntPtr selfPointer)
			{
				if (PInvokeUtilities.IsNull(selfPointer))
				{
					return null;
				}
				return new PlayerManager.FetchResponse(selfPointer);
			}
		}

		// Token: 0x020001D3 RID: 467
		internal class FetchSelfResponse : BaseReferenceHolder
		{
			// Token: 0x06000F49 RID: 3913 RVA: 0x0002FFF4 File Offset: 0x0002E1F4
			internal FetchSelfResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F4A RID: 3914 RVA: 0x00030000 File Offset: 0x0002E200
			internal CommonErrorStatus.ResponseStatus Status()
			{
				return PlayerManager.PlayerManager_FetchSelfResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F4B RID: 3915 RVA: 0x00030010 File Offset: 0x0002E210
			internal NativePlayer Self()
			{
				return new NativePlayer(PlayerManager.PlayerManager_FetchSelfResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000F4C RID: 3916 RVA: 0x00030024 File Offset: 0x0002E224
			protected override void CallDispose(HandleRef selfPointer)
			{
				PlayerManager.PlayerManager_FetchSelfResponse_Dispose(base.SelfPtr());
			}

			// Token: 0x06000F4D RID: 3917 RVA: 0x00030034 File Offset: 0x0002E234
			internal static PlayerManager.FetchSelfResponse FromPointer(IntPtr selfPointer)
			{
				if (PInvokeUtilities.IsNull(selfPointer))
				{
					return null;
				}
				return new PlayerManager.FetchSelfResponse(selfPointer);
			}
		}
	}
}
