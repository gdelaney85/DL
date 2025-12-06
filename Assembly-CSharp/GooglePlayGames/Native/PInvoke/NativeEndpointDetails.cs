using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B7 RID: 439
	internal class NativeEndpointDetails : BaseReferenceHolder
	{
		// Token: 0x06000E40 RID: 3648 RVA: 0x0002E06C File Offset: 0x0002C26C
		internal NativeEndpointDetails(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0002E078 File Offset: 0x0002C278
		internal string EndpointId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetEndpointId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0002E08C File Offset: 0x0002C28C
		internal string DeviceId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetDeviceId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0002E0A0 File Offset: 0x0002C2A0
		internal string Name()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetName(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0002E0B4 File Offset: 0x0002C2B4
		internal string ServiceId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetServiceId(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0002E0C8 File Offset: 0x0002C2C8
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.EndpointDetails_Dispose(selfPointer);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0002E0D0 File Offset: 0x0002C2D0
		internal EndpointDetails ToDetails()
		{
			return new EndpointDetails(this.EndpointId(), this.DeviceId(), this.Name(), this.ServiceId());
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0002E0FC File Offset: 0x0002C2FC
		internal static NativeEndpointDetails FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeEndpointDetails(pointer);
		}
	}
}
