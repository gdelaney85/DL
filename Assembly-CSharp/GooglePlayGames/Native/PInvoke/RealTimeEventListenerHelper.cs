using System;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001DB RID: 475
	internal class RealTimeEventListenerHelper : BaseReferenceHolder
	{
		// Token: 0x06000F84 RID: 3972 RVA: 0x000305F4 File Offset: 0x0002E7F4
		internal RealTimeEventListenerHelper(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00030600 File Offset: 0x0002E800
		protected override void CallDispose(HandleRef selfPointer)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_Dispose(selfPointer);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00030608 File Offset: 0x0002E808
		internal RealTimeEventListenerHelper SetOnRoomStatusChangedCallback(Action<NativeRealTimeRoom> callback)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnRoomStatusChangedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnRoomStatusChangedCallback(RealTimeEventListenerHelper.InternalOnRoomStatusChangedCallback), RealTimeEventListenerHelper.ToCallbackPointer(callback));
			return this;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00030628 File Offset: 0x0002E828
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnRoomStatusChangedCallback))]
		internal static void InternalOnRoomStatusChangedCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealTimeEventListenerHelper#InternalOnRoomStatusChangedCallback", Callbacks.Type.Permanent, response, data);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00030638 File Offset: 0x0002E838
		internal RealTimeEventListenerHelper SetOnRoomConnectedSetChangedCallback(Action<NativeRealTimeRoom> callback)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnRoomConnectedSetChangedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnRoomConnectedSetChangedCallback(RealTimeEventListenerHelper.InternalOnRoomConnectedSetChangedCallback), RealTimeEventListenerHelper.ToCallbackPointer(callback));
			return this;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00030658 File Offset: 0x0002E858
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnRoomConnectedSetChangedCallback))]
		internal static void InternalOnRoomConnectedSetChangedCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("RealTimeEventListenerHelper#InternalOnRoomConnectedSetChangedCallback", Callbacks.Type.Permanent, response, data);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00030668 File Offset: 0x0002E868
		internal RealTimeEventListenerHelper SetOnP2PConnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnP2PConnectedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnP2PConnectedCallback(RealTimeEventListenerHelper.InternalOnP2PConnectedCallback), Callbacks.ToIntPtr(callback));
			return this;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00030688 File Offset: 0x0002E888
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnP2PConnectedCallback))]
		internal static void InternalOnP2PConnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
		{
			RealTimeEventListenerHelper.PerformRoomAndParticipantCallback("InternalOnP2PConnectedCallback", room, participant, data);
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00030698 File Offset: 0x0002E898
		internal RealTimeEventListenerHelper SetOnP2PDisconnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnP2PDisconnectedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnP2PDisconnectedCallback(RealTimeEventListenerHelper.InternalOnP2PDisconnectedCallback), Callbacks.ToIntPtr(callback));
			return this;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000306B8 File Offset: 0x0002E8B8
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnP2PDisconnectedCallback))]
		internal static void InternalOnP2PDisconnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
		{
			RealTimeEventListenerHelper.PerformRoomAndParticipantCallback("InternalOnP2PDisconnectedCallback", room, participant, data);
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x000306C8 File Offset: 0x0002E8C8
		internal RealTimeEventListenerHelper SetOnParticipantStatusChangedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
		{
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnParticipantStatusChangedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnParticipantStatusChangedCallback(RealTimeEventListenerHelper.InternalOnParticipantStatusChangedCallback), Callbacks.ToIntPtr(callback));
			return this;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x000306E8 File Offset: 0x0002E8E8
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnParticipantStatusChangedCallback))]
		internal static void InternalOnParticipantStatusChangedCallback(IntPtr room, IntPtr participant, IntPtr data)
		{
			RealTimeEventListenerHelper.PerformRoomAndParticipantCallback("InternalOnParticipantStatusChangedCallback", room, participant, data);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x000306F8 File Offset: 0x0002E8F8
		internal static void PerformRoomAndParticipantCallback(string callbackName, IntPtr room, IntPtr participant, IntPtr data)
		{
			Logger.d("Entering " + callbackName);
			try
			{
				NativeRealTimeRoom arg = NativeRealTimeRoom.FromPointer(room);
				using (MultiplayerParticipant multiplayerParticipant = MultiplayerParticipant.FromPointer(participant))
				{
					Action<NativeRealTimeRoom, MultiplayerParticipant> action = Callbacks.IntPtrToPermanentCallback<Action<NativeRealTimeRoom, MultiplayerParticipant>>(data);
					if (action != null)
					{
						action(arg, multiplayerParticipant);
					}
				}
			}
			catch (Exception ex)
			{
				Logger.e(string.Concat(new object[]
				{
					"Error encountered executing ",
					callbackName,
					". Smothering to avoid passing exception into Native: ",
					ex
				}));
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000307B4 File Offset: 0x0002E9B4
		internal RealTimeEventListenerHelper SetOnDataReceivedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool> callback)
		{
			IntPtr callback_arg = Callbacks.ToIntPtr(callback);
			Logger.d("OnData Callback has addr: " + callback_arg.ToInt64());
			RealTimeEventListenerHelper.RealTimeEventListenerHelper_SetOnDataReceivedCallback(base.SelfPtr(), new RealTimeEventListenerHelper.OnDataReceivedCallback(RealTimeEventListenerHelper.InternalOnDataReceived), callback_arg);
			return this;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000307FC File Offset: 0x0002E9FC
		[MonoPInvokeCallback(typeof(RealTimeEventListenerHelper.OnDataReceivedCallback))]
		internal static void InternalOnDataReceived(IntPtr room, IntPtr participant, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
		{
			Logger.d("Entering InternalOnDataReceived: " + userData.ToInt64());
			Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool> action = Callbacks.IntPtrToPermanentCallback<Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool>>(userData);
			using (NativeRealTimeRoom nativeRealTimeRoom = NativeRealTimeRoom.FromPointer(room))
			{
				using (MultiplayerParticipant multiplayerParticipant = MultiplayerParticipant.FromPointer(participant))
				{
					if (action != null)
					{
						byte[] array = null;
						if (dataLength.ToUInt64() != 0UL)
						{
							array = new byte[dataLength.ToUInt32()];
							Marshal.Copy(data, array, 0, (int)dataLength.ToUInt32());
						}
						try
						{
							action(nativeRealTimeRoom, multiplayerParticipant, array, isReliable);
						}
						catch (Exception arg)
						{
							Logger.e("Error encountered executing InternalOnDataReceived. Smothering to avoid passing exception into Native: " + arg);
						}
					}
				}
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00030908 File Offset: 0x0002EB08
		private static IntPtr ToCallbackPointer(Action<NativeRealTimeRoom> callback)
		{
			Action<IntPtr> callback2 = delegate(IntPtr result)
			{
				NativeRealTimeRoom nativeRealTimeRoom = NativeRealTimeRoom.FromPointer(result);
				if (callback != null)
				{
					callback(nativeRealTimeRoom);
				}
				else if (nativeRealTimeRoom != null)
				{
					nativeRealTimeRoom.Dispose();
				}
			};
			return Callbacks.ToIntPtr(callback2);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00030938 File Offset: 0x0002EB38
		internal static RealTimeEventListenerHelper Create()
		{
			return new RealTimeEventListenerHelper(RealTimeEventListenerHelper.RealTimeEventListenerHelper_Construct());
		}
	}
}
