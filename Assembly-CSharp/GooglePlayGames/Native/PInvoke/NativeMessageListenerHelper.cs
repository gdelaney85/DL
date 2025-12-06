using System;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BB RID: 443
	internal class NativeMessageListenerHelper : BaseReferenceHolder
	{
		// Token: 0x06000E64 RID: 3684 RVA: 0x0002E3FC File Offset: 0x0002C5FC
		internal NativeMessageListenerHelper() : base(MessageListenerHelper.MessageListenerHelper_Construct())
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0002E40C File Offset: 0x0002C60C
		protected override void CallDispose(HandleRef selfPointer)
		{
			MessageListenerHelper.MessageListenerHelper_Dispose(selfPointer);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0002E414 File Offset: 0x0002C614
		internal void SetOnMessageReceivedCallback(NativeMessageListenerHelper.OnMessageReceived callback)
		{
			MessageListenerHelper.MessageListenerHelper_SetOnMessageReceivedCallback(base.SelfPtr(), new MessageListenerHelper.OnMessageReceivedCallback(NativeMessageListenerHelper.InternalOnMessageReceivedCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0002E434 File Offset: 0x0002C634
		[MonoPInvokeCallback(typeof(MessageListenerHelper.OnMessageReceivedCallback))]
		private static void InternalOnMessageReceivedCallback(long id, string name, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
		{
			NativeMessageListenerHelper.OnMessageReceived onMessageReceived = Callbacks.IntPtrToPermanentCallback<NativeMessageListenerHelper.OnMessageReceived>(userData);
			if (onMessageReceived == null)
			{
				return;
			}
			try
			{
				onMessageReceived(id, name, Callbacks.IntPtrAndSizeToByteArray(data, dataLength), isReliable);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing NativeMessageListenerHelper#InternalOnMessageReceivedCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0002E498 File Offset: 0x0002C698
		internal void SetOnDisconnectedCallback(Action<long, string> callback)
		{
			MessageListenerHelper.MessageListenerHelper_SetOnDisconnectedCallback(base.SelfPtr(), new MessageListenerHelper.OnDisconnectedCallback(NativeMessageListenerHelper.InternalOnDisconnectedCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0002E4B8 File Offset: 0x0002C6B8
		[MonoPInvokeCallback(typeof(MessageListenerHelper.OnDisconnectedCallback))]
		private static void InternalOnDisconnectedCallback(long id, string lostEndpointId, IntPtr userData)
		{
			Action<long, string> action = Callbacks.IntPtrToPermanentCallback<Action<long, string>>(userData);
			if (action == null)
			{
				return;
			}
			try
			{
				action(id, lostEndpointId);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing NativeMessageListenerHelper#InternalOnDisconnectedCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x02000E1D RID: 3613
		// (Invoke) Token: 0x06006E32 RID: 28210
		internal delegate void OnMessageReceived(long localClientId, string remoteEndpointId, byte[] data, bool isReliable);
	}
}
