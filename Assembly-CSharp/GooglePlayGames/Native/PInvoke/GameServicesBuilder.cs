using System;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AB RID: 427
	internal class GameServicesBuilder : BaseReferenceHolder
	{
		// Token: 0x06000DCA RID: 3530 RVA: 0x0002CF58 File Offset: 0x0002B158
		private GameServicesBuilder(IntPtr selfPointer) : base(selfPointer)
		{
			InternalHooks.InternalHooks_ConfigureForUnityPlugin(base.SelfPtr());
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0002CF6C File Offset: 0x0002B16C
		internal void SetOnAuthFinishedCallback(GameServicesBuilder.AuthFinishedCallback callback)
		{
			Builder.GameServices_Builder_SetOnAuthActionFinished(base.SelfPtr(), new Builder.OnAuthActionFinishedCallback(GameServicesBuilder.InternalAuthFinishedCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0002CF8C File Offset: 0x0002B18C
		internal void EnableSnapshots()
		{
			Builder.GameServices_Builder_EnableSnapshots(base.SelfPtr());
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0002CF9C File Offset: 0x0002B19C
		internal void AddOauthScope(string scope)
		{
			Builder.GameServices_Builder_AddOauthScope(base.SelfPtr(), scope);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0002CFAC File Offset: 0x0002B1AC
		[MonoPInvokeCallback(typeof(Builder.OnAuthActionFinishedCallback))]
		private static void InternalAuthFinishedCallback(Types.AuthOperation op, CommonErrorStatus.AuthStatus status, IntPtr data)
		{
			GameServicesBuilder.AuthFinishedCallback authFinishedCallback = Callbacks.IntPtrToPermanentCallback<GameServicesBuilder.AuthFinishedCallback>(data);
			if (authFinishedCallback == null)
			{
				return;
			}
			try
			{
				authFinishedCallback(op, status);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing InternalAuthFinishedCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0002D008 File Offset: 0x0002B208
		internal void SetOnAuthStartedCallback(GameServicesBuilder.AuthStartedCallback callback)
		{
			Builder.GameServices_Builder_SetOnAuthActionStarted(base.SelfPtr(), new Builder.OnAuthActionStartedCallback(GameServicesBuilder.InternalAuthStartedCallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0002D028 File Offset: 0x0002B228
		[MonoPInvokeCallback(typeof(Builder.OnAuthActionStartedCallback))]
		private static void InternalAuthStartedCallback(Types.AuthOperation op, IntPtr data)
		{
			GameServicesBuilder.AuthStartedCallback authStartedCallback = Callbacks.IntPtrToPermanentCallback<GameServicesBuilder.AuthStartedCallback>(data);
			try
			{
				if (authStartedCallback != null)
				{
					authStartedCallback(op);
				}
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing InternalAuthStartedCallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0002D080 File Offset: 0x0002B280
		protected override void CallDispose(HandleRef selfPointer)
		{
			Builder.GameServices_Builder_Dispose(selfPointer);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0002D088 File Offset: 0x0002B288
		[MonoPInvokeCallback(typeof(Builder.OnTurnBasedMatchEventCallback))]
		private static void InternalOnTurnBasedMatchEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData)
		{
			Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> action = Callbacks.IntPtrToPermanentCallback<Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch>>(userData);
			using (NativeTurnBasedMatch nativeTurnBasedMatch = NativeTurnBasedMatch.FromPointer(match))
			{
				try
				{
					if (action != null)
					{
						action(eventType, matchId, nativeTurnBasedMatch);
					}
				}
				catch (Exception arg)
				{
					Logger.e("Error encountered executing InternalOnTurnBasedMatchEventCallback. Smothering to avoid passing exception into Native: " + arg);
				}
			}
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0002D114 File Offset: 0x0002B314
		internal void SetOnTurnBasedMatchEventCallback(Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> callback)
		{
			IntPtr callback_arg = Callbacks.ToIntPtr(callback);
			Builder.GameServices_Builder_SetOnTurnBasedMatchEvent(base.SelfPtr(), new Builder.OnTurnBasedMatchEventCallback(GameServicesBuilder.InternalOnTurnBasedMatchEventCallback), callback_arg);
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0002D140 File Offset: 0x0002B340
		[MonoPInvokeCallback(typeof(Builder.OnMultiplayerInvitationEventCallback))]
		private static void InternalOnMultiplayerInvitationEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData)
		{
			Action<Types.MultiplayerEvent, string, MultiplayerInvitation> action = Callbacks.IntPtrToPermanentCallback<Action<Types.MultiplayerEvent, string, MultiplayerInvitation>>(userData);
			using (MultiplayerInvitation multiplayerInvitation = MultiplayerInvitation.FromPointer(match))
			{
				try
				{
					if (action != null)
					{
						action(eventType, matchId, multiplayerInvitation);
					}
				}
				catch (Exception arg)
				{
					Logger.e("Error encountered executing InternalOnMultiplayerInvitationEventCallback. Smothering to avoid passing exception into Native: " + arg);
				}
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0002D1CC File Offset: 0x0002B3CC
		internal void SetOnMultiplayerInvitationEventCallback(Action<Types.MultiplayerEvent, string, MultiplayerInvitation> callback)
		{
			IntPtr callback_arg = Callbacks.ToIntPtr(callback);
			Builder.GameServices_Builder_SetOnMultiplayerInvitationEvent(base.SelfPtr(), new Builder.OnMultiplayerInvitationEventCallback(GameServicesBuilder.InternalOnMultiplayerInvitationEventCallback), callback_arg);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		internal GameServices Build(PlatformConfiguration configRef)
		{
			IntPtr selfPointer = Builder.GameServices_Builder_Create(base.SelfPtr(), HandleRef.ToIntPtr(configRef.AsHandle()));
			if (selfPointer.Equals(IntPtr.Zero))
			{
				throw new InvalidOperationException("There was an error creating a GameServices object. Check for log errors from GamesNativeSDK");
			}
			return new GameServices(selfPointer);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0002D244 File Offset: 0x0002B444
		internal static GameServicesBuilder Create()
		{
			return new GameServicesBuilder(Builder.GameServices_Builder_Construct());
		}

		// Token: 0x02000E1B RID: 3611
		// (Invoke) Token: 0x06006E2A RID: 28202
		internal delegate void AuthFinishedCallback(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status);

		// Token: 0x02000E1C RID: 3612
		// (Invoke) Token: 0x06006E2E RID: 28206
		internal delegate void AuthStartedCallback(Types.AuthOperation operation);
	}
}
