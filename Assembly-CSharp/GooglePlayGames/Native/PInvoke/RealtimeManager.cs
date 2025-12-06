using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001DC RID: 476
	internal class RealtimeManager
	{
		// Token: 0x06000F95 RID: 3989 RVA: 0x00030944 File Offset: 0x0002EB44
		internal RealtimeManager(GameServices gameServices)
		{
			this.mGameServices = Misc.CheckNotNull<GameServices>(gameServices);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00030958 File Offset: 0x0002EB58
		internal void CreateRoom(RealtimeRoomConfig config, RealTimeEventListenerHelper helper, Action<RealtimeManager.RealTimeRoomResponse> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_CreateRealTimeRoom(this.mGameServices.AsHandle(), config.AsPointer(), helper.AsPointer(), new RealTimeMultiplayerManager.RealTimeRoomCallback(RealtimeManager.InternalRealTimeRoomCallback), RealtimeManager.ToCallbackPointer(callback));
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00030994 File Offset: 0x0002EB94
		internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_ShowPlayerSelectUI(this.mGameServices.AsHandle(), minimumPlayers, maxiumPlayers, allowAutomatching, new RealTimeMultiplayerManager.PlayerSelectUICallback(RealtimeManager.InternalPlayerSelectUIcallback), Callbacks.ToIntPtr<PlayerSelectUIResponse>(callback, new Func<IntPtr, PlayerSelectUIResponse>(PlayerSelectUIResponse.FromPointer)));
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000309D4 File Offset: 0x0002EBD4
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.PlayerSelectUICallback))]
		internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealtimeManager#PlayerSelectUICallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000309E4 File Offset: 0x0002EBE4
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.RealTimeRoomCallback))]
		internal static void InternalRealTimeRoomCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealtimeManager#InternalRealTimeRoomCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000309F4 File Offset: 0x0002EBF4
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.RoomInboxUICallback))]
		internal static void InternalRoomInboxUICallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealtimeManager#InternalRoomInboxUICallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00030A04 File Offset: 0x0002EC04
		internal void ShowRoomInboxUI(Action<RealtimeManager.RoomInboxUIResponse> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_ShowRoomInboxUI(this.mGameServices.AsHandle(), new RealTimeMultiplayerManager.RoomInboxUICallback(RealtimeManager.InternalRoomInboxUICallback), Callbacks.ToIntPtr<RealtimeManager.RoomInboxUIResponse>(callback, new Func<IntPtr, RealtimeManager.RoomInboxUIResponse>(RealtimeManager.RoomInboxUIResponse.FromPointer)));
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00030A40 File Offset: 0x0002EC40
		internal void ShowWaitingRoomUI(NativeRealTimeRoom room, uint minimumParticipantsBeforeStarting, Action<RealtimeManager.WaitingRoomUIResponse> callback)
		{
			Misc.CheckNotNull<NativeRealTimeRoom>(room);
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_ShowWaitingRoomUI(this.mGameServices.AsHandle(), room.AsPointer(), minimumParticipantsBeforeStarting, new RealTimeMultiplayerManager.WaitingRoomUICallback(RealtimeManager.InternalWaitingRoomUICallback), Callbacks.ToIntPtr<RealtimeManager.WaitingRoomUIResponse>(callback, new Func<IntPtr, RealtimeManager.WaitingRoomUIResponse>(RealtimeManager.WaitingRoomUIResponse.FromPointer)));
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x00030A8C File Offset: 0x0002EC8C
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.WaitingRoomUICallback))]
		internal static void InternalWaitingRoomUICallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealtimeManager#InternalWaitingRoomUICallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00030A9C File Offset: 0x0002EC9C
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.FetchInvitationsCallback))]
		internal static void InternalFetchInvitationsCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealtimeManager#InternalFetchInvitationsCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00030AAC File Offset: 0x0002ECAC
		internal void FetchInvitations(Action<RealtimeManager.FetchInvitationsResponse> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_FetchInvitations(this.mGameServices.AsHandle(), new RealTimeMultiplayerManager.FetchInvitationsCallback(RealtimeManager.InternalFetchInvitationsCallback), Callbacks.ToIntPtr<RealtimeManager.FetchInvitationsResponse>(callback, new Func<IntPtr, RealtimeManager.FetchInvitationsResponse>(RealtimeManager.FetchInvitationsResponse.FromPointer)));
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00030AE8 File Offset: 0x0002ECE8
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.LeaveRoomCallback))]
		internal static void InternalLeaveRoomCallback(CommonErrorStatus.ResponseStatus response, IntPtr data)
		{
			Logger.d("Entering internal callback for InternalLeaveRoomCallback");
			Action<CommonErrorStatus.ResponseStatus> action = Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.ResponseStatus>>(data);
			if (action == null)
			{
				return;
			}
			try
			{
				action(response);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing InternalLeaveRoomCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00030B4C File Offset: 0x0002ED4C
		internal void LeaveRoom(NativeRealTimeRoom room, Action<CommonErrorStatus.ResponseStatus> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_LeaveRoom(this.mGameServices.AsHandle(), room.AsPointer(), new RealTimeMultiplayerManager.LeaveRoomCallback(RealtimeManager.InternalLeaveRoomCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00030B84 File Offset: 0x0002ED84
		internal void AcceptInvitation(MultiplayerInvitation invitation, RealTimeEventListenerHelper listener, Action<RealtimeManager.RealTimeRoomResponse> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_AcceptInvitation(this.mGameServices.AsHandle(), invitation.AsPointer(), listener.AsPointer(), new RealTimeMultiplayerManager.RealTimeRoomCallback(RealtimeManager.InternalRealTimeRoomCallback), RealtimeManager.ToCallbackPointer(callback));
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00030BC0 File Offset: 0x0002EDC0
		internal void DeclineInvitation(MultiplayerInvitation invitation)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_DeclineInvitation(this.mGameServices.AsHandle(), invitation.AsPointer());
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00030BD8 File Offset: 0x0002EDD8
		internal void SendReliableMessage(NativeRealTimeRoom room, MultiplayerParticipant participant, byte[] data, Action<CommonErrorStatus.MultiplayerStatus> callback)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_SendReliableMessage(this.mGameServices.AsHandle(), room.AsPointer(), participant.AsPointer(), data, PInvokeUtilities.ArrayToSizeT<byte>(data), new RealTimeMultiplayerManager.SendReliableMessageCallback(RealtimeManager.InternalSendReliableMessageCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00030C1C File Offset: 0x0002EE1C
		[MonoPInvokeCallback(typeof(RealTimeMultiplayerManager.SendReliableMessageCallback))]
		internal static void InternalSendReliableMessageCallback(CommonErrorStatus.MultiplayerStatus response, IntPtr data)
		{
			Logger.d("Entering internal callback for InternalSendReliableMessageCallback " + response);
			Action<CommonErrorStatus.MultiplayerStatus> action = Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.MultiplayerStatus>>(data);
			if (action == null)
			{
				return;
			}
			try
			{
				action(response);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing InternalSendReliableMessageCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00030C8C File Offset: 0x0002EE8C
		internal void SendUnreliableMessageToAll(NativeRealTimeRoom room, byte[] data)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_SendUnreliableMessageToOthers(this.mGameServices.AsHandle(), room.AsPointer(), data, PInvokeUtilities.ArrayToSizeT<byte>(data));
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00030CB8 File Offset: 0x0002EEB8
		internal void SendUnreliableMessageToSpecificParticipants(NativeRealTimeRoom room, List<MultiplayerParticipant> recipients, byte[] data)
		{
			RealTimeMultiplayerManager.RealTimeMultiplayerManager_SendUnreliableMessage(this.mGameServices.AsHandle(), room.AsPointer(), (from r in recipients
			select r.AsPointer()).ToArray<IntPtr>(), new UIntPtr((ulong)recipients.LongCount<MultiplayerParticipant>()), data, PInvokeUtilities.ArrayToSizeT<byte>(data));
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00030D18 File Offset: 0x0002EF18
		private static IntPtr ToCallbackPointer(Action<RealtimeManager.RealTimeRoomResponse> callback)
		{
			return Callbacks.ToIntPtr<RealtimeManager.RealTimeRoomResponse>(callback, new Func<IntPtr, RealtimeManager.RealTimeRoomResponse>(RealtimeManager.RealTimeRoomResponse.FromPointer));
		}

		// Token: 0x0400094A RID: 2378
		private readonly GameServices mGameServices;

		// Token: 0x020001DD RID: 477
		internal class RealTimeRoomResponse : BaseReferenceHolder
		{
			// Token: 0x06000FAA RID: 4010 RVA: 0x00030D34 File Offset: 0x0002EF34
			internal RealTimeRoomResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FAB RID: 4011 RVA: 0x00030D40 File Offset: 0x0002EF40
			internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
			{
				return RealTimeMultiplayerManager.RealTimeMultiplayerManager_RealTimeRoomResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FAC RID: 4012 RVA: 0x00030D50 File Offset: 0x0002EF50
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.MultiplayerStatus)0;
			}

			// Token: 0x06000FAD RID: 4013 RVA: 0x00030D5C File Offset: 0x0002EF5C
			internal NativeRealTimeRoom Room()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				return new NativeRealTimeRoom(RealTimeMultiplayerManager.RealTimeMultiplayerManager_RealTimeRoomResponse_GetRoom(base.SelfPtr()));
			}

			// Token: 0x06000FAE RID: 4014 RVA: 0x00030D7C File Offset: 0x0002EF7C
			protected override void CallDispose(HandleRef selfPointer)
			{
				RealTimeMultiplayerManager.RealTimeMultiplayerManager_RealTimeRoomResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FAF RID: 4015 RVA: 0x00030D84 File Offset: 0x0002EF84
			internal static RealtimeManager.RealTimeRoomResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new RealtimeManager.RealTimeRoomResponse(pointer);
			}
		}

		// Token: 0x020001DE RID: 478
		internal class RoomInboxUIResponse : BaseReferenceHolder
		{
			// Token: 0x06000FB0 RID: 4016 RVA: 0x00030DA4 File Offset: 0x0002EFA4
			internal RoomInboxUIResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FB1 RID: 4017 RVA: 0x00030DB0 File Offset: 0x0002EFB0
			internal CommonErrorStatus.UIStatus ResponseStatus()
			{
				return RealTimeMultiplayerManager.RealTimeMultiplayerManager_RoomInboxUIResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FB2 RID: 4018 RVA: 0x00030DC0 File Offset: 0x0002EFC0
			internal MultiplayerInvitation Invitation()
			{
				if (this.ResponseStatus() != CommonErrorStatus.UIStatus.VALID)
				{
					return null;
				}
				return new MultiplayerInvitation(RealTimeMultiplayerManager.RealTimeMultiplayerManager_RoomInboxUIResponse_GetInvitation(base.SelfPtr()));
			}

			// Token: 0x06000FB3 RID: 4019 RVA: 0x00030DE0 File Offset: 0x0002EFE0
			protected override void CallDispose(HandleRef selfPointer)
			{
				RealTimeMultiplayerManager.RealTimeMultiplayerManager_RoomInboxUIResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FB4 RID: 4020 RVA: 0x00030DE8 File Offset: 0x0002EFE8
			internal static RealtimeManager.RoomInboxUIResponse FromPointer(IntPtr pointer)
			{
				if (PInvokeUtilities.IsNull(pointer))
				{
					return null;
				}
				return new RealtimeManager.RoomInboxUIResponse(pointer);
			}
		}

		// Token: 0x020001DF RID: 479
		internal class WaitingRoomUIResponse : BaseReferenceHolder
		{
			// Token: 0x06000FB5 RID: 4021 RVA: 0x00030E00 File Offset: 0x0002F000
			internal WaitingRoomUIResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FB6 RID: 4022 RVA: 0x00030E0C File Offset: 0x0002F00C
			internal CommonErrorStatus.UIStatus ResponseStatus()
			{
				return RealTimeMultiplayerManager.RealTimeMultiplayerManager_WaitingRoomUIResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FB7 RID: 4023 RVA: 0x00030E1C File Offset: 0x0002F01C
			internal NativeRealTimeRoom Room()
			{
				if (this.ResponseStatus() != CommonErrorStatus.UIStatus.VALID)
				{
					return null;
				}
				return new NativeRealTimeRoom(RealTimeMultiplayerManager.RealTimeMultiplayerManager_WaitingRoomUIResponse_GetRoom(base.SelfPtr()));
			}

			// Token: 0x06000FB8 RID: 4024 RVA: 0x00030E3C File Offset: 0x0002F03C
			protected override void CallDispose(HandleRef selfPointer)
			{
				RealTimeMultiplayerManager.RealTimeMultiplayerManager_WaitingRoomUIResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FB9 RID: 4025 RVA: 0x00030E44 File Offset: 0x0002F044
			internal static RealtimeManager.WaitingRoomUIResponse FromPointer(IntPtr pointer)
			{
				if (PInvokeUtilities.IsNull(pointer))
				{
					return null;
				}
				return new RealtimeManager.WaitingRoomUIResponse(pointer);
			}
		}

		// Token: 0x020001E0 RID: 480
		internal class FetchInvitationsResponse : BaseReferenceHolder
		{
			// Token: 0x06000FBA RID: 4026 RVA: 0x00030E5C File Offset: 0x0002F05C
			internal FetchInvitationsResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FBB RID: 4027 RVA: 0x00030E68 File Offset: 0x0002F068
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000FBC RID: 4028 RVA: 0x00030E74 File Offset: 0x0002F074
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return RealTimeMultiplayerManager.RealTimeMultiplayerManager_FetchInvitationsResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FBD RID: 4029 RVA: 0x00030E84 File Offset: 0x0002F084
			internal IEnumerable<MultiplayerInvitation> Invitations()
			{
				return PInvokeUtilities.ToEnumerable<MultiplayerInvitation>(RealTimeMultiplayerManager.RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_Length(base.SelfPtr()), (UIntPtr index) => new MultiplayerInvitation(RealTimeMultiplayerManager.RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_GetElement(base.SelfPtr(), index)));
			}

			// Token: 0x06000FBE RID: 4030 RVA: 0x00030EA4 File Offset: 0x0002F0A4
			protected override void CallDispose(HandleRef selfPointer)
			{
				RealTimeMultiplayerManager.RealTimeMultiplayerManager_FetchInvitationsResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FBF RID: 4031 RVA: 0x00030EAC File Offset: 0x0002F0AC
			internal static RealtimeManager.FetchInvitationsResponse FromPointer(IntPtr pointer)
			{
				if (PInvokeUtilities.IsNull(pointer))
				{
					return null;
				}
				return new RealtimeManager.FetchInvitationsResponse(pointer);
			}
		}
	}
}
