using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api
{
	// Token: 0x02000120 RID: 288
	public class PendingResult<R> : JavaObjWrapper where R : Result
	{
		// Token: 0x060009E2 RID: 2530 RVA: 0x0002655C File Offset: 0x0002475C
		public PendingResult(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00026568 File Offset: 0x00024768
		public PendingResult() : base("com.google.android.gms.common.api.PendingResult")
		{
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00026578 File Offset: 0x00024778
		public R await(long arg_long_1, object arg_object_2)
		{
			return base.InvokeCall<R>("await", "(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/api/Result;", new object[]
			{
				arg_long_1,
				arg_object_2
			});
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000265A0 File Offset: 0x000247A0
		public R await()
		{
			return base.InvokeCall<R>("await", "()Lcom/google/android/gms/common/api/Result;", new object[0]);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000265B8 File Offset: 0x000247B8
		public bool isCanceled()
		{
			return base.InvokeCall<bool>("isCanceled", "()Z", new object[0]);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x000265D0 File Offset: 0x000247D0
		public void cancel()
		{
			base.InvokeCallVoid("cancel", "()V", new object[0]);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000265E8 File Offset: 0x000247E8
		public void setResultCallback(ResultCallback<R> arg_ResultCallback_1)
		{
			base.InvokeCallVoid("setResultCallback", "(Lcom/google/android/gms/common/api/ResultCallback;)V", new object[]
			{
				arg_ResultCallback_1
			});
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00026604 File Offset: 0x00024804
		public void setResultCallback(ResultCallback<R> arg_ResultCallback_1, long arg_long_2, object arg_object_3)
		{
			base.InvokeCallVoid("setResultCallback", "(Lcom/google/android/gms/common/api/ResultCallback;JLjava/util/concurrent/TimeUnit;)V", new object[]
			{
				arg_ResultCallback_1,
				arg_long_2,
				arg_object_3
			});
		}

		// Token: 0x040007E3 RID: 2019
		private const string CLASS_NAME = "com/google/android/gms/common/api/PendingResult";
	}
}
