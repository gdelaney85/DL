using System;
using AOT;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AD RID: 429
	internal class LeaderboardManager
	{
		// Token: 0x06000DDC RID: 3548 RVA: 0x0002D288 File Offset: 0x0002B488
		internal LeaderboardManager(GameServices services)
		{
			this.mServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0002D29C File Offset: 0x0002B49C
		internal int LeaderboardMaxResults
		{
			get
			{
				return 25;
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0002D2A0 File Offset: 0x0002B4A0
		internal void SubmitScore(string leaderboardId, long score, string metadata)
		{
			Misc.CheckNotNull<string>(leaderboardId, "leaderboardId");
			Logger.d(string.Concat(new object[]
			{
				"Native Submitting score: ",
				score,
				" for lb ",
				leaderboardId,
				" with metadata: ",
				metadata
			}));
			LeaderboardManager.LeaderboardManager_SubmitScore(this.mServices.AsHandle(), leaderboardId, (ulong)score, metadata ?? string.Empty);
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0002D314 File Offset: 0x0002B514
		internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
		{
			Misc.CheckNotNull<Action<CommonErrorStatus.UIStatus>>(callback);
			LeaderboardManager.LeaderboardManager_ShowAllUI(this.mServices.AsHandle(), new LeaderboardManager.ShowAllUICallback(Callbacks.InternalShowUICallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0002D340 File Offset: 0x0002B540
		internal void ShowUI(string leaderboardId, LeaderboardTimeSpan span, Action<CommonErrorStatus.UIStatus> callback)
		{
			Misc.CheckNotNull<Action<CommonErrorStatus.UIStatus>>(callback);
			LeaderboardManager.LeaderboardManager_ShowUI(this.mServices.AsHandle(), leaderboardId, (Types.LeaderboardTimeSpan)span, new LeaderboardManager.ShowUICallback(Callbacks.InternalShowUICallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0002D378 File Offset: 0x0002B578
		public void LoadLeaderboardData(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, string playerId, Action<LeaderboardScoreData> callback)
		{
			NativeScorePageToken internalObject = new NativeScorePageToken(LeaderboardManager.LeaderboardManager_ScorePageToken(this.mServices.AsHandle(), leaderboardId, (Types.LeaderboardStart)start, (Types.LeaderboardTimeSpan)timeSpan, (Types.LeaderboardCollection)collection));
			ScorePageToken token = new ScorePageToken(internalObject, leaderboardId, collection, timeSpan);
			LeaderboardManager.LeaderboardManager_Fetch(this.mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, leaderboardId, new LeaderboardManager.FetchCallback(LeaderboardManager.InternalFetchCallback), Callbacks.ToIntPtr<FetchResponse>(delegate(FetchResponse rsp)
			{
				this.HandleFetch(token, rsp, playerId, rowCount, callback);
			}, new Func<IntPtr, FetchResponse>(FetchResponse.FromPointer)));
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0002D414 File Offset: 0x0002B614
		[MonoPInvokeCallback(typeof(LeaderboardManager.FetchCallback))]
		private static void InternalFetchCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0002D424 File Offset: 0x0002B624
		internal void HandleFetch(ScorePageToken token, FetchResponse response, string selfPlayerId, int maxResults, Action<LeaderboardScoreData> callback)
		{
			LeaderboardScoreData data = new LeaderboardScoreData(token.LeaderboardId, (ResponseStatus)response.GetStatus());
			if (response.GetStatus() != CommonErrorStatus.ResponseStatus.VALID && response.GetStatus() != CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
			{
				Logger.w("Error returned from fetch: " + response.GetStatus());
				callback(data);
				return;
			}
			data.Title = response.Leaderboard().Title();
			data.Id = token.LeaderboardId;
			LeaderboardManager.LeaderboardManager_FetchScoreSummary(this.mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, token.LeaderboardId, (Types.LeaderboardTimeSpan)token.TimeSpan, (Types.LeaderboardCollection)token.Collection, new LeaderboardManager.FetchScoreSummaryCallback(LeaderboardManager.InternalFetchSummaryCallback), Callbacks.ToIntPtr<FetchScoreSummaryResponse>(delegate(FetchScoreSummaryResponse rsp)
			{
				this.HandleFetchScoreSummary(data, rsp, selfPlayerId, maxResults, token, callback);
			}, new Func<IntPtr, FetchScoreSummaryResponse>(FetchScoreSummaryResponse.FromPointer)));
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0002D544 File Offset: 0x0002B744
		[MonoPInvokeCallback(typeof(LeaderboardManager.FetchScoreSummaryCallback))]
		private static void InternalFetchSummaryCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchSummaryCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0002D554 File Offset: 0x0002B754
		internal void HandleFetchScoreSummary(LeaderboardScoreData data, FetchScoreSummaryResponse response, string selfPlayerId, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback)
		{
			if (response.GetStatus() != CommonErrorStatus.ResponseStatus.VALID && response.GetStatus() != CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
			{
				Logger.w("Error returned from fetchScoreSummary: " + response);
				data.Status = (ResponseStatus)response.GetStatus();
				callback(data);
				return;
			}
			NativeScoreSummary scoreSummary = response.GetScoreSummary();
			data.ApproximateCount = scoreSummary.ApproximateResults();
			data.PlayerScore = scoreSummary.LocalUserScore().AsScore(data.Id, selfPlayerId);
			if (maxResults <= 0)
			{
				callback(data);
				return;
			}
			this.LoadScorePage(data, maxResults, token, callback);
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0002D5E8 File Offset: 0x0002B7E8
		public void LoadScorePage(LeaderboardScoreData data, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback)
		{
			if (data == null)
			{
				data = new LeaderboardScoreData(token.LeaderboardId);
			}
			NativeScorePageToken nativeScorePageToken = (NativeScorePageToken)token.InternalObject;
			LeaderboardManager.LeaderboardManager_FetchScorePage(this.mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, nativeScorePageToken.AsPointer(), (uint)maxResults, new LeaderboardManager.FetchScorePageCallback(LeaderboardManager.InternalFetchScorePage), Callbacks.ToIntPtr<FetchScorePageResponse>(delegate(FetchScorePageResponse rsp)
			{
				this.HandleFetchScorePage(data, token, rsp, callback);
			}, new Func<IntPtr, FetchScorePageResponse>(FetchScorePageResponse.FromPointer)));
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0002D68C File Offset: 0x0002B88C
		[MonoPInvokeCallback(typeof(LeaderboardManager.FetchScorePageCallback))]
		private static void InternalFetchScorePage(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchScorePage", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0002D69C File Offset: 0x0002B89C
		internal void HandleFetchScorePage(LeaderboardScoreData data, ScorePageToken token, FetchScorePageResponse rsp, Action<LeaderboardScoreData> callback)
		{
			data.Status = (ResponseStatus)rsp.GetStatus();
			if (rsp.GetStatus() != CommonErrorStatus.ResponseStatus.VALID && rsp.GetStatus() != CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
			{
				callback(data);
			}
			NativeScorePage scorePage = rsp.GetScorePage();
			if (!scorePage.Valid())
			{
				callback(data);
			}
			if (scorePage.HasNextScorePage())
			{
				data.NextPageToken = new ScorePageToken(scorePage.GetNextScorePageToken(), token.LeaderboardId, token.Collection, token.TimeSpan);
			}
			if (scorePage.HasPrevScorePage())
			{
				data.PrevPageToken = new ScorePageToken(scorePage.GetPreviousScorePageToken(), token.LeaderboardId, token.Collection, token.TimeSpan);
			}
			foreach (NativeScoreEntry nativeScoreEntry in scorePage)
			{
				data.AddScore(nativeScoreEntry.AsScore(data.Id));
			}
			callback(data);
		}

		// Token: 0x0400093C RID: 2364
		private readonly GameServices mServices;
	}
}
