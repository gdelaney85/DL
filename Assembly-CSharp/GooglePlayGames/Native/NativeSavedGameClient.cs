using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x0200019C RID: 412
	internal class NativeSavedGameClient : ISavedGameClient
	{
		// Token: 0x06000D3E RID: 3390 RVA: 0x0002B3A8 File Offset: 0x000295A8
		internal NativeSavedGameClient(GooglePlayGames.Native.PInvoke.SnapshotManager manager)
		{
			this.mSnapshotManager = Misc.CheckNotNull<GooglePlayGames.Native.PInvoke.SnapshotManager>(manager);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0002B3D0 File Offset: 0x000295D0
		public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
		{
			Misc.CheckNotNull<string>(filename);
			Misc.CheckNotNull<Action<SavedGameRequestStatus, ISavedGameMetadata>>(callback);
			callback = NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, ISavedGameMetadata>(callback);
			if (!NativeSavedGameClient.IsValidFilename(filename))
			{
				Logger.e("Received invalid filename: " + filename);
				callback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			this.OpenWithManualConflictResolution(filename, source, false, delegate(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData)
			{
				switch (resolutionStrategy)
				{
				case ConflictResolutionStrategy.UseLongestPlaytime:
					if (original.TotalTimePlayed >= unmerged.TotalTimePlayed)
					{
						resolver.ChooseMetadata(original);
					}
					else
					{
						resolver.ChooseMetadata(unmerged);
					}
					return;
				case ConflictResolutionStrategy.UseOriginal:
					resolver.ChooseMetadata(original);
					return;
				case ConflictResolutionStrategy.UseUnmerged:
					resolver.ChooseMetadata(unmerged);
					return;
				default:
					Logger.e("Unhandled strategy " + resolutionStrategy);
					callback(SavedGameRequestStatus.InternalError, null);
					return;
				}
			}, callback);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0002B45C File Offset: 0x0002965C
		private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback)
		{
			return delegate(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData)
			{
				Logger.d("Invoking conflict callback");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					conflictCallback(resolver, original, originalData, unmerged, unmergedData);
				});
			};
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0002B484 File Offset: 0x00029684
		public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			Misc.CheckNotNull<string>(filename);
			Misc.CheckNotNull<ConflictCallback>(conflictCallback);
			Misc.CheckNotNull<Action<SavedGameRequestStatus, ISavedGameMetadata>>(completedCallback);
			conflictCallback = this.ToOnGameThread(conflictCallback);
			completedCallback = NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, ISavedGameMetadata>(completedCallback);
			if (!NativeSavedGameClient.IsValidFilename(filename))
			{
				Logger.e("Received invalid filename: " + filename);
				completedCallback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			this.InternalManualOpen(filename, source, prefetchDataOnConflict, conflictCallback, completedCallback);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0002B4F0 File Offset: 0x000296F0
		private void InternalManualOpen(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			this.mSnapshotManager.Open(filename, NativeSavedGameClient.AsDataSource(source), Types.SnapshotConflictPolicy.MANUAL, delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.OpenResponse response)
			{
				if (!response.RequestSucceeded())
				{
					completedCallback(NativeSavedGameClient.AsRequestStatus(response.ResponseStatus()), null);
				}
				else if (response.ResponseStatus() == CommonErrorStatus.SnapshotOpenStatus.VALID)
				{
					completedCallback(SavedGameRequestStatus.Success, response.Data());
				}
				else if (response.ResponseStatus() == CommonErrorStatus.SnapshotOpenStatus.VALID_WITH_CONFLICT)
				{
					NativeSnapshotMetadata original = response.ConflictOriginal();
					NativeSnapshotMetadata unmerged = response.ConflictUnmerged();
					NativeSavedGameClient.NativeConflictResolver resolver = new NativeSavedGameClient.NativeConflictResolver(this.mSnapshotManager, response.ConflictId(), original, unmerged, completedCallback, delegate()
					{
						this.InternalManualOpen(filename, source, prefetchDataOnConflict, conflictCallback, completedCallback);
					});
					if (!prefetchDataOnConflict)
					{
						conflictCallback(resolver, original, null, unmerged, null);
						return;
					}
					NativeSavedGameClient.Prefetcher @object = new NativeSavedGameClient.Prefetcher(delegate(byte[] originalData, byte[] unmergedData)
					{
						conflictCallback(resolver, original, originalData, unmerged, unmergedData);
					}, completedCallback);
					this.mSnapshotManager.Read(original, new Action<GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse>(@object.OnOriginalDataRead));
					this.mSnapshotManager.Read(unmerged, new Action<GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse>(@object.OnUnmergedDataRead));
				}
				else
				{
					Logger.e("Unhandled response status");
					completedCallback(SavedGameRequestStatus.InternalError, null);
				}
			});
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0002B558 File Offset: 0x00029758
		public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
		{
			Misc.CheckNotNull<ISavedGameMetadata>(metadata);
			Misc.CheckNotNull<Action<SavedGameRequestStatus, byte[]>>(completedCallback);
			completedCallback = NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, byte[]>(completedCallback);
			NativeSnapshotMetadata nativeSnapshotMetadata = metadata as NativeSnapshotMetadata;
			if (nativeSnapshotMetadata == null)
			{
				Logger.e("Encountered metadata that was not generated by this ISavedGameClient");
				completedCallback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			if (!nativeSnapshotMetadata.IsOpen)
			{
				Logger.e("This method requires an open ISavedGameMetadata.");
				completedCallback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			this.mSnapshotManager.Read(nativeSnapshotMetadata, delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse response)
			{
				if (!response.RequestSucceeded())
				{
					completedCallback(NativeSavedGameClient.AsRequestStatus(response.ResponseStatus()), null);
				}
				else
				{
					completedCallback(SavedGameRequestStatus.Success, response.Data());
				}
			});
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0002B5F8 File Offset: 0x000297F8
		public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
		{
			Misc.CheckNotNull<string>(uiTitle);
			Misc.CheckNotNull<Action<SelectUIStatus, ISavedGameMetadata>>(callback);
			callback = NativeSavedGameClient.ToOnGameThread<SelectUIStatus, ISavedGameMetadata>(callback);
			if (maxDisplayedSavedGames <= 0U)
			{
				Logger.e("maxDisplayedSavedGames must be greater than 0");
				callback(SelectUIStatus.BadInputError, null);
				return;
			}
			this.mSnapshotManager.SnapshotSelectUI(showCreateSaveUI, showDeleteSaveUI, maxDisplayedSavedGames, uiTitle, delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.SnapshotSelectUIResponse response)
			{
				callback(NativeSavedGameClient.AsUIStatus(response.RequestStatus()), (!response.RequestSucceeded()) ? null : response.Data());
			});
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0002B674 File Offset: 0x00029874
		public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
		{
			Misc.CheckNotNull<ISavedGameMetadata>(metadata);
			Misc.CheckNotNull<byte[]>(updatedBinaryData);
			Misc.CheckNotNull<Action<SavedGameRequestStatus, ISavedGameMetadata>>(callback);
			callback = NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, ISavedGameMetadata>(callback);
			NativeSnapshotMetadata nativeSnapshotMetadata = metadata as NativeSnapshotMetadata;
			if (nativeSnapshotMetadata == null)
			{
				Logger.e("Encountered metadata that was not generated by this ISavedGameClient");
				callback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			if (!nativeSnapshotMetadata.IsOpen)
			{
				Logger.e("This method requires an open ISavedGameMetadata.");
				callback(SavedGameRequestStatus.BadInputError, null);
				return;
			}
			this.mSnapshotManager.Commit(nativeSnapshotMetadata, NativeSavedGameClient.AsMetadataChange(updateForMetadata), updatedBinaryData, delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.CommitResponse response)
			{
				if (!response.RequestSucceeded())
				{
					callback(NativeSavedGameClient.AsRequestStatus(response.ResponseStatus()), null);
				}
				else
				{
					callback(SavedGameRequestStatus.Success, response.Data());
				}
			});
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0002B724 File Offset: 0x00029924
		public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
		{
			Misc.CheckNotNull<Action<SavedGameRequestStatus, List<ISavedGameMetadata>>>(callback);
			callback = NativeSavedGameClient.ToOnGameThread<SavedGameRequestStatus, List<ISavedGameMetadata>>(callback);
			this.mSnapshotManager.FetchAll(NativeSavedGameClient.AsDataSource(source), delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.FetchAllResponse response)
			{
				if (!response.RequestSucceeded())
				{
					callback(NativeSavedGameClient.AsRequestStatus(response.ResponseStatus()), new List<ISavedGameMetadata>());
				}
				else
				{
					callback(SavedGameRequestStatus.Success, response.Data().Cast<ISavedGameMetadata>().ToList<ISavedGameMetadata>());
				}
			});
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0002B778 File Offset: 0x00029978
		public void Delete(ISavedGameMetadata metadata)
		{
			Misc.CheckNotNull<ISavedGameMetadata>(metadata);
			this.mSnapshotManager.Delete((NativeSnapshotMetadata)metadata);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0002B794 File Offset: 0x00029994
		internal static bool IsValidFilename(string filename)
		{
			return filename != null && NativeSavedGameClient.ValidFilenameRegex.IsMatch(filename);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0002B7AC File Offset: 0x000299AC
		private static Types.SnapshotConflictPolicy AsConflictPolicy(ConflictResolutionStrategy strategy)
		{
			switch (strategy)
			{
			case ConflictResolutionStrategy.UseLongestPlaytime:
				return Types.SnapshotConflictPolicy.LONGEST_PLAYTIME;
			case ConflictResolutionStrategy.UseOriginal:
				return Types.SnapshotConflictPolicy.LAST_KNOWN_GOOD;
			case ConflictResolutionStrategy.UseUnmerged:
				return Types.SnapshotConflictPolicy.MOST_RECENTLY_MODIFIED;
			default:
				throw new InvalidOperationException("Found unhandled strategy: " + strategy);
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0002B7F0 File Offset: 0x000299F0
		private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.SnapshotOpenStatus status)
		{
			switch (status + 5)
			{
			case (CommonErrorStatus.SnapshotOpenStatus)0:
				return SavedGameRequestStatus.TimeoutError;
			default:
				if (status != CommonErrorStatus.SnapshotOpenStatus.VALID)
				{
					Logger.e("Encountered unknown status: " + status);
					return SavedGameRequestStatus.InternalError;
				}
				return SavedGameRequestStatus.Success;
			case (CommonErrorStatus.SnapshotOpenStatus)2:
				return SavedGameRequestStatus.AuthenticationError;
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0002B840 File Offset: 0x00029A40
		private static Types.DataSource AsDataSource(DataSource source)
		{
			if (source == DataSource.ReadCacheOrNetwork)
			{
				return Types.DataSource.CACHE_OR_NETWORK;
			}
			if (source != DataSource.ReadNetworkOnly)
			{
				throw new InvalidOperationException("Found unhandled DataSource: " + source);
			}
			return Types.DataSource.NETWORK_ONLY;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0002B87C File Offset: 0x00029A7C
		private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.ResponseStatus status)
		{
			switch (status + 5)
			{
			case (CommonErrorStatus.ResponseStatus)0:
				return SavedGameRequestStatus.TimeoutError;
			case CommonErrorStatus.ResponseStatus.VALID_BUT_STALE:
				Logger.e("User was not authorized (they were probably not logged in).");
				return SavedGameRequestStatus.AuthenticationError;
			case (CommonErrorStatus.ResponseStatus)3:
				return SavedGameRequestStatus.InternalError;
			case (CommonErrorStatus.ResponseStatus)4:
				Logger.e("User attempted to use the game without a valid license.");
				return SavedGameRequestStatus.AuthenticationError;
			case (CommonErrorStatus.ResponseStatus)6:
			case (CommonErrorStatus.ResponseStatus)7:
				return SavedGameRequestStatus.Success;
			}
			Logger.e("Unknown status: " + status);
			return SavedGameRequestStatus.InternalError;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0002B8F0 File Offset: 0x00029AF0
		private static SelectUIStatus AsUIStatus(CommonErrorStatus.UIStatus uiStatus)
		{
			switch (uiStatus + 6)
			{
			case (CommonErrorStatus.UIStatus)0:
				return SelectUIStatus.UserClosedUI;
			case CommonErrorStatus.UIStatus.VALID:
				return SelectUIStatus.TimeoutError;
			case (CommonErrorStatus.UIStatus)3:
				return SelectUIStatus.AuthenticationError;
			case (CommonErrorStatus.UIStatus)4:
				return SelectUIStatus.InternalError;
			case (CommonErrorStatus.UIStatus)7:
				return SelectUIStatus.SavedGameSelected;
			}
			Logger.e("Encountered unknown UI Status: " + uiStatus);
			return SelectUIStatus.InternalError;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0002B950 File Offset: 0x00029B50
		private static NativeSnapshotMetadataChange AsMetadataChange(SavedGameMetadataUpdate update)
		{
			NativeSnapshotMetadataChange.Builder builder = new NativeSnapshotMetadataChange.Builder();
			if (update.IsCoverImageUpdated)
			{
				builder.SetCoverImageFromPngData(update.UpdatedPngCoverImage);
			}
			if (update.IsDescriptionUpdated)
			{
				builder.SetDescription(update.UpdatedDescription);
			}
			if (update.IsPlayedTimeUpdated)
			{
				builder.SetPlayedTime((ulong)update.UpdatedPlayedTime.Value.TotalMilliseconds);
			}
			return builder.Build();
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0002B9C8 File Offset: 0x00029BC8
		private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
		{
			return delegate(T1 val1, T2 val2)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toConvert(val1, val2);
				});
			};
		}

		// Token: 0x0400091E RID: 2334
		private static readonly Regex ValidFilenameRegex = new Regex("\\A[a-zA-Z0-9-._~]{1,100}\\Z");

		// Token: 0x0400091F RID: 2335
		private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mSnapshotManager;

		// Token: 0x0200019D RID: 413
		private class NativeConflictResolver : IConflictResolver
		{
			// Token: 0x06000D51 RID: 3409 RVA: 0x0002B9F0 File Offset: 0x00029BF0
			internal NativeConflictResolver(GooglePlayGames.Native.PInvoke.SnapshotManager manager, string conflictId, NativeSnapshotMetadata original, NativeSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen)
			{
				this.mManager = Misc.CheckNotNull<GooglePlayGames.Native.PInvoke.SnapshotManager>(manager);
				this.mConflictId = Misc.CheckNotNull<string>(conflictId);
				this.mOriginal = Misc.CheckNotNull<NativeSnapshotMetadata>(original);
				this.mUnmerged = Misc.CheckNotNull<NativeSnapshotMetadata>(unmerged);
				this.mCompleteCallback = Misc.CheckNotNull<Action<SavedGameRequestStatus, ISavedGameMetadata>>(completeCallback);
				this.mRetryFileOpen = Misc.CheckNotNull<Action>(retryOpen);
			}

			// Token: 0x06000D52 RID: 3410 RVA: 0x0002BA50 File Offset: 0x00029C50
			public void ChooseMetadata(ISavedGameMetadata chosenMetadata)
			{
				NativeSnapshotMetadata nativeSnapshotMetadata = chosenMetadata as NativeSnapshotMetadata;
				if (nativeSnapshotMetadata != this.mOriginal && nativeSnapshotMetadata != this.mUnmerged)
				{
					Logger.e("Caller attempted to choose a version of the metadata that was not part of the conflict");
					this.mCompleteCallback(SavedGameRequestStatus.BadInputError, null);
					return;
				}
				this.mManager.Resolve(nativeSnapshotMetadata, new NativeSnapshotMetadataChange.Builder().Build(), this.mConflictId, delegate(GooglePlayGames.Native.PInvoke.SnapshotManager.CommitResponse response)
				{
					if (!response.RequestSucceeded())
					{
						this.mCompleteCallback(NativeSavedGameClient.AsRequestStatus(response.ResponseStatus()), null);
						return;
					}
					this.mRetryFileOpen();
				});
			}

			// Token: 0x04000920 RID: 2336
			private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mManager;

			// Token: 0x04000921 RID: 2337
			private readonly string mConflictId;

			// Token: 0x04000922 RID: 2338
			private readonly NativeSnapshotMetadata mOriginal;

			// Token: 0x04000923 RID: 2339
			private readonly NativeSnapshotMetadata mUnmerged;

			// Token: 0x04000924 RID: 2340
			private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback;

			// Token: 0x04000925 RID: 2341
			private readonly Action mRetryFileOpen;
		}

		// Token: 0x0200019E RID: 414
		private class Prefetcher
		{
			// Token: 0x06000D54 RID: 3412 RVA: 0x0002BAFC File Offset: 0x00029CFC
			internal Prefetcher(Action<byte[], byte[]> dataFetchedCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
			{
				this.mDataFetchedCallback = Misc.CheckNotNull<Action<byte[], byte[]>>(dataFetchedCallback);
				this.completedCallback = Misc.CheckNotNull<Action<SavedGameRequestStatus, ISavedGameMetadata>>(completedCallback);
			}

			// Token: 0x06000D55 RID: 3413 RVA: 0x0002BB28 File Offset: 0x00029D28
			internal void OnOriginalDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
			{
				object obj = this.mLock;
				lock (obj)
				{
					if (!readResponse.RequestSucceeded())
					{
						Logger.e("Encountered error while prefetching original data.");
						this.completedCallback(NativeSavedGameClient.AsRequestStatus(readResponse.ResponseStatus()), null);
						this.completedCallback = delegate(SavedGameRequestStatus A_0, ISavedGameMetadata A_1)
						{
						};
					}
					else
					{
						Logger.d("Successfully fetched original data");
						this.mOriginalDataFetched = true;
						this.mOriginalData = readResponse.Data();
						this.MaybeProceed();
					}
				}
			}

			// Token: 0x06000D56 RID: 3414 RVA: 0x0002BBE4 File Offset: 0x00029DE4
			internal void OnUnmergedDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
			{
				object obj = this.mLock;
				lock (obj)
				{
					if (!readResponse.RequestSucceeded())
					{
						Logger.e("Encountered error while prefetching unmerged data.");
						this.completedCallback(NativeSavedGameClient.AsRequestStatus(readResponse.ResponseStatus()), null);
						this.completedCallback = delegate(SavedGameRequestStatus A_0, ISavedGameMetadata A_1)
						{
						};
					}
					else
					{
						Logger.d("Successfully fetched unmerged data");
						this.mUnmergedDataFetched = true;
						this.mUnmergedData = readResponse.Data();
						this.MaybeProceed();
					}
				}
			}

			// Token: 0x06000D57 RID: 3415 RVA: 0x0002BCA0 File Offset: 0x00029EA0
			private void MaybeProceed()
			{
				if (this.mOriginalDataFetched && this.mUnmergedDataFetched)
				{
					Logger.d("Fetched data for original and unmerged, proceeding");
					this.mDataFetchedCallback(this.mOriginalData, this.mUnmergedData);
				}
				else
				{
					Logger.d(string.Concat(new object[]
					{
						"Not all data fetched - original:",
						this.mOriginalDataFetched,
						" unmerged:",
						this.mUnmergedDataFetched
					}));
				}
			}

			// Token: 0x04000926 RID: 2342
			private readonly object mLock = new object();

			// Token: 0x04000927 RID: 2343
			private bool mOriginalDataFetched;

			// Token: 0x04000928 RID: 2344
			private byte[] mOriginalData;

			// Token: 0x04000929 RID: 2345
			private bool mUnmergedDataFetched;

			// Token: 0x0400092A RID: 2346
			private byte[] mUnmergedData;

			// Token: 0x0400092B RID: 2347
			private Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback;

			// Token: 0x0400092C RID: 2348
			private readonly Action<byte[], byte[]> mDataFetchedCallback;
		}
	}
}
