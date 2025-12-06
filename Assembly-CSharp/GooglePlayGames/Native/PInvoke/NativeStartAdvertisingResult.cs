using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C8 RID: 456
	internal class NativeStartAdvertisingResult : BaseReferenceHolder
	{
		// Token: 0x06000EDD RID: 3805 RVA: 0x0002F014 File Offset: 0x0002D214
		internal NativeStartAdvertisingResult(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0002F020 File Offset: 0x0002D220
		internal int GetStatus()
		{
			return NearbyConnectionTypes.StartAdvertisingResult_GetStatus(base.SelfPtr());
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0002F030 File Offset: 0x0002D230
		internal string LocalEndpointName()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_arg, UIntPtr out_size) => NearbyConnectionTypes.StartAdvertisingResult_GetLocalEndpointName(base.SelfPtr(), out_arg, out_size));
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0002F044 File Offset: 0x0002D244
		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.StartAdvertisingResult_Dispose(selfPointer);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0002F04C File Offset: 0x0002D24C
		internal AdvertisingResult AsResult()
		{
			return new AdvertisingResult((ResponseStatus)((int)Enum.ToObject(typeof(ResponseStatus), this.GetStatus())), this.LocalEndpointName());
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002F080 File Offset: 0x0002D280
		internal static NativeStartAdvertisingResult FromPointer(IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
			{
				return null;
			}
			return new NativeStartAdvertisingResult(pointer);
		}
	}
}
