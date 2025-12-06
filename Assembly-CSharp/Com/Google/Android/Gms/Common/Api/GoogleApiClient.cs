using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api
{
	// Token: 0x0200011F RID: 287
	public class GoogleApiClient : JavaObjWrapper
	{
		// Token: 0x060009CB RID: 2507 RVA: 0x00026300 File Offset: 0x00024500
		public GoogleApiClient(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002630C File Offset: 0x0002450C
		public GoogleApiClient() : base("com.google.android.gms.common.api.GoogleApiClient")
		{
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002631C File Offset: 0x0002451C
		public object getContext()
		{
			return base.InvokeCall<object>("getContext", "()Landroid/content/Context;", new object[0]);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00026334 File Offset: 0x00024534
		public void connect()
		{
			base.InvokeCallVoid("connect", "()V", new object[0]);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002634C File Offset: 0x0002454C
		public void disconnect()
		{
			base.InvokeCallVoid("disconnect", "()V", new object[0]);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00026364 File Offset: 0x00024564
		public void dump(string arg_string_1, object arg_object_2, object arg_object_3, string[] arg_string_4)
		{
			base.InvokeCallVoid("dump", "(Ljava/lang/String;Ljava/io/FileDescriptor;Ljava/io/PrintWriter;[Ljava/lang/String;)V", new object[]
			{
				arg_string_1,
				arg_object_2,
				arg_object_3,
				arg_string_4
			});
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00026390 File Offset: 0x00024590
		public ConnectionResult blockingConnect(long arg_long_1, object arg_object_2)
		{
			return base.InvokeCall<ConnectionResult>("blockingConnect", "(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/ConnectionResult;", new object[]
			{
				arg_long_1,
				arg_object_2
			});
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000263B8 File Offset: 0x000245B8
		public ConnectionResult blockingConnect()
		{
			return base.InvokeCall<ConnectionResult>("blockingConnect", "()Lcom/google/android/gms/common/ConnectionResult;", new object[0]);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000263D0 File Offset: 0x000245D0
		public PendingResult<Status> clearDefaultAccountAndReconnect()
		{
			return base.InvokeCall<PendingResult<Status>>("clearDefaultAccountAndReconnect", "()Lcom/google/android/gms/common/api/PendingResult;", new object[0]);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x000263E8 File Offset: 0x000245E8
		public ConnectionResult getConnectionResult(object arg_object_1)
		{
			return base.InvokeCall<ConnectionResult>("getConnectionResult", "(Lcom/google/android/gms/common/api/Api;)Lcom/google/android/gms/common/ConnectionResult;", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00026404 File Offset: 0x00024604
		public int getSessionId()
		{
			return base.InvokeCall<int>("getSessionId", "()I", new object[0]);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002641C File Offset: 0x0002461C
		public bool isConnecting()
		{
			return base.InvokeCall<bool>("isConnecting", "()Z", new object[0]);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00026434 File Offset: 0x00024634
		public bool isConnectionCallbacksRegistered(object arg_object_1)
		{
			return base.InvokeCall<bool>("isConnectionCallbacksRegistered", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)Z", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00026450 File Offset: 0x00024650
		public bool isConnectionFailedListenerRegistered(object arg_object_1)
		{
			return base.InvokeCall<bool>("isConnectionFailedListenerRegistered", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)Z", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002646C File Offset: 0x0002466C
		public void reconnect()
		{
			base.InvokeCallVoid("reconnect", "()V", new object[0]);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00026484 File Offset: 0x00024684
		public void registerConnectionCallbacks(object arg_object_1)
		{
			base.InvokeCallVoid("registerConnectionCallbacks", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)V", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000264A0 File Offset: 0x000246A0
		public void registerConnectionFailedListener(object arg_object_1)
		{
			base.InvokeCallVoid("registerConnectionFailedListener", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000264BC File Offset: 0x000246BC
		public void stopAutoManage(object arg_object_1)
		{
			base.InvokeCallVoid("stopAutoManage", "(Landroid/support/v4/app/FragmentActivity;)V", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000264D8 File Offset: 0x000246D8
		public void unregisterConnectionCallbacks(object arg_object_1)
		{
			base.InvokeCallVoid("unregisterConnectionCallbacks", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)V", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000264F4 File Offset: 0x000246F4
		public void unregisterConnectionFailedListener(object arg_object_1)
		{
			base.InvokeCallVoid("unregisterConnectionFailedListener", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00026510 File Offset: 0x00024710
		public bool hasConnectedApi(object arg_object_1)
		{
			return base.InvokeCall<bool>("hasConnectedApi", "(Lcom/google/android/gms/common/api/Api;)Z", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002652C File Offset: 0x0002472C
		public object getLooper()
		{
			return base.InvokeCall<object>("getLooper", "()Landroid/os/Looper;", new object[0]);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00026544 File Offset: 0x00024744
		public bool isConnected()
		{
			return base.InvokeCall<bool>("isConnected", "()Z", new object[0]);
		}

		// Token: 0x040007E2 RID: 2018
		private const string CLASS_NAME = "com/google/android/gms/common/api/GoogleApiClient";
	}
}
