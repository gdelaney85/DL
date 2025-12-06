using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001A7 RID: 423
	internal class EventManager
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x0002CD10 File Offset: 0x0002AF10
		internal EventManager(GameServices services)
		{
			this.mServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0002CD24 File Offset: 0x0002AF24
		internal void FetchAll(Types.DataSource source, Action<EventManager.FetchAllResponse> callback)
		{
			EventManager.EventManager_FetchAll(this.mServices.AsHandle(), source, new EventManager.FetchAllCallback(EventManager.InternalFetchAllCallback), Callbacks.ToIntPtr<EventManager.FetchAllResponse>(callback, new Func<IntPtr, EventManager.FetchAllResponse>(EventManager.FetchAllResponse.FromPointer)));
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0002CD60 File Offset: 0x0002AF60
		[MonoPInvokeCallback(typeof(EventManager.FetchAllCallback))]
		internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("EventManager#FetchAllCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0002CD70 File Offset: 0x0002AF70
		internal void Fetch(Types.DataSource source, string eventId, Action<EventManager.FetchResponse> callback)
		{
			EventManager.EventManager_Fetch(this.mServices.AsHandle(), source, eventId, new EventManager.FetchCallback(EventManager.InternalFetchCallback), Callbacks.ToIntPtr<EventManager.FetchResponse>(callback, new Func<IntPtr, EventManager.FetchResponse>(EventManager.FetchResponse.FromPointer)));
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0002CDB0 File Offset: 0x0002AFB0
		[MonoPInvokeCallback(typeof(EventManager.FetchCallback))]
		internal static void InternalFetchCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("EventManager#FetchCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
		internal void Increment(string eventId, uint steps)
		{
			EventManager.EventManager_Increment(this.mServices.AsHandle(), eventId, steps);
		}

		// Token: 0x0400093A RID: 2362
		private readonly GameServices mServices;

		// Token: 0x020001A8 RID: 424
		internal class FetchResponse : BaseReferenceHolder
		{
			// Token: 0x06000DB3 RID: 3507 RVA: 0x0002CDD4 File Offset: 0x0002AFD4
			internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000DB4 RID: 3508 RVA: 0x0002CDE0 File Offset: 0x0002AFE0
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return EventManager.EventManager_FetchResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000DB5 RID: 3509 RVA: 0x0002CDF0 File Offset: 0x0002AFF0
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000DB6 RID: 3510 RVA: 0x0002CDFC File Offset: 0x0002AFFC
			internal NativeEvent Data()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				return new NativeEvent(EventManager.EventManager_FetchResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000DB7 RID: 3511 RVA: 0x0002CE1C File Offset: 0x0002B01C
			protected override void CallDispose(HandleRef selfPointer)
			{
				EventManager.EventManager_FetchResponse_Dispose(selfPointer);
			}

			// Token: 0x06000DB8 RID: 3512 RVA: 0x0002CE24 File Offset: 0x0002B024
			internal static EventManager.FetchResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new EventManager.FetchResponse(pointer);
			}
		}

		// Token: 0x020001A9 RID: 425
		internal class FetchAllResponse : BaseReferenceHolder
		{
			// Token: 0x06000DB9 RID: 3513 RVA: 0x0002CE44 File Offset: 0x0002B044
			internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000DBA RID: 3514 RVA: 0x0002CE50 File Offset: 0x0002B050
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return EventManager.EventManager_FetchAllResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000DBB RID: 3515 RVA: 0x0002CE60 File Offset: 0x0002B060
			internal List<NativeEvent> Data()
			{
				IntPtr[] source = PInvokeUtilities.OutParamsToArray<IntPtr>((IntPtr[] out_arg, UIntPtr out_size) => EventManager.EventManager_FetchAllResponse_GetData(base.SelfPtr(), out_arg, out_size));
				return (from ptr in source
				select new NativeEvent(ptr)).ToList<NativeEvent>();
			}

			// Token: 0x06000DBC RID: 3516 RVA: 0x0002CEA8 File Offset: 0x0002B0A8
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000DBD RID: 3517 RVA: 0x0002CEB4 File Offset: 0x0002B0B4
			protected override void CallDispose(HandleRef selfPointer)
			{
				EventManager.EventManager_FetchAllResponse_Dispose(selfPointer);
			}

			// Token: 0x06000DBE RID: 3518 RVA: 0x0002CEBC File Offset: 0x0002B0BC
			internal static EventManager.FetchAllResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new EventManager.FetchAllResponse(pointer);
			}
		}
	}
}
