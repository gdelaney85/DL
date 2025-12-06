using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Native
{
	// Token: 0x02000187 RID: 391
	public class NativeClient : IPlayGamesClient
	{
		// Token: 0x06000C51 RID: 3153 RVA: 0x00027448 File Offset: 0x00025648
		internal NativeClient(PlayGamesClientConfiguration configuration, IClientImpl clientImpl)
		{
			PlayGamesHelperObject.CreateObject();
			this.mConfiguration = Misc.CheckNotNull<PlayGamesClientConfiguration>(configuration);
			this.clientImpl = clientImpl;
			this.rationale = configuration.PermissionRationale;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x000274A4 File Offset: 0x000256A4
		private GooglePlayGames.Native.PInvoke.GameServices GameServices()
		{
			object gameServicesLock = this.GameServicesLock;
			GooglePlayGames.Native.PInvoke.GameServices result;
			lock (gameServicesLock)
			{
				result = this.mServices;
			}
			return result;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x000274F4 File Offset: 0x000256F4
		public void Authenticate(Action<bool> callback, bool silent)
		{
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				if (this.mAuthState == NativeClient.AuthState.Authenticated)
				{
					NativeClient.InvokeCallbackOnGameThread<bool>(callback, true);
					return;
				}
				if (this.mSilentAuthFailed && silent)
				{
					NativeClient.InvokeCallbackOnGameThread<bool>(callback, false);
					return;
				}
				if (callback != null)
				{
					if (silent)
					{
						this.mSilentAuthCallbacks = (Action<bool>)Delegate.Combine(this.mSilentAuthCallbacks, callback);
					}
					else
					{
						this.mPendingAuthCallbacks = (Action<bool>)Delegate.Combine(this.mPendingAuthCallbacks, callback);
					}
				}
			}
			this.InitializeGameServices();
			if (!silent)
			{
				this.GameServices().StartAuthorizationUI();
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000275D0 File Offset: 0x000257D0
		private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback)
		{
			if (callback == null)
			{
				return delegate(T A_0)
				{
				};
			}
			return delegate(T result)
			{
				NativeClient.InvokeCallbackOnGameThread<T>(callback, result);
			};
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00027610 File Offset: 0x00025810
		private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
		{
			if (callback == null)
			{
				return;
			}
			PlayGamesHelperObject.RunOnGameThread(delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Invoking user callback on game thread");
				callback(data);
			});
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00027650 File Offset: 0x00025850
		private void InitializeGameServices()
		{
			object gameServicesLock = this.GameServicesLock;
			lock (gameServicesLock)
			{
				if (this.mServices == null)
				{
					using (GameServicesBuilder gameServicesBuilder = GameServicesBuilder.Create())
					{
						using (PlatformConfiguration platformConfiguration = this.clientImpl.CreatePlatformConfiguration())
						{
							this.RegisterInvitationDelegate(this.mConfiguration.InvitationDelegate);
							gameServicesBuilder.SetOnAuthFinishedCallback(new GameServicesBuilder.AuthFinishedCallback(this.HandleAuthTransition));
							gameServicesBuilder.SetOnTurnBasedMatchEventCallback(delegate(GooglePlayGames.Native.Cwrapper.Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match)
							{
								this.mTurnBasedClient.HandleMatchEvent(eventType, matchId, match);
							});
							gameServicesBuilder.SetOnMultiplayerInvitationEventCallback(new Action<GooglePlayGames.Native.Cwrapper.Types.MultiplayerEvent, string, GooglePlayGames.Native.PInvoke.MultiplayerInvitation>(this.HandleInvitation));
							if (this.mConfiguration.EnableSavedGames)
							{
								gameServicesBuilder.EnableSnapshots();
							}
							Debug.Log("Building GPG services, implicitly attempts silent auth");
							this.mAuthState = NativeClient.AuthState.SilentPending;
							this.mServices = gameServicesBuilder.Build(platformConfiguration);
							this.mEventsClient = new NativeEventClient(new GooglePlayGames.Native.PInvoke.EventManager(this.mServices));
							this.mQuestsClient = new NativeQuestClient(new GooglePlayGames.Native.PInvoke.QuestManager(this.mServices));
							this.mTurnBasedClient = new NativeTurnBasedMultiplayerClient(this, new TurnBasedManager(this.mServices));
							this.mTurnBasedClient.RegisterMatchDelegate(this.mConfiguration.MatchDelegate);
							this.mRealTimeClient = new NativeRealtimeMultiplayerClient(this, new RealtimeManager(this.mServices));
							if (this.mConfiguration.EnableSavedGames)
							{
								this.mSavedGameClient = new NativeSavedGameClient(new GooglePlayGames.Native.PInvoke.SnapshotManager(this.mServices));
							}
							else
							{
								this.mSavedGameClient = new UnsupportedSavedGamesClient("You must enable saved games before it can be used. See PlayGamesClientConfiguration.Builder.EnableSavedGames.");
							}
							this.mAuthState = NativeClient.AuthState.SilentPending;
							this.mTokenClient = this.clientImpl.CreateTokenClient(false);
						}
					}
				}
			}
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0002786C File Offset: 0x00025A6C
		internal void HandleInvitation(GooglePlayGames.Native.Cwrapper.Types.MultiplayerEvent eventType, string invitationId, GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation)
		{
			Action<Invitation, bool> action = this.mInvitationDelegate;
			if (action == null)
			{
				GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
				{
					"Received ",
					eventType,
					" for invitation ",
					invitationId,
					" but no handler was registered."
				}));
				return;
			}
			if (eventType == GooglePlayGames.Native.Cwrapper.Types.MultiplayerEvent.REMOVED)
			{
				GooglePlayGames.OurUtils.Logger.d("Ignoring REMOVED for invitation " + invitationId);
				return;
			}
			bool arg = eventType == GooglePlayGames.Native.Cwrapper.Types.MultiplayerEvent.UPDATED_FROM_APP_LAUNCH;
			action(invitation.AsInvitation(), arg);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x000278E8 File Offset: 0x00025AE8
		public string GetUserEmail()
		{
			if (!this.IsAuthenticated())
			{
				Debug.Log("Cannot get API client - not authenticated");
				return null;
			}
			if (!GameInfo.WebClientIdInitialized())
			{
				if (this.noWebClientIdWarningCount++ % this.webclientWarningFreq == 0)
				{
					Debug.LogError("Web client ID has not been set, cannot request email.");
					this.noWebClientIdWarningCount = this.noWebClientIdWarningCount / this.webclientWarningFreq + 1;
				}
				return null;
			}
			this.mTokenClient.SetRationale(this.rationale);
			return this.mTokenClient.GetEmail();
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00027974 File Offset: 0x00025B74
		public string GetAccessToken()
		{
			if (!this.IsAuthenticated())
			{
				Debug.Log("Cannot get API client - not authenticated");
				return null;
			}
			if (!GameInfo.WebClientIdInitialized())
			{
				if (this.noWebClientIdWarningCount++ % this.webclientWarningFreq == 0)
				{
					Debug.LogError("Web client ID has not been set, cannot request access token.");
					this.noWebClientIdWarningCount = this.noWebClientIdWarningCount / this.webclientWarningFreq + 1;
				}
				return null;
			}
			this.mTokenClient.SetRationale(this.rationale);
			return this.mTokenClient.GetAccessToken();
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00027A00 File Offset: 0x00025C00
		public string GetIdToken()
		{
			if (!this.IsAuthenticated())
			{
				Debug.Log("Cannot get API client - not authenticated");
				return null;
			}
			if (!GameInfo.WebClientIdInitialized())
			{
				if (this.noWebClientIdWarningCount++ % this.webclientWarningFreq == 0)
				{
					Debug.LogError("Web client ID has not been set, cannot request id token.");
					this.noWebClientIdWarningCount = this.noWebClientIdWarningCount / this.webclientWarningFreq + 1;
				}
				return null;
			}
			this.mTokenClient.SetRationale(this.rationale);
			return this.mTokenClient.GetIdToken(string.Empty);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00027A94 File Offset: 0x00025C94
		public bool IsAuthenticated()
		{
			object authStateLock = this.AuthStateLock;
			bool result;
			lock (authStateLock)
			{
				result = (this.mAuthState == NativeClient.AuthState.Authenticated);
			}
			return result;
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00027AE8 File Offset: 0x00025CE8
		public void LoadFriends(Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				GooglePlayGames.OurUtils.Logger.d("Cannot loadFriends when not authenticated");
				callback(false);
				return;
			}
			this.mServices.PlayerManager().FetchFriends(delegate(ResponseStatus status, List<GooglePlayGames.BasicApi.Multiplayer.Player> players)
			{
				if (status == ResponseStatus.Success || status == ResponseStatus.SuccessWithStale)
				{
					this.mFriends = players;
					callback(true);
				}
				else
				{
					this.mFriends = new List<GooglePlayGames.BasicApi.Multiplayer.Player>();
					GooglePlayGames.OurUtils.Logger.e("Got " + status + " loading friends");
					callback(false);
				}
			});
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00027B48 File Offset: 0x00025D48
		public IUserProfile[] GetFriends()
		{
			if (this.mFriends == null && !this.friendsLoading)
			{
				GooglePlayGames.OurUtils.Logger.w("Getting friends before they are loaded!!!");
				this.friendsLoading = true;
				this.LoadFriends(delegate(bool ok)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"loading: ",
						ok,
						" mFriends = ",
						this.mFriends
					}));
					this.friendsLoading = false;
				});
			}
			return (this.mFriends != null) ? this.mFriends.ToArray() : new IUserProfile[0];
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00027BBC File Offset: 0x00025DBC
		private void PopulateAchievements(uint authGeneration, GooglePlayGames.Native.PInvoke.AchievementManager.FetchAllResponse response)
		{
			if (authGeneration != this.mAuthGeneration)
			{
				GooglePlayGames.OurUtils.Logger.d("Received achievement callback after signout occurred, ignoring");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("Populating Achievements, status = " + response.Status());
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				if (response.Status() != CommonErrorStatus.ResponseStatus.VALID && response.Status() != CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
				{
					GooglePlayGames.OurUtils.Logger.e("Error retrieving achievements - check the log for more information. Failing signin.");
					Action<bool> action = this.mPendingAuthCallbacks;
					this.mPendingAuthCallbacks = null;
					if (action != null)
					{
						NativeClient.InvokeCallbackOnGameThread<bool>(action, false);
					}
					this.SignOut();
					return;
				}
				Dictionary<string, GooglePlayGames.BasicApi.Achievement> dictionary = new Dictionary<string, GooglePlayGames.BasicApi.Achievement>();
				foreach (NativeAchievement nativeAchievement in response)
				{
					using (nativeAchievement)
					{
						dictionary[nativeAchievement.Id()] = nativeAchievement.AsAchievement();
					}
				}
				GooglePlayGames.OurUtils.Logger.d("Found " + dictionary.Count + " Achievements");
				this.mAchievements = dictionary;
			}
			GooglePlayGames.OurUtils.Logger.d("Maybe finish for Achievements");
			this.MaybeFinishAuthentication();
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00027D48 File Offset: 0x00025F48
		private void MaybeFinishAuthentication()
		{
			Action<bool> action = null;
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				if (this.mUser == null || this.mAchievements == null)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"Auth not finished. User=",
						this.mUser,
						" achievements=",
						this.mAchievements
					}));
					return;
				}
				GooglePlayGames.OurUtils.Logger.d("Auth finished. Proceeding.");
				action = this.mPendingAuthCallbacks;
				this.mPendingAuthCallbacks = null;
				this.mAuthState = NativeClient.AuthState.Authenticated;
			}
			if (action != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Invoking Callbacks: " + action);
				NativeClient.InvokeCallbackOnGameThread<bool>(action, true);
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00027E24 File Offset: 0x00026024
		private void PopulateUser(uint authGeneration, GooglePlayGames.Native.PInvoke.PlayerManager.FetchSelfResponse response)
		{
			GooglePlayGames.OurUtils.Logger.d("Populating User");
			if (authGeneration != this.mAuthGeneration)
			{
				GooglePlayGames.OurUtils.Logger.d("Received user callback after signout occurred, ignoring");
				return;
			}
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				if (response.Status() != CommonErrorStatus.ResponseStatus.VALID && response.Status() != CommonErrorStatus.ResponseStatus.VALID_BUT_STALE)
				{
					GooglePlayGames.OurUtils.Logger.e("Error retrieving user, signing out");
					Action<bool> action = this.mPendingAuthCallbacks;
					this.mPendingAuthCallbacks = null;
					if (action != null)
					{
						NativeClient.InvokeCallbackOnGameThread<bool>(action, false);
					}
					this.SignOut();
					return;
				}
				this.mUser = response.Self().AsPlayer();
				this.mFriends = null;
			}
			GooglePlayGames.OurUtils.Logger.d("Found User: " + this.mUser);
			GooglePlayGames.OurUtils.Logger.d("Maybe finish for User");
			this.MaybeFinishAuthentication();
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00027F18 File Offset: 0x00026118
		private void HandleAuthTransition(GooglePlayGames.Native.Cwrapper.Types.AuthOperation operation, CommonErrorStatus.AuthStatus status)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"Starting Auth Transition. Op: ",
				operation,
				" status: ",
				status
			}));
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				if (operation != GooglePlayGames.Native.Cwrapper.Types.AuthOperation.SIGN_IN)
				{
					if (operation != GooglePlayGames.Native.Cwrapper.Types.AuthOperation.SIGN_OUT)
					{
						GooglePlayGames.OurUtils.Logger.e("Unknown AuthOperation " + operation);
					}
					else
					{
						this.ToUnauthenticated();
					}
				}
				else if (status == CommonErrorStatus.AuthStatus.VALID)
				{
					if (this.mSilentAuthCallbacks != null)
					{
						this.mPendingAuthCallbacks = (Action<bool>)Delegate.Combine(this.mPendingAuthCallbacks, this.mSilentAuthCallbacks);
						this.mSilentAuthCallbacks = null;
					}
					uint currentAuthGeneration = this.mAuthGeneration;
					this.mServices.AchievementManager().FetchAll(delegate(GooglePlayGames.Native.PInvoke.AchievementManager.FetchAllResponse results)
					{
						this.PopulateAchievements(currentAuthGeneration, results);
					});
					this.mServices.PlayerManager().FetchSelf(delegate(GooglePlayGames.Native.PInvoke.PlayerManager.FetchSelfResponse results)
					{
						this.PopulateUser(currentAuthGeneration, results);
					});
				}
				else if (this.mAuthState == NativeClient.AuthState.SilentPending)
				{
					this.mSilentAuthFailed = true;
					this.mAuthState = NativeClient.AuthState.Unauthenticated;
					Action<bool> callback = this.mSilentAuthCallbacks;
					this.mSilentAuthCallbacks = null;
					Debug.Log("Invoking callbacks, AuthState changed from silentPending to Unauthenticated.");
					NativeClient.InvokeCallbackOnGameThread<bool>(callback, false);
					if (this.mPendingAuthCallbacks != null)
					{
						Debug.Log("there are pending auth callbacks - starting AuthUI");
						this.GameServices().StartAuthorizationUI();
					}
				}
				else
				{
					Debug.Log("AuthState == " + this.mAuthState + " calling auth callbacks with failure");
					Action<bool> callback2 = this.mPendingAuthCallbacks;
					this.mPendingAuthCallbacks = null;
					NativeClient.InvokeCallbackOnGameThread<bool>(callback2, false);
				}
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0002810C File Offset: 0x0002630C
		private void ToUnauthenticated()
		{
			object authStateLock = this.AuthStateLock;
			lock (authStateLock)
			{
				this.mUser = null;
				this.mFriends = null;
				this.mAchievements = null;
				this.mAuthState = NativeClient.AuthState.Unauthenticated;
				this.mTokenClient = this.clientImpl.CreateTokenClient(true);
				this.mAuthGeneration += 1U;
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00028198 File Offset: 0x00026398
		public void SignOut()
		{
			this.ToUnauthenticated();
			if (this.GameServices() == null)
			{
				return;
			}
			this.GameServices().SignOut();
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x000281B8 File Offset: 0x000263B8
		public string GetUserId()
		{
			if (this.mUser == null)
			{
				return null;
			}
			return this.mUser.id;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000281D8 File Offset: 0x000263D8
		public string GetUserDisplayName()
		{
			if (this.mUser == null)
			{
				return null;
			}
			return this.mUser.userName;
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000281F8 File Offset: 0x000263F8
		public string GetUserImageUrl()
		{
			if (this.mUser == null)
			{
				return null;
			}
			return this.mUser.AvatarURL;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00028218 File Offset: 0x00026418
		public void GetPlayerStats(Action<CommonStatusCodes, PlayGamesLocalUser.PlayerStats> callback)
		{
			this.clientImpl.GetPlayerStats(this.GetApiClient(), callback);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0002822C File Offset: 0x0002642C
		public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
		{
			this.mServices.PlayerManager().FetchList(userIds, delegate(NativePlayer[] nativeUsers)
			{
				IUserProfile[] array = new IUserProfile[nativeUsers.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = nativeUsers[i].AsPlayer();
				}
				callback(array);
			});
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00028264 File Offset: 0x00026464
		public GooglePlayGames.BasicApi.Achievement GetAchievement(string achId)
		{
			if (this.mAchievements == null || !this.mAchievements.ContainsKey(achId))
			{
				return null;
			}
			return this.mAchievements[achId];
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000282A4 File Offset: 0x000264A4
		public void LoadAchievements(Action<GooglePlayGames.BasicApi.Achievement[]> callback)
		{
			GooglePlayGames.BasicApi.Achievement[] array = new GooglePlayGames.BasicApi.Achievement[this.mAchievements.Count];
			this.mAchievements.Values.CopyTo(array, 0);
			callback(array);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x000282E0 File Offset: 0x000264E0
		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			this.UpdateAchievement("Unlock", achId, callback, (GooglePlayGames.BasicApi.Achievement a) => a.IsUnlocked, delegate(GooglePlayGames.BasicApi.Achievement a)
			{
				a.IsUnlocked = true;
				this.GameServices().AchievementManager().Unlock(achId);
			});
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0002833C File Offset: 0x0002653C
		public void RevealAchievement(string achId, Action<bool> callback)
		{
			this.UpdateAchievement("Reveal", achId, callback, (GooglePlayGames.BasicApi.Achievement a) => a.IsRevealed, delegate(GooglePlayGames.BasicApi.Achievement a)
			{
				a.IsRevealed = true;
				this.GameServices().AchievementManager().Reveal(achId);
			});
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00028398 File Offset: 0x00026598
		private void UpdateAchievement(string updateType, string achId, Action<bool> callback, Predicate<GooglePlayGames.BasicApi.Achievement> alreadyDone, Action<GooglePlayGames.BasicApi.Achievement> updateAchievment)
		{
			callback = NativeClient.AsOnGameThreadCallback<bool>(callback);
			Misc.CheckNotNull<string>(achId);
			this.InitializeGameServices();
			GooglePlayGames.BasicApi.Achievement achievement = this.GetAchievement(achId);
			if (achievement == null)
			{
				GooglePlayGames.OurUtils.Logger.d("Could not " + updateType + ", no achievement with ID " + achId);
				callback(false);
				return;
			}
			if (alreadyDone(achievement))
			{
				GooglePlayGames.OurUtils.Logger.d("Did not need to perform " + updateType + ": on achievement " + achId);
				callback(true);
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("Performing " + updateType + " on " + achId);
			updateAchievment(achievement);
			this.GameServices().AchievementManager().Fetch(achId, delegate(GooglePlayGames.Native.PInvoke.AchievementManager.FetchResponse rsp)
			{
				if (rsp.Status() == CommonErrorStatus.ResponseStatus.VALID)
				{
					this.mAchievements.Remove(achId);
					this.mAchievements.Add(achId, rsp.Achievement().AsAchievement());
					callback(true);
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.e(string.Concat(new object[]
					{
						"Cannot refresh achievement ",
						achId,
						": ",
						rsp.Status()
					}));
					callback(false);
				}
			});
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00028498 File Offset: 0x00026698
		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			Misc.CheckNotNull<string>(achId);
			callback = NativeClient.AsOnGameThreadCallback<bool>(callback);
			this.InitializeGameServices();
			GooglePlayGames.BasicApi.Achievement achievement = this.GetAchievement(achId);
			if (achievement == null)
			{
				GooglePlayGames.OurUtils.Logger.e("Could not increment, no achievement with ID " + achId);
				callback(false);
				return;
			}
			if (!achievement.IsIncremental)
			{
				GooglePlayGames.OurUtils.Logger.e("Could not increment, achievement with ID " + achId + " was not incremental");
				callback(false);
				return;
			}
			if (steps < 0)
			{
				GooglePlayGames.OurUtils.Logger.e("Attempted to increment by negative steps");
				callback(false);
				return;
			}
			this.GameServices().AchievementManager().Increment(achId, Convert.ToUInt32(steps));
			this.GameServices().AchievementManager().Fetch(achId, delegate(GooglePlayGames.Native.PInvoke.AchievementManager.FetchResponse rsp)
			{
				if (rsp.Status() == CommonErrorStatus.ResponseStatus.VALID)
				{
					this.mAchievements.Remove(achId);
					this.mAchievements.Add(achId, rsp.Achievement().AsAchievement());
					callback(true);
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.e(string.Concat(new object[]
					{
						"Cannot refresh achievement ",
						achId,
						": ",
						rsp.Status()
					}));
					callback(false);
				}
			});
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000285A8 File Offset: 0x000267A8
		public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
		{
			Misc.CheckNotNull<string>(achId);
			callback = NativeClient.AsOnGameThreadCallback<bool>(callback);
			this.InitializeGameServices();
			GooglePlayGames.BasicApi.Achievement achievement = this.GetAchievement(achId);
			if (achievement == null)
			{
				GooglePlayGames.OurUtils.Logger.e("Could not increment, no achievement with ID " + achId);
				callback(false);
				return;
			}
			if (!achievement.IsIncremental)
			{
				GooglePlayGames.OurUtils.Logger.e("Could not increment, achievement with ID " + achId + " is not incremental");
				callback(false);
				return;
			}
			if (steps < 0)
			{
				GooglePlayGames.OurUtils.Logger.e("Attempted to increment by negative steps");
				callback(false);
				return;
			}
			this.GameServices().AchievementManager().SetStepsAtLeast(achId, Convert.ToUInt32(steps));
			this.GameServices().AchievementManager().Fetch(achId, delegate(GooglePlayGames.Native.PInvoke.AchievementManager.FetchResponse rsp)
			{
				if (rsp.Status() == CommonErrorStatus.ResponseStatus.VALID)
				{
					this.mAchievements.Remove(achId);
					this.mAchievements.Add(achId, rsp.Achievement().AsAchievement());
					callback(true);
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.e(string.Concat(new object[]
					{
						"Cannot refresh achievement ",
						achId,
						": ",
						rsp.Status()
					}));
					callback(false);
				}
			});
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x000286B8 File Offset: 0x000268B8
		public void ShowAchievementsUI(Action<UIStatus> cb)
		{
			if (!this.IsAuthenticated())
			{
				return;
			}
			Action<CommonErrorStatus.UIStatus> callback = Callbacks.NoopUICallback;
			if (cb != null)
			{
				callback = delegate(CommonErrorStatus.UIStatus result)
				{
					cb((UIStatus)result);
				};
			}
			callback = NativeClient.AsOnGameThreadCallback<CommonErrorStatus.UIStatus>(callback);
			this.GameServices().AchievementManager().ShowAllUI(callback);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00028714 File Offset: 0x00026914
		public int LeaderboardMaxResults()
		{
			return this.GameServices().LeaderboardManager().LeaderboardMaxResults;
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00028728 File Offset: 0x00026928
		public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> cb)
		{
			if (!this.IsAuthenticated())
			{
				return;
			}
			Action<CommonErrorStatus.UIStatus> callback = Callbacks.NoopUICallback;
			if (cb != null)
			{
				callback = delegate(CommonErrorStatus.UIStatus result)
				{
					cb((UIStatus)result);
				};
			}
			callback = NativeClient.AsOnGameThreadCallback<CommonErrorStatus.UIStatus>(callback);
			if (leaderboardId == null)
			{
				this.GameServices().LeaderboardManager().ShowAllUI(callback);
			}
			else
			{
				this.GameServices().LeaderboardManager().ShowUI(leaderboardId, span, callback);
			}
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x000287A4 File Offset: 0x000269A4
		public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
		{
			this.GameServices().LeaderboardManager().LoadLeaderboardData(leaderboardId, start, rowCount, collection, timeSpan, this.mUser.id, callback);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x000287D8 File Offset: 0x000269D8
		public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
		{
			this.GameServices().LeaderboardManager().LoadScorePage(null, rowCount, token, callback);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x000287FC File Offset: 0x000269FC
		public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
		{
			callback = NativeClient.AsOnGameThreadCallback<bool>(callback);
			if (!this.IsAuthenticated())
			{
				callback(false);
			}
			this.InitializeGameServices();
			if (leaderboardId == null)
			{
				throw new ArgumentNullException("leaderboardId");
			}
			this.GameServices().LeaderboardManager().SubmitScore(leaderboardId, score, null);
			callback(true);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00028854 File Offset: 0x00026A54
		public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
		{
			callback = NativeClient.AsOnGameThreadCallback<bool>(callback);
			if (!this.IsAuthenticated())
			{
				callback(false);
			}
			this.InitializeGameServices();
			if (leaderboardId == null)
			{
				throw new ArgumentNullException("leaderboardId");
			}
			this.GameServices().LeaderboardManager().SubmitScore(leaderboardId, score, metadata);
			callback(true);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x000288B0 File Offset: 0x00026AB0
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			if (!this.IsAuthenticated())
			{
				return null;
			}
			object gameServicesLock = this.GameServicesLock;
			IRealTimeMultiplayerClient result;
			lock (gameServicesLock)
			{
				result = this.mRealTimeClient;
			}
			return result;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00028910 File Offset: 0x00026B10
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			object gameServicesLock = this.GameServicesLock;
			ITurnBasedMultiplayerClient result;
			lock (gameServicesLock)
			{
				result = this.mTurnBasedClient;
			}
			return result;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00028964 File Offset: 0x00026B64
		public ISavedGameClient GetSavedGameClient()
		{
			object gameServicesLock = this.GameServicesLock;
			ISavedGameClient result;
			lock (gameServicesLock)
			{
				result = this.mSavedGameClient;
			}
			return result;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x000289B8 File Offset: 0x00026BB8
		public IEventsClient GetEventsClient()
		{
			object gameServicesLock = this.GameServicesLock;
			IEventsClient result;
			lock (gameServicesLock)
			{
				result = this.mEventsClient;
			}
			return result;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00028A0C File Offset: 0x00026C0C
		public IQuestsClient GetQuestsClient()
		{
			object gameServicesLock = this.GameServicesLock;
			IQuestsClient result;
			lock (gameServicesLock)
			{
				result = this.mQuestsClient;
			}
			return result;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00028A60 File Offset: 0x00026C60
		public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
		{
			if (invitationDelegate == null)
			{
				this.mInvitationDelegate = null;
			}
			else
			{
				this.mInvitationDelegate = Callbacks.AsOnGameThreadCallback<Invitation, bool>(delegate(Invitation invitation, bool autoAccept)
				{
					invitationDelegate(invitation, autoAccept);
				});
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00028AAC File Offset: 0x00026CAC
		public string GetToken()
		{
			if (this.mTokenClient != null)
			{
				return this.mTokenClient.GetAccessToken();
			}
			return null;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00028ACC File Offset: 0x00026CCC
		public IntPtr GetApiClient()
		{
			return InternalHooks.InternalHooks_GetApiClient(this.mServices.AsHandle());
		}

		// Token: 0x040008D3 RID: 2259
		private readonly IClientImpl clientImpl;

		// Token: 0x040008D4 RID: 2260
		private readonly object GameServicesLock = new object();

		// Token: 0x040008D5 RID: 2261
		private readonly object AuthStateLock = new object();

		// Token: 0x040008D6 RID: 2262
		private readonly PlayGamesClientConfiguration mConfiguration;

		// Token: 0x040008D7 RID: 2263
		private GooglePlayGames.Native.PInvoke.GameServices mServices;

		// Token: 0x040008D8 RID: 2264
		private volatile NativeTurnBasedMultiplayerClient mTurnBasedClient;

		// Token: 0x040008D9 RID: 2265
		private volatile NativeRealtimeMultiplayerClient mRealTimeClient;

		// Token: 0x040008DA RID: 2266
		private volatile ISavedGameClient mSavedGameClient;

		// Token: 0x040008DB RID: 2267
		private volatile IEventsClient mEventsClient;

		// Token: 0x040008DC RID: 2268
		private volatile IQuestsClient mQuestsClient;

		// Token: 0x040008DD RID: 2269
		private volatile TokenClient mTokenClient;

		// Token: 0x040008DE RID: 2270
		private volatile Action<Invitation, bool> mInvitationDelegate;

		// Token: 0x040008DF RID: 2271
		private volatile Dictionary<string, GooglePlayGames.BasicApi.Achievement> mAchievements;

		// Token: 0x040008E0 RID: 2272
		private volatile GooglePlayGames.BasicApi.Multiplayer.Player mUser;

		// Token: 0x040008E1 RID: 2273
		private volatile List<GooglePlayGames.BasicApi.Multiplayer.Player> mFriends;

		// Token: 0x040008E2 RID: 2274
		private volatile Action<bool> mPendingAuthCallbacks;

		// Token: 0x040008E3 RID: 2275
		private volatile Action<bool> mSilentAuthCallbacks;

		// Token: 0x040008E4 RID: 2276
		private volatile NativeClient.AuthState mAuthState;

		// Token: 0x040008E5 RID: 2277
		private volatile uint mAuthGeneration;

		// Token: 0x040008E6 RID: 2278
		private volatile bool mSilentAuthFailed;

		// Token: 0x040008E7 RID: 2279
		private volatile bool friendsLoading;

		// Token: 0x040008E8 RID: 2280
		private string rationale;

		// Token: 0x040008E9 RID: 2281
		private int webclientWarningFreq = 100000;

		// Token: 0x040008EA RID: 2282
		private int noWebClientIdWarningCount;

		// Token: 0x02000188 RID: 392
		private enum AuthState
		{
			// Token: 0x040008EE RID: 2286
			Unauthenticated,
			// Token: 0x040008EF RID: 2287
			Authenticated,
			// Token: 0x040008F0 RID: 2288
			SilentPending
		}
	}
}
