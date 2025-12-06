using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x0200018F RID: 399
	public class NativeRealtimeMultiplayerClient : IRealTimeMultiplayerClient
	{
		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002974C File Offset: 0x0002794C
		internal NativeRealtimeMultiplayerClient(NativeClient nativeClient, RealtimeManager manager)
		{
			this.mNativeClient = Misc.CheckNotNull<NativeClient>(nativeClient);
			this.mRealtimeManager = Misc.CheckNotNull<RealtimeManager>(manager);
			this.mCurrentSession = this.GetTerminatedSession();
			PlayGamesHelperObject.AddPauseCallback(new Action<bool>(this.HandleAppPausing));
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x000297A4 File Offset: 0x000279A4
		private NativeRealtimeMultiplayerClient.RoomSession GetTerminatedSession()
		{
			NativeRealtimeMultiplayerClient.RoomSession roomSession = new NativeRealtimeMultiplayerClient.RoomSession(this.mRealtimeManager, new NativeRealtimeMultiplayerClient.NoopListener());
			roomSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(roomSession));
			return roomSession;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x000297D0 File Offset: 0x000279D0
		public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener)
		{
			this.CreateQuickGame(minOpponents, maxOpponents, variant, 0UL, listener);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000297E0 File Offset: 0x000279E0
		public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener)
		{
			object obj = this.mSessionLock;
			lock (obj)
			{
				NativeRealtimeMultiplayerClient.RoomSession newSession = new NativeRealtimeMultiplayerClient.RoomSession(this.mRealtimeManager, listener);
				if (this.mCurrentSession.IsActive())
				{
					Logger.e("Received attempt to create a new room without cleaning up the old one.");
					newSession.LeaveRoom();
				}
				else
				{
					this.mCurrentSession = newSession;
					Logger.d("QuickGame: Setting MinPlayersToStart = " + minOpponents);
					this.mCurrentSession.MinPlayersToStart = minOpponents;
					using (RealtimeRoomConfigBuilder realtimeRoomConfigBuilder = RealtimeRoomConfigBuilder.Create())
					{
						RealtimeRoomConfig config = realtimeRoomConfigBuilder.SetMinimumAutomatchingPlayers(minOpponents).SetMaximumAutomatchingPlayers(maxOpponents).SetVariant(variant).SetExclusiveBitMask(exclusiveBitMask).Build();
						using (config)
						{
							using (GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper = NativeRealtimeMultiplayerClient.HelperForSession(newSession))
							{
								newSession.StartRoomCreation(this.mNativeClient.GetUserId(), delegate
								{
									this.mRealtimeManager.CreateRoom(config, helper, new Action<RealtimeManager.RealTimeRoomResponse>(newSession.HandleRoomResponse));
								});
							}
						}
					}
				}
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x000299C4 File Offset: 0x00027BC4
		private static GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper HelperForSession(NativeRealtimeMultiplayerClient.RoomSession session)
		{
			return GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper.Create().SetOnDataReceivedCallback(delegate(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant, byte[] data, bool isReliable)
			{
				session.OnDataReceived(room, participant, data, isReliable);
			}).SetOnParticipantStatusChangedCallback(delegate(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
				session.OnParticipantStatusChanged(room, participant);
			}).SetOnRoomConnectedSetChangedCallback(delegate(NativeRealTimeRoom room)
			{
				session.OnConnectedSetChanged(room);
			}).SetOnRoomStatusChangedCallback(delegate(NativeRealTimeRoom room)
			{
				session.OnRoomStatusChanged(room);
			});
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00029A28 File Offset: 0x00027C28
		private void HandleAppPausing(bool paused)
		{
			if (paused)
			{
				Logger.d("Application is pausing, which disconnects the RTMP  client.  Leaving room.");
				this.LeaveRoom();
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00029A40 File Offset: 0x00027C40
		public void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener)
		{
			object obj = this.mSessionLock;
			lock (obj)
			{
				NativeRealtimeMultiplayerClient.RoomSession newRoom = new NativeRealtimeMultiplayerClient.RoomSession(this.mRealtimeManager, listener);
				if (this.mCurrentSession.IsActive())
				{
					Logger.e("Received attempt to create a new room without cleaning up the old one.");
					newRoom.LeaveRoom();
				}
				else
				{
					this.mCurrentSession = newRoom;
					this.mCurrentSession.ShowingUI = true;
					this.mRealtimeManager.ShowPlayerSelectUI(minOpponents, maxOppponents, true, delegate(PlayerSelectUIResponse response)
					{
						this.mCurrentSession.ShowingUI = false;
						if (response.Status() != CommonErrorStatus.UIStatus.VALID)
						{
							Logger.d("User did not complete invitation screen.");
							newRoom.LeaveRoom();
							return;
						}
						this.mCurrentSession.MinPlayersToStart = response.MinimumAutomatchingPlayers() + (uint)response.Count<string>() + 1U;
						using (RealtimeRoomConfigBuilder realtimeRoomConfigBuilder = RealtimeRoomConfigBuilder.Create())
						{
							realtimeRoomConfigBuilder.SetVariant(variant);
							realtimeRoomConfigBuilder.PopulateFromUIResponse(response);
							using (RealtimeRoomConfig config = realtimeRoomConfigBuilder.Build())
							{
								using (GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper = NativeRealtimeMultiplayerClient.HelperForSession(newRoom))
								{
									newRoom.StartRoomCreation(this.mNativeClient.GetUserId(), delegate
									{
										this.mRealtimeManager.CreateRoom(config, helper, new Action<RealtimeManager.RealTimeRoomResponse>(newRoom.HandleRoomResponse));
									});
								}
							}
						}
					});
				}
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00029B20 File Offset: 0x00027D20
		public void ShowWaitingRoomUI()
		{
			object obj = this.mSessionLock;
			lock (obj)
			{
				this.mCurrentSession.ShowWaitingRoomUI();
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00029B70 File Offset: 0x00027D70
		public void GetAllInvitations(Action<Invitation[]> callback)
		{
			this.mRealtimeManager.FetchInvitations(delegate(RealtimeManager.FetchInvitationsResponse response)
			{
				if (!response.RequestSucceeded())
				{
					Logger.e("Couldn't load invitations.");
					callback(new Invitation[0]);
					return;
				}
				List<Invitation> list = new List<Invitation>();
				foreach (GooglePlayGames.Native.PInvoke.MultiplayerInvitation multiplayerInvitation in response.Invitations())
				{
					using (multiplayerInvitation)
					{
						list.Add(multiplayerInvitation.AsInvitation());
					}
				}
				callback(list.ToArray());
			});
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00029BA4 File Offset: 0x00027DA4
		public void AcceptFromInbox(RealTimeMultiplayerListener listener)
		{
			object obj = this.mSessionLock;
			lock (obj)
			{
				NativeRealtimeMultiplayerClient.<AcceptFromInbox>c__AnonStorey177 <AcceptFromInbox>c__AnonStorey = new NativeRealtimeMultiplayerClient.<AcceptFromInbox>c__AnonStorey177();
				<AcceptFromInbox>c__AnonStorey.<>f__this = this;
				<AcceptFromInbox>c__AnonStorey.newRoom = new NativeRealtimeMultiplayerClient.RoomSession(this.mRealtimeManager, listener);
				if (this.mCurrentSession.IsActive())
				{
					Logger.e("Received attempt to accept invitation without cleaning up active session.");
					<AcceptFromInbox>c__AnonStorey.newRoom.LeaveRoom();
				}
				else
				{
					this.mCurrentSession = <AcceptFromInbox>c__AnonStorey.newRoom;
					this.mCurrentSession.ShowingUI = true;
					this.mRealtimeManager.ShowRoomInboxUI(delegate(RealtimeManager.RoomInboxUIResponse response)
					{
						NativeRealtimeMultiplayerClient.<AcceptFromInbox>c__AnonStorey177.<AcceptFromInbox>c__AnonStorey178 <AcceptFromInbox>c__AnonStorey2 = new NativeRealtimeMultiplayerClient.<AcceptFromInbox>c__AnonStorey177.<AcceptFromInbox>c__AnonStorey178();
						<AcceptFromInbox>c__AnonStorey2.<>f__ref$375 = <AcceptFromInbox>c__AnonStorey;
						<AcceptFromInbox>c__AnonStorey.<>f__this.mCurrentSession.ShowingUI = false;
						if (response.ResponseStatus() != CommonErrorStatus.UIStatus.VALID)
						{
							Logger.d("User did not complete invitation screen.");
							<AcceptFromInbox>c__AnonStorey.newRoom.LeaveRoom();
							return;
						}
						<AcceptFromInbox>c__AnonStorey2.invitation = response.Invitation();
						using (GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper = NativeRealtimeMultiplayerClient.HelperForSession(<AcceptFromInbox>c__AnonStorey.newRoom))
						{
							Logger.d("About to accept invitation " + <AcceptFromInbox>c__AnonStorey2.invitation.Id());
							<AcceptFromInbox>c__AnonStorey.newRoom.StartRoomCreation(<AcceptFromInbox>c__AnonStorey.<>f__this.mNativeClient.GetUserId(), delegate
							{
								<AcceptFromInbox>c__AnonStorey.<>f__this.mRealtimeManager.AcceptInvitation(<AcceptFromInbox>c__AnonStorey2.invitation, helper, delegate(RealtimeManager.RealTimeRoomResponse acceptResponse)
								{
									using (<AcceptFromInbox>c__AnonStorey2.invitation)
									{
										<AcceptFromInbox>c__AnonStorey.newRoom.HandleRoomResponse(acceptResponse);
										<AcceptFromInbox>c__AnonStorey.newRoom.SetInvitation(<AcceptFromInbox>c__AnonStorey2.invitation.AsInvitation());
									}
								});
							});
						}
					});
				}
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00029C64 File Offset: 0x00027E64
		public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener)
		{
			object obj = this.mSessionLock;
			lock (obj)
			{
				NativeRealtimeMultiplayerClient.RoomSession newRoom = new NativeRealtimeMultiplayerClient.RoomSession(this.mRealtimeManager, listener);
				if (this.mCurrentSession.IsActive())
				{
					Logger.e("Received attempt to accept invitation without cleaning up active session.");
					newRoom.LeaveRoom();
				}
				else
				{
					this.mCurrentSession = newRoom;
					this.mRealtimeManager.FetchInvitations(delegate(RealtimeManager.FetchInvitationsResponse response)
					{
						if (!response.RequestSucceeded())
						{
							Logger.e("Couldn't load invitations.");
							newRoom.LeaveRoom();
							return;
						}
						GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation;
						foreach (GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation3 in response.Invitations())
						{
							invitation = invitation3;
							using (invitation)
							{
								if (invitation.Id().Equals(invitationId))
								{
									this.mCurrentSession.MinPlayersToStart = invitation.AutomatchingSlots() + invitation.ParticipantCount();
									Logger.d("Setting MinPlayersToStart with invitation to : " + this.mCurrentSession.MinPlayersToStart);
									using (GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper = NativeRealtimeMultiplayerClient.HelperForSession(newRoom))
									{
										newRoom.StartRoomCreation(this.mNativeClient.GetUserId(), delegate
										{
											this.mRealtimeManager.AcceptInvitation(invitation, helper, new Action<RealtimeManager.RealTimeRoomResponse>(newRoom.HandleRoomResponse));
										});
										return;
									}
								}
							}
						}
						Logger.e("Room creation failed since we could not find invitation with ID " + invitationId);
						newRoom.LeaveRoom();
					});
				}
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00029D34 File Offset: 0x00027F34
		public Invitation GetInvitation()
		{
			return this.mCurrentSession.GetInvitation();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00029D44 File Offset: 0x00027F44
		public void LeaveRoom()
		{
			this.mCurrentSession.LeaveRoom();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00029D54 File Offset: 0x00027F54
		public void SendMessageToAll(bool reliable, byte[] data)
		{
			this.mCurrentSession.SendMessageToAll(reliable, data);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00029D68 File Offset: 0x00027F68
		public void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
		{
			this.mCurrentSession.SendMessageToAll(reliable, data, offset, length);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00029D7C File Offset: 0x00027F7C
		public void SendMessage(bool reliable, string participantId, byte[] data)
		{
			this.mCurrentSession.SendMessage(reliable, participantId, data);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00029D90 File Offset: 0x00027F90
		public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
		{
			this.mCurrentSession.SendMessage(reliable, participantId, data, offset, length);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00029DA8 File Offset: 0x00027FA8
		public List<Participant> GetConnectedParticipants()
		{
			return this.mCurrentSession.GetConnectedParticipants();
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00029DB8 File Offset: 0x00027FB8
		public Participant GetSelf()
		{
			return this.mCurrentSession.GetSelf();
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00029DC8 File Offset: 0x00027FC8
		public Participant GetParticipant(string participantId)
		{
			return this.mCurrentSession.GetParticipant(participantId);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00029DD8 File Offset: 0x00027FD8
		public bool IsRoomConnected()
		{
			return this.mCurrentSession.IsRoomConnected();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00029DE8 File Offset: 0x00027FE8
		public void DeclineInvitation(string invitationId)
		{
			this.mRealtimeManager.FetchInvitations(delegate(RealtimeManager.FetchInvitationsResponse response)
			{
				if (!response.RequestSucceeded())
				{
					Logger.e("Couldn't load invitations.");
					return;
				}
				foreach (GooglePlayGames.Native.PInvoke.MultiplayerInvitation multiplayerInvitation in response.Invitations())
				{
					using (multiplayerInvitation)
					{
						if (multiplayerInvitation.Id().Equals(invitationId))
						{
							this.mRealtimeManager.DeclineInvitation(multiplayerInvitation);
						}
					}
				}
			});
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00029E20 File Offset: 0x00028020
		private static T WithDefault<T>(T presented, T defaultValue) where T : class
		{
			return (presented == null) ? defaultValue : presented;
		}

		// Token: 0x040008F8 RID: 2296
		private readonly object mSessionLock = new object();

		// Token: 0x040008F9 RID: 2297
		private readonly NativeClient mNativeClient;

		// Token: 0x040008FA RID: 2298
		private readonly RealtimeManager mRealtimeManager;

		// Token: 0x040008FB RID: 2299
		private volatile NativeRealtimeMultiplayerClient.RoomSession mCurrentSession;

		// Token: 0x02000190 RID: 400
		private class NoopListener : RealTimeMultiplayerListener
		{
			// Token: 0x06000CCC RID: 3276 RVA: 0x00029E3C File Offset: 0x0002803C
			public void OnRoomSetupProgress(float percent)
			{
			}

			// Token: 0x06000CCD RID: 3277 RVA: 0x00029E40 File Offset: 0x00028040
			public void OnRoomConnected(bool success)
			{
			}

			// Token: 0x06000CCE RID: 3278 RVA: 0x00029E44 File Offset: 0x00028044
			public void OnLeftRoom()
			{
			}

			// Token: 0x06000CCF RID: 3279 RVA: 0x00029E48 File Offset: 0x00028048
			public void OnParticipantLeft(Participant participant)
			{
			}

			// Token: 0x06000CD0 RID: 3280 RVA: 0x00029E4C File Offset: 0x0002804C
			public void OnPeersConnected(string[] participantIds)
			{
			}

			// Token: 0x06000CD1 RID: 3281 RVA: 0x00029E50 File Offset: 0x00028050
			public void OnPeersDisconnected(string[] participantIds)
			{
			}

			// Token: 0x06000CD2 RID: 3282 RVA: 0x00029E54 File Offset: 0x00028054
			public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
			{
			}
		}

		// Token: 0x02000191 RID: 401
		private class RoomSession
		{
			// Token: 0x06000CD3 RID: 3283 RVA: 0x00029E58 File Offset: 0x00028058
			internal RoomSession(RealtimeManager manager, RealTimeMultiplayerListener listener)
			{
				this.mManager = Misc.CheckNotNull<RealtimeManager>(manager);
				this.mListener = new NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener(listener);
				this.EnterState(new NativeRealtimeMultiplayerClient.BeforeRoomCreateStartedState(this));
				this.mStillPreRoomCreation = true;
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x00029EA4 File Offset: 0x000280A4
			// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x00029EB0 File Offset: 0x000280B0
			internal bool ShowingUI
			{
				get
				{
					return this.mShowingUI;
				}
				set
				{
					this.mShowingUI = value;
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00029EBC File Offset: 0x000280BC
			// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00029EC4 File Offset: 0x000280C4
			internal uint MinPlayersToStart
			{
				get
				{
					return this.mMinPlayersToStart;
				}
				set
				{
					this.mMinPlayersToStart = value;
				}
			}

			// Token: 0x06000CD8 RID: 3288 RVA: 0x00029ED0 File Offset: 0x000280D0
			internal RealtimeManager Manager()
			{
				return this.mManager;
			}

			// Token: 0x06000CD9 RID: 3289 RVA: 0x00029ED8 File Offset: 0x000280D8
			internal bool IsActive()
			{
				return this.mState.IsActive();
			}

			// Token: 0x06000CDA RID: 3290 RVA: 0x00029EE8 File Offset: 0x000280E8
			internal string SelfPlayerId()
			{
				return this.mCurrentPlayerId;
			}

			// Token: 0x06000CDB RID: 3291 RVA: 0x00029EF4 File Offset: 0x000280F4
			public void SetInvitation(Invitation invitation)
			{
				this.mInvitation = invitation;
			}

			// Token: 0x06000CDC RID: 3292 RVA: 0x00029F00 File Offset: 0x00028100
			public Invitation GetInvitation()
			{
				return this.mInvitation;
			}

			// Token: 0x06000CDD RID: 3293 RVA: 0x00029F08 File Offset: 0x00028108
			internal NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener OnGameThreadListener()
			{
				return this.mListener;
			}

			// Token: 0x06000CDE RID: 3294 RVA: 0x00029F10 File Offset: 0x00028110
			internal void EnterState(NativeRealtimeMultiplayerClient.State handler)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					this.mState = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.State>(handler);
					Logger.d("Entering state: " + handler.GetType().Name);
					this.mState.OnStateEntered();
				}
			}

			// Token: 0x06000CDF RID: 3295 RVA: 0x00029F88 File Offset: 0x00028188
			internal void LeaveRoom()
			{
				if (!this.ShowingUI)
				{
					object obj = this.mLifecycleLock;
					lock (obj)
					{
						this.mState.LeaveRoom();
					}
				}
				else
				{
					Logger.d("Not leaving room since showing UI");
				}
			}

			// Token: 0x06000CE0 RID: 3296 RVA: 0x00029FF4 File Offset: 0x000281F4
			internal void ShowWaitingRoomUI()
			{
				this.mState.ShowWaitingRoomUI(this.MinPlayersToStart);
			}

			// Token: 0x06000CE1 RID: 3297 RVA: 0x0002A00C File Offset: 0x0002820C
			internal void StartRoomCreation(string currentPlayerId, Action createRoom)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					if (!this.mStillPreRoomCreation)
					{
						Logger.e("Room creation started more than once, this shouldn't happen!");
					}
					else if (!this.mState.IsActive())
					{
						Logger.w("Received an attempt to create a room after the session was already torn down!");
					}
					else
					{
						this.mCurrentPlayerId = Misc.CheckNotNull<string>(currentPlayerId);
						this.mStillPreRoomCreation = false;
						this.EnterState(new NativeRealtimeMultiplayerClient.RoomCreationPendingState(this));
						createRoom();
					}
				}
			}

			// Token: 0x06000CE2 RID: 3298 RVA: 0x0002A0B4 File Offset: 0x000282B4
			internal void OnRoomStatusChanged(NativeRealTimeRoom room)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					this.mState.OnRoomStatusChanged(room);
				}
			}

			// Token: 0x06000CE3 RID: 3299 RVA: 0x0002A104 File Offset: 0x00028304
			internal void OnConnectedSetChanged(NativeRealTimeRoom room)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					this.mState.OnConnectedSetChanged(room);
				}
			}

			// Token: 0x06000CE4 RID: 3300 RVA: 0x0002A154 File Offset: 0x00028354
			internal void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					this.mState.OnParticipantStatusChanged(room, participant);
				}
			}

			// Token: 0x06000CE5 RID: 3301 RVA: 0x0002A1A8 File Offset: 0x000283A8
			internal void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
			{
				object obj = this.mLifecycleLock;
				lock (obj)
				{
					this.mState.HandleRoomResponse(response);
				}
			}

			// Token: 0x06000CE6 RID: 3302 RVA: 0x0002A1F8 File Offset: 0x000283F8
			internal void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
			{
				this.mState.OnDataReceived(room, sender, data, isReliable);
			}

			// Token: 0x06000CE7 RID: 3303 RVA: 0x0002A20C File Offset: 0x0002840C
			internal void SendMessageToAll(bool reliable, byte[] data)
			{
				this.SendMessageToAll(reliable, data, 0, data.Length);
			}

			// Token: 0x06000CE8 RID: 3304 RVA: 0x0002A21C File Offset: 0x0002841C
			internal void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
			{
				this.mState.SendToAll(data, offset, length, reliable);
			}

			// Token: 0x06000CE9 RID: 3305 RVA: 0x0002A230 File Offset: 0x00028430
			internal void SendMessage(bool reliable, string participantId, byte[] data)
			{
				this.SendMessage(reliable, participantId, data, 0, data.Length);
			}

			// Token: 0x06000CEA RID: 3306 RVA: 0x0002A240 File Offset: 0x00028440
			internal void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
			{
				this.mState.SendToSpecificRecipient(participantId, data, offset, length, reliable);
			}

			// Token: 0x06000CEB RID: 3307 RVA: 0x0002A258 File Offset: 0x00028458
			internal List<Participant> GetConnectedParticipants()
			{
				return this.mState.GetConnectedParticipants();
			}

			// Token: 0x06000CEC RID: 3308 RVA: 0x0002A268 File Offset: 0x00028468
			internal virtual Participant GetSelf()
			{
				return this.mState.GetSelf();
			}

			// Token: 0x06000CED RID: 3309 RVA: 0x0002A278 File Offset: 0x00028478
			internal virtual Participant GetParticipant(string participantId)
			{
				return this.mState.GetParticipant(participantId);
			}

			// Token: 0x06000CEE RID: 3310 RVA: 0x0002A288 File Offset: 0x00028488
			internal virtual bool IsRoomConnected()
			{
				return this.mState.IsRoomConnected();
			}

			// Token: 0x040008FC RID: 2300
			private readonly object mLifecycleLock = new object();

			// Token: 0x040008FD RID: 2301
			private readonly NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener mListener;

			// Token: 0x040008FE RID: 2302
			private readonly RealtimeManager mManager;

			// Token: 0x040008FF RID: 2303
			private volatile string mCurrentPlayerId;

			// Token: 0x04000900 RID: 2304
			private volatile NativeRealtimeMultiplayerClient.State mState;

			// Token: 0x04000901 RID: 2305
			private volatile bool mStillPreRoomCreation;

			// Token: 0x04000902 RID: 2306
			private Invitation mInvitation;

			// Token: 0x04000903 RID: 2307
			private volatile bool mShowingUI;

			// Token: 0x04000904 RID: 2308
			private uint mMinPlayersToStart;
		}

		// Token: 0x02000192 RID: 402
		private class OnGameThreadForwardingListener
		{
			// Token: 0x06000CEF RID: 3311 RVA: 0x0002A298 File Offset: 0x00028498
			internal OnGameThreadForwardingListener(RealTimeMultiplayerListener listener)
			{
				this.mListener = Misc.CheckNotNull<RealTimeMultiplayerListener>(listener);
			}

			// Token: 0x06000CF0 RID: 3312 RVA: 0x0002A2AC File Offset: 0x000284AC
			public void RoomSetupProgress(float percent)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnRoomSetupProgress(percent);
				});
			}

			// Token: 0x06000CF1 RID: 3313 RVA: 0x0002A2E0 File Offset: 0x000284E0
			public void RoomConnected(bool success)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnRoomConnected(success);
				});
			}

			// Token: 0x06000CF2 RID: 3314 RVA: 0x0002A314 File Offset: 0x00028514
			public void LeftRoom()
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnLeftRoom();
				});
			}

			// Token: 0x06000CF3 RID: 3315 RVA: 0x0002A328 File Offset: 0x00028528
			public void PeersConnected(string[] participantIds)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnPeersConnected(participantIds);
				});
			}

			// Token: 0x06000CF4 RID: 3316 RVA: 0x0002A35C File Offset: 0x0002855C
			public void PeersDisconnected(string[] participantIds)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnPeersDisconnected(participantIds);
				});
			}

			// Token: 0x06000CF5 RID: 3317 RVA: 0x0002A390 File Offset: 0x00028590
			public void RealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnRealTimeMessageReceived(isReliable, senderId, data);
				});
			}

			// Token: 0x06000CF6 RID: 3318 RVA: 0x0002A3D0 File Offset: 0x000285D0
			public void ParticipantLeft(Participant participant)
			{
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnParticipantLeft(participant);
				});
			}

			// Token: 0x04000905 RID: 2309
			private readonly RealTimeMultiplayerListener mListener;
		}

		// Token: 0x02000193 RID: 403
		internal abstract class State
		{
			// Token: 0x06000CF9 RID: 3321 RVA: 0x0002A41C File Offset: 0x0002861C
			internal virtual void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
			{
				Logger.d(base.GetType().Name + ".HandleRoomResponse: Defaulting to no-op.");
			}

			// Token: 0x06000CFA RID: 3322 RVA: 0x0002A438 File Offset: 0x00028638
			internal virtual bool IsActive()
			{
				Logger.d(base.GetType().Name + ".IsNonPreemptable: Is preemptable by default.");
				return true;
			}

			// Token: 0x06000CFB RID: 3323 RVA: 0x0002A458 File Offset: 0x00028658
			internal virtual void LeaveRoom()
			{
				Logger.d(base.GetType().Name + ".LeaveRoom: Defaulting to no-op.");
			}

			// Token: 0x06000CFC RID: 3324 RVA: 0x0002A474 File Offset: 0x00028674
			internal virtual void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
			{
				Logger.d(base.GetType().Name + ".ShowWaitingRoomUI: Defaulting to no-op.");
			}

			// Token: 0x06000CFD RID: 3325 RVA: 0x0002A490 File Offset: 0x00028690
			internal virtual void OnStateEntered()
			{
				Logger.d(base.GetType().Name + ".OnStateEntered: Defaulting to no-op.");
			}

			// Token: 0x06000CFE RID: 3326 RVA: 0x0002A4AC File Offset: 0x000286AC
			internal virtual void OnRoomStatusChanged(NativeRealTimeRoom room)
			{
				Logger.d(base.GetType().Name + ".OnRoomStatusChanged: Defaulting to no-op.");
			}

			// Token: 0x06000CFF RID: 3327 RVA: 0x0002A4C8 File Offset: 0x000286C8
			internal virtual void OnConnectedSetChanged(NativeRealTimeRoom room)
			{
				Logger.d(base.GetType().Name + ".OnConnectedSetChanged: Defaulting to no-op.");
			}

			// Token: 0x06000D00 RID: 3328 RVA: 0x0002A4E4 File Offset: 0x000286E4
			internal virtual void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
				Logger.d(base.GetType().Name + ".OnParticipantStatusChanged: Defaulting to no-op.");
			}

			// Token: 0x06000D01 RID: 3329 RVA: 0x0002A500 File Offset: 0x00028700
			internal virtual void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
			{
				Logger.d(base.GetType().Name + ".OnDataReceived: Defaulting to no-op.");
			}

			// Token: 0x06000D02 RID: 3330 RVA: 0x0002A51C File Offset: 0x0002871C
			internal virtual void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
			{
				Logger.d(base.GetType().Name + ".SendToSpecificRecipient: Defaulting to no-op.");
			}

			// Token: 0x06000D03 RID: 3331 RVA: 0x0002A538 File Offset: 0x00028738
			internal virtual void SendToAll(byte[] data, int offset, int length, bool isReliable)
			{
				Logger.d(base.GetType().Name + ".SendToApp: Defaulting to no-op.");
			}

			// Token: 0x06000D04 RID: 3332 RVA: 0x0002A554 File Offset: 0x00028754
			internal virtual List<Participant> GetConnectedParticipants()
			{
				Logger.d(base.GetType().Name + ".GetConnectedParticipants: Returning empty connected participants");
				return new List<Participant>();
			}

			// Token: 0x06000D05 RID: 3333 RVA: 0x0002A578 File Offset: 0x00028778
			internal virtual Participant GetSelf()
			{
				Logger.d(base.GetType().Name + ".GetSelf: Returning null self.");
				return null;
			}

			// Token: 0x06000D06 RID: 3334 RVA: 0x0002A598 File Offset: 0x00028798
			internal virtual Participant GetParticipant(string participantId)
			{
				Logger.d(base.GetType().Name + ".GetSelf: Returning null participant.");
				return null;
			}

			// Token: 0x06000D07 RID: 3335 RVA: 0x0002A5B8 File Offset: 0x000287B8
			internal virtual bool IsRoomConnected()
			{
				Logger.d(base.GetType().Name + ".IsRoomConnected: Returning room not connected.");
				return false;
			}
		}

		// Token: 0x02000194 RID: 404
		private abstract class MessagingEnabledState : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D08 RID: 3336 RVA: 0x0002A5D8 File Offset: 0x000287D8
			internal MessagingEnabledState(NativeRealtimeMultiplayerClient.RoomSession session, NativeRealTimeRoom room)
			{
				this.mSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
				this.UpdateCurrentRoom(room);
			}

			// Token: 0x06000D09 RID: 3337 RVA: 0x0002A5F4 File Offset: 0x000287F4
			internal void UpdateCurrentRoom(NativeRealTimeRoom room)
			{
				if (this.mRoom != null)
				{
					this.mRoom.Dispose();
				}
				this.mRoom = Misc.CheckNotNull<NativeRealTimeRoom>(room);
				this.mNativeParticipants = this.mRoom.Participants().ToDictionary((GooglePlayGames.Native.PInvoke.MultiplayerParticipant p) => p.Id());
				this.mParticipants = (from p in this.mNativeParticipants.Values
				select p.AsParticipant()).ToDictionary((Participant p) => p.ParticipantId);
			}

			// Token: 0x06000D0A RID: 3338 RVA: 0x0002A6AC File Offset: 0x000288AC
			internal sealed override void OnRoomStatusChanged(NativeRealTimeRoom room)
			{
				this.HandleRoomStatusChanged(room);
				this.UpdateCurrentRoom(room);
			}

			// Token: 0x06000D0B RID: 3339 RVA: 0x0002A6BC File Offset: 0x000288BC
			internal virtual void HandleRoomStatusChanged(NativeRealTimeRoom room)
			{
			}

			// Token: 0x06000D0C RID: 3340 RVA: 0x0002A6C0 File Offset: 0x000288C0
			internal sealed override void OnConnectedSetChanged(NativeRealTimeRoom room)
			{
				this.HandleConnectedSetChanged(room);
				this.UpdateCurrentRoom(room);
			}

			// Token: 0x06000D0D RID: 3341 RVA: 0x0002A6D0 File Offset: 0x000288D0
			internal virtual void HandleConnectedSetChanged(NativeRealTimeRoom room)
			{
			}

			// Token: 0x06000D0E RID: 3342 RVA: 0x0002A6D4 File Offset: 0x000288D4
			internal sealed override void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
				this.HandleParticipantStatusChanged(room, participant);
				this.UpdateCurrentRoom(room);
			}

			// Token: 0x06000D0F RID: 3343 RVA: 0x0002A6E8 File Offset: 0x000288E8
			internal virtual void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
			}

			// Token: 0x06000D10 RID: 3344 RVA: 0x0002A6EC File Offset: 0x000288EC
			internal sealed override List<Participant> GetConnectedParticipants()
			{
				List<Participant> list = (from p in this.mParticipants.Values
				where p.IsConnectedToRoom
				select p).ToList<Participant>();
				list.Sort();
				return list;
			}

			// Token: 0x06000D11 RID: 3345 RVA: 0x0002A734 File Offset: 0x00028934
			internal override void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
			{
				if (!this.mNativeParticipants.ContainsKey(recipientId))
				{
					Logger.e("Attempted to send message to unknown participant " + recipientId);
					return;
				}
				if (isReliable)
				{
					this.mSession.Manager().SendReliableMessage(this.mRoom, this.mNativeParticipants[recipientId], Misc.GetSubsetBytes(data, offset, length), null);
				}
				else
				{
					this.mSession.Manager().SendUnreliableMessageToSpecificParticipants(this.mRoom, new List<GooglePlayGames.Native.PInvoke.MultiplayerParticipant>
					{
						this.mNativeParticipants[recipientId]
					}, Misc.GetSubsetBytes(data, offset, length));
				}
			}

			// Token: 0x06000D12 RID: 3346 RVA: 0x0002A7D4 File Offset: 0x000289D4
			internal override void SendToAll(byte[] data, int offset, int length, bool isReliable)
			{
				byte[] subsetBytes = Misc.GetSubsetBytes(data, offset, length);
				if (isReliable)
				{
					foreach (string recipientId in this.mNativeParticipants.Keys)
					{
						this.SendToSpecificRecipient(recipientId, subsetBytes, 0, subsetBytes.Length, true);
					}
				}
				else
				{
					this.mSession.Manager().SendUnreliableMessageToAll(this.mRoom, subsetBytes);
				}
			}

			// Token: 0x06000D13 RID: 3347 RVA: 0x0002A874 File Offset: 0x00028A74
			internal override void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
			{
				this.mSession.OnGameThreadListener().RealTimeMessageReceived(isReliable, sender.Id(), data);
			}

			// Token: 0x04000906 RID: 2310
			protected readonly NativeRealtimeMultiplayerClient.RoomSession mSession;

			// Token: 0x04000907 RID: 2311
			protected NativeRealTimeRoom mRoom;

			// Token: 0x04000908 RID: 2312
			protected Dictionary<string, GooglePlayGames.Native.PInvoke.MultiplayerParticipant> mNativeParticipants;

			// Token: 0x04000909 RID: 2313
			protected Dictionary<string, Participant> mParticipants;
		}

		// Token: 0x02000195 RID: 405
		private class BeforeRoomCreateStartedState : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D18 RID: 3352 RVA: 0x0002A8BC File Offset: 0x00028ABC
			internal BeforeRoomCreateStartedState(NativeRealtimeMultiplayerClient.RoomSession session)
			{
				this.mContainingSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
			}

			// Token: 0x06000D19 RID: 3353 RVA: 0x0002A8D0 File Offset: 0x00028AD0
			internal override void LeaveRoom()
			{
				Logger.d("Session was torn down before room was created.");
				this.mContainingSession.OnGameThreadListener().RoomConnected(false);
				this.mContainingSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(this.mContainingSession));
			}

			// Token: 0x0400090E RID: 2318
			private readonly NativeRealtimeMultiplayerClient.RoomSession mContainingSession;
		}

		// Token: 0x02000196 RID: 406
		private class RoomCreationPendingState : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D1A RID: 3354 RVA: 0x0002A904 File Offset: 0x00028B04
			internal RoomCreationPendingState(NativeRealtimeMultiplayerClient.RoomSession session)
			{
				this.mContainingSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
			}

			// Token: 0x06000D1B RID: 3355 RVA: 0x0002A918 File Offset: 0x00028B18
			internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
			{
				if (!response.RequestSucceeded())
				{
					this.mContainingSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(this.mContainingSession));
					this.mContainingSession.OnGameThreadListener().RoomConnected(false);
					return;
				}
				this.mContainingSession.EnterState(new NativeRealtimeMultiplayerClient.ConnectingState(response.Room(), this.mContainingSession));
			}

			// Token: 0x06000D1C RID: 3356 RVA: 0x0002A974 File Offset: 0x00028B74
			internal override bool IsActive()
			{
				return true;
			}

			// Token: 0x06000D1D RID: 3357 RVA: 0x0002A978 File Offset: 0x00028B78
			internal override void LeaveRoom()
			{
				Logger.d("Received request to leave room during room creation, aborting creation.");
				this.mContainingSession.EnterState(new NativeRealtimeMultiplayerClient.AbortingRoomCreationState(this.mContainingSession));
			}

			// Token: 0x0400090F RID: 2319
			private readonly NativeRealtimeMultiplayerClient.RoomSession mContainingSession;
		}

		// Token: 0x02000197 RID: 407
		private class ConnectingState : NativeRealtimeMultiplayerClient.MessagingEnabledState
		{
			// Token: 0x06000D1E RID: 3358 RVA: 0x0002A9A8 File Offset: 0x00028BA8
			internal ConnectingState(NativeRealTimeRoom room, NativeRealtimeMultiplayerClient.RoomSession session) : base(session, room)
			{
				this.mPercentPerParticipant = 80f / session.MinPlayersToStart;
			}

			// Token: 0x06000D20 RID: 3360 RVA: 0x0002AA14 File Offset: 0x00028C14
			internal override void OnStateEntered()
			{
				this.mSession.OnGameThreadListener().RoomSetupProgress(this.mPercentComplete);
			}

			// Token: 0x06000D21 RID: 3361 RVA: 0x0002AA2C File Offset: 0x00028C2C
			internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
			{
				HashSet<string> hashSet = new HashSet<string>();
				if ((room.Status() == Types.RealTimeRoomStatus.AUTO_MATCHING || room.Status() == Types.RealTimeRoomStatus.CONNECTING) && this.mSession.MinPlayersToStart <= room.ParticipantCount())
				{
					this.mSession.MinPlayersToStart = this.mSession.MinPlayersToStart + room.ParticipantCount();
					this.mPercentPerParticipant = 80f / this.mSession.MinPlayersToStart;
				}
				foreach (GooglePlayGames.Native.PInvoke.MultiplayerParticipant multiplayerParticipant in room.Participants())
				{
					using (multiplayerParticipant)
					{
						if (multiplayerParticipant.IsConnectedToRoom())
						{
							hashSet.Add(multiplayerParticipant.Id());
						}
					}
				}
				if (this.mConnectedParticipants.Equals(hashSet))
				{
					Logger.w("Received connected set callback with unchanged connected set!");
					return;
				}
				IEnumerable<string> source = this.mConnectedParticipants.Except(hashSet);
				if (room.Status() == Types.RealTimeRoomStatus.DELETED)
				{
					Logger.e("Participants disconnected during room setup, failing. Participants were: " + string.Join(",", source.ToArray<string>()));
					this.mSession.OnGameThreadListener().RoomConnected(false);
					this.mSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(this.mSession));
					return;
				}
				IEnumerable<string> source2 = hashSet.Except(this.mConnectedParticipants);
				Logger.d("New participants connected: " + string.Join(",", source2.ToArray<string>()));
				if (room.Status() == Types.RealTimeRoomStatus.ACTIVE)
				{
					Logger.d("Fully connected! Transitioning to active state.");
					this.mSession.EnterState(new NativeRealtimeMultiplayerClient.ActiveState(room, this.mSession));
					this.mSession.OnGameThreadListener().RoomConnected(true);
					return;
				}
				this.mPercentComplete += this.mPercentPerParticipant * (float)source2.Count<string>();
				this.mConnectedParticipants = hashSet;
				this.mSession.OnGameThreadListener().RoomSetupProgress(this.mPercentComplete);
			}

			// Token: 0x06000D22 RID: 3362 RVA: 0x0002AC5C File Offset: 0x00028E5C
			internal override void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
			{
				if (!NativeRealtimeMultiplayerClient.ConnectingState.FailedStatuses.Contains(participant.Status()))
				{
					return;
				}
				this.mSession.OnGameThreadListener().ParticipantLeft(participant.AsParticipant());
				if (room.Status() != Types.RealTimeRoomStatus.CONNECTING && room.Status() != Types.RealTimeRoomStatus.AUTO_MATCHING)
				{
					this.LeaveRoom();
				}
			}

			// Token: 0x06000D23 RID: 3363 RVA: 0x0002ACB4 File Offset: 0x00028EB4
			internal override void LeaveRoom()
			{
				this.mSession.EnterState(new NativeRealtimeMultiplayerClient.LeavingRoom(this.mSession, this.mRoom, delegate()
				{
					this.mSession.OnGameThreadListener().RoomConnected(false);
				}));
			}

			// Token: 0x06000D24 RID: 3364 RVA: 0x0002ACEC File Offset: 0x00028EEC
			internal override void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
			{
				this.mSession.ShowingUI = true;
				this.mSession.Manager().ShowWaitingRoomUI(this.mRoom, minimumParticipantsBeforeStarting, delegate(RealtimeManager.WaitingRoomUIResponse response)
				{
					this.mSession.ShowingUI = false;
					Logger.d("ShowWaitingRoomUI Response: " + response.ResponseStatus());
					if (response.ResponseStatus() == CommonErrorStatus.UIStatus.VALID)
					{
						Logger.d(string.Concat(new object[]
						{
							"Connecting state ShowWaitingRoomUI: room pcount:",
							response.Room().ParticipantCount(),
							" status: ",
							response.Room().Status()
						}));
						if (response.Room().Status() == Types.RealTimeRoomStatus.ACTIVE)
						{
							this.mSession.EnterState(new NativeRealtimeMultiplayerClient.ActiveState(response.Room(), this.mSession));
						}
					}
					else if (response.ResponseStatus() == CommonErrorStatus.UIStatus.ERROR_LEFT_ROOM)
					{
						this.LeaveRoom();
					}
					else
					{
						this.mSession.OnGameThreadListener().RoomSetupProgress(this.mPercentComplete);
					}
				});
			}

			// Token: 0x04000910 RID: 2320
			private const float InitialPercentComplete = 20f;

			// Token: 0x04000911 RID: 2321
			private static readonly HashSet<Types.ParticipantStatus> FailedStatuses = new HashSet<Types.ParticipantStatus>
			{
				Types.ParticipantStatus.DECLINED,
				Types.ParticipantStatus.LEFT
			};

			// Token: 0x04000912 RID: 2322
			private HashSet<string> mConnectedParticipants = new HashSet<string>();

			// Token: 0x04000913 RID: 2323
			private float mPercentComplete = 20f;

			// Token: 0x04000914 RID: 2324
			private float mPercentPerParticipant;
		}

		// Token: 0x02000198 RID: 408
		private class ActiveState : NativeRealtimeMultiplayerClient.MessagingEnabledState
		{
			// Token: 0x06000D27 RID: 3367 RVA: 0x0002AE24 File Offset: 0x00029024
			internal ActiveState(NativeRealTimeRoom room, NativeRealtimeMultiplayerClient.RoomSession session) : base(session, room)
			{
			}

			// Token: 0x06000D28 RID: 3368 RVA: 0x0002AE30 File Offset: 0x00029030
			internal override void OnStateEntered()
			{
				if (this.GetSelf() == null)
				{
					Logger.e("Room reached active state with unknown participant for the player");
					this.LeaveRoom();
				}
			}

			// Token: 0x06000D29 RID: 3369 RVA: 0x0002AE50 File Offset: 0x00029050
			internal override bool IsRoomConnected()
			{
				return true;
			}

			// Token: 0x06000D2A RID: 3370 RVA: 0x0002AE54 File Offset: 0x00029054
			internal override Participant GetParticipant(string participantId)
			{
				if (!this.mParticipants.ContainsKey(participantId))
				{
					Logger.e("Attempted to retrieve unknown participant " + participantId);
					return null;
				}
				return this.mParticipants[participantId];
			}

			// Token: 0x06000D2B RID: 3371 RVA: 0x0002AE88 File Offset: 0x00029088
			internal override Participant GetSelf()
			{
				foreach (Participant participant in this.mParticipants.Values)
				{
					if (participant.Player != null && participant.Player.id.Equals(this.mSession.SelfPlayerId()))
					{
						return participant;
					}
				}
				return null;
			}

			// Token: 0x06000D2C RID: 3372 RVA: 0x0002AF24 File Offset: 0x00029124
			internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				Dictionary<string, GooglePlayGames.Native.PInvoke.MultiplayerParticipant> dictionary = room.Participants().ToDictionary((GooglePlayGames.Native.PInvoke.MultiplayerParticipant p) => p.Id());
				foreach (string text in this.mNativeParticipants.Keys)
				{
					GooglePlayGames.Native.PInvoke.MultiplayerParticipant multiplayerParticipant = dictionary[text];
					GooglePlayGames.Native.PInvoke.MultiplayerParticipant multiplayerParticipant2 = this.mNativeParticipants[text];
					if (!multiplayerParticipant.IsConnectedToRoom())
					{
						list2.Add(text);
					}
					if (!multiplayerParticipant2.IsConnectedToRoom() && multiplayerParticipant.IsConnectedToRoom())
					{
						list.Add(text);
					}
				}
				foreach (GooglePlayGames.Native.PInvoke.MultiplayerParticipant multiplayerParticipant3 in this.mNativeParticipants.Values)
				{
					multiplayerParticipant3.Dispose();
				}
				this.mNativeParticipants = dictionary;
				this.mParticipants = (from p in this.mNativeParticipants.Values
				select p.AsParticipant()).ToDictionary((Participant p) => p.ParticipantId);
				Logger.d("Updated participant statuses: " + string.Join(",", (from p in this.mParticipants.Values
				select p.ToString()).ToArray<string>()));
				if (list2.Contains(this.GetSelf().ParticipantId))
				{
					Logger.w("Player was disconnected from the multiplayer session.");
				}
				string selfId = this.GetSelf().ParticipantId;
				list = (from peerId in list
				where !peerId.Equals(selfId)
				select peerId).ToList<string>();
				list2 = (from peerId in list2
				where !peerId.Equals(selfId)
				select peerId).ToList<string>();
				if (list.Count > 0)
				{
					list.Sort();
					this.mSession.OnGameThreadListener().PeersConnected((from peer in list
					where !peer.Equals(selfId)
					select peer).ToArray<string>());
				}
				if (list2.Count > 0)
				{
					list2.Sort();
					this.mSession.OnGameThreadListener().PeersDisconnected((from peer in list2
					where !peer.Equals(selfId)
					select peer).ToArray<string>());
				}
			}

			// Token: 0x06000D2D RID: 3373 RVA: 0x0002B1EC File Offset: 0x000293EC
			internal override void LeaveRoom()
			{
				this.mSession.EnterState(new NativeRealtimeMultiplayerClient.LeavingRoom(this.mSession, this.mRoom, delegate()
				{
					this.mSession.OnGameThreadListener().LeftRoom();
				}));
			}
		}

		// Token: 0x02000199 RID: 409
		private class ShutdownState : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D33 RID: 3379 RVA: 0x0002B258 File Offset: 0x00029458
			internal ShutdownState(NativeRealtimeMultiplayerClient.RoomSession session)
			{
				this.mSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
			}

			// Token: 0x06000D34 RID: 3380 RVA: 0x0002B26C File Offset: 0x0002946C
			internal override bool IsActive()
			{
				return false;
			}

			// Token: 0x06000D35 RID: 3381 RVA: 0x0002B270 File Offset: 0x00029470
			internal override void LeaveRoom()
			{
				this.mSession.OnGameThreadListener().LeftRoom();
			}

			// Token: 0x04000919 RID: 2329
			private readonly NativeRealtimeMultiplayerClient.RoomSession mSession;
		}

		// Token: 0x0200019A RID: 410
		private class LeavingRoom : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D36 RID: 3382 RVA: 0x0002B284 File Offset: 0x00029484
			internal LeavingRoom(NativeRealtimeMultiplayerClient.RoomSession session, NativeRealTimeRoom room, Action leavingCompleteCallback)
			{
				this.mSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
				this.mRoomToLeave = Misc.CheckNotNull<NativeRealTimeRoom>(room);
				this.mLeavingCompleteCallback = Misc.CheckNotNull<Action>(leavingCompleteCallback);
			}

			// Token: 0x06000D37 RID: 3383 RVA: 0x0002B2BC File Offset: 0x000294BC
			internal override bool IsActive()
			{
				return false;
			}

			// Token: 0x06000D38 RID: 3384 RVA: 0x0002B2C0 File Offset: 0x000294C0
			internal override void OnStateEntered()
			{
				this.mSession.Manager().LeaveRoom(this.mRoomToLeave, delegate(CommonErrorStatus.ResponseStatus status)
				{
					this.mLeavingCompleteCallback();
					this.mSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(this.mSession));
				});
			}

			// Token: 0x0400091A RID: 2330
			private readonly NativeRealtimeMultiplayerClient.RoomSession mSession;

			// Token: 0x0400091B RID: 2331
			private readonly NativeRealTimeRoom mRoomToLeave;

			// Token: 0x0400091C RID: 2332
			private readonly Action mLeavingCompleteCallback;
		}

		// Token: 0x0200019B RID: 411
		private class AbortingRoomCreationState : NativeRealtimeMultiplayerClient.State
		{
			// Token: 0x06000D3A RID: 3386 RVA: 0x0002B314 File Offset: 0x00029514
			internal AbortingRoomCreationState(NativeRealtimeMultiplayerClient.RoomSession session)
			{
				this.mSession = Misc.CheckNotNull<NativeRealtimeMultiplayerClient.RoomSession>(session);
			}

			// Token: 0x06000D3B RID: 3387 RVA: 0x0002B328 File Offset: 0x00029528
			internal override bool IsActive()
			{
				return false;
			}

			// Token: 0x06000D3C RID: 3388 RVA: 0x0002B32C File Offset: 0x0002952C
			internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
			{
				if (!response.RequestSucceeded())
				{
					this.mSession.EnterState(new NativeRealtimeMultiplayerClient.ShutdownState(this.mSession));
					this.mSession.OnGameThreadListener().RoomConnected(false);
					return;
				}
				this.mSession.EnterState(new NativeRealtimeMultiplayerClient.LeavingRoom(this.mSession, response.Room(), delegate()
				{
					this.mSession.OnGameThreadListener().RoomConnected(false);
				}));
			}

			// Token: 0x0400091D RID: 2333
			private readonly NativeRealtimeMultiplayerClient.RoomSession mSession;
		}
	}
}
