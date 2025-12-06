using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B9 RID: 441
	internal class NativeEvent : BaseReferenceHolder, IEvent
	{
		// Token: 0x06000E52 RID: 3666 RVA: 0x0002E238 File Offset: 0x0002C438
		internal NativeEvent(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0002E244 File Offset: 0x0002C444
		public string Id
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Event.Event_Id(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0002E258 File Offset: 0x0002C458
		public string Name
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Event.Event_Name(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x0002E26C File Offset: 0x0002C46C
		public string Description
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Event.Event_Description(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0002E280 File Offset: 0x0002C480
		public string ImageUrl
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Event.Event_ImageUrl(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0002E294 File Offset: 0x0002C494
		public ulong CurrentCount
		{
			get
			{
				return Event.Event_Count(base.SelfPtr());
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0002E2A4 File Offset: 0x0002C4A4
		public EventVisibility Visibility
		{
			get
			{
				Types.EventVisibility eventVisibility = Event.Event_Visibility(base.SelfPtr());
				Types.EventVisibility eventVisibility2 = eventVisibility;
				if (eventVisibility2 == Types.EventVisibility.HIDDEN)
				{
					return EventVisibility.Hidden;
				}
				if (eventVisibility2 != Types.EventVisibility.REVEALED)
				{
					throw new InvalidOperationException("Unknown visibility: " + eventVisibility);
				}
				return EventVisibility.Revealed;
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0002E2EC File Offset: 0x0002C4EC
		protected override void CallDispose(HandleRef selfPointer)
		{
			Event.Event_Dispose(selfPointer);
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0002E2F4 File Offset: 0x0002C4F4
		public override string ToString()
		{
			if (base.IsDisposed())
			{
				return "[NativeEvent: DELETED]";
			}
			return string.Format("[NativeEvent: Id={0}, Name={1}, Description={2}, ImageUrl={3}, CurrentCount={4}, Visibility={5}]", new object[]
			{
				this.Id,
				this.Name,
				this.Description,
				this.ImageUrl,
				this.CurrentCount,
				this.Visibility
			});
		}
	}
}
