using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common
{
	// Token: 0x02000125 RID: 293
	public class ConnectionResult : JavaObjWrapper
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x00026958 File Offset: 0x00024B58
		public ConnectionResult(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00026964 File Offset: 0x00024B64
		public ConnectionResult(int arg_int_1, object arg_object_2, string arg_string_3)
		{
			base.CreateInstance("com/google/android/gms/common/ConnectionResult", new object[]
			{
				arg_int_1,
				arg_object_2,
				arg_string_3
			});
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0002699C File Offset: 0x00024B9C
		public ConnectionResult(int arg_int_1, object arg_object_2)
		{
			base.CreateInstance("com/google/android/gms/common/ConnectionResult", new object[]
			{
				arg_int_1,
				arg_object_2
			});
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000269D0 File Offset: 0x00024BD0
		public ConnectionResult(int arg_int_1)
		{
			base.CreateInstance("com/google/android/gms/common/ConnectionResult", new object[]
			{
				arg_int_1
			});
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00026A00 File Offset: 0x00024C00
		public static int SUCCESS
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SUCCESS");
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x00026A14 File Offset: 0x00024C14
		public static int SERVICE_MISSING
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_MISSING");
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00026A28 File Offset: 0x00024C28
		public static int SERVICE_VERSION_UPDATE_REQUIRED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_VERSION_UPDATE_REQUIRED");
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00026A3C File Offset: 0x00024C3C
		public static int SERVICE_DISABLED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_DISABLED");
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00026A50 File Offset: 0x00024C50
		public static int SIGN_IN_REQUIRED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SIGN_IN_REQUIRED");
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00026A64 File Offset: 0x00024C64
		public static int INVALID_ACCOUNT
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "INVALID_ACCOUNT");
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00026A78 File Offset: 0x00024C78
		public static int RESOLUTION_REQUIRED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "RESOLUTION_REQUIRED");
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00026A8C File Offset: 0x00024C8C
		public static int NETWORK_ERROR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "NETWORK_ERROR");
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00026AA0 File Offset: 0x00024CA0
		public static int INTERNAL_ERROR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "INTERNAL_ERROR");
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00026AB4 File Offset: 0x00024CB4
		public static int SERVICE_INVALID
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_INVALID");
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00026AC8 File Offset: 0x00024CC8
		public static int DEVELOPER_ERROR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "DEVELOPER_ERROR");
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00026ADC File Offset: 0x00024CDC
		public static int LICENSE_CHECK_FAILED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "LICENSE_CHECK_FAILED");
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00026AF0 File Offset: 0x00024CF0
		public static int CANCELED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "CANCELED");
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00026B04 File Offset: 0x00024D04
		public static int TIMEOUT
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "TIMEOUT");
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x00026B18 File Offset: 0x00024D18
		public static int INTERRUPTED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "INTERRUPTED");
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00026B2C File Offset: 0x00024D2C
		public static int API_UNAVAILABLE
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "API_UNAVAILABLE");
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x00026B40 File Offset: 0x00024D40
		public static int SIGN_IN_FAILED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SIGN_IN_FAILED");
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00026B54 File Offset: 0x00024D54
		public static int SERVICE_UPDATING
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_UPDATING");
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00026B68 File Offset: 0x00024D68
		public static int SERVICE_MISSING_PERMISSION
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "SERVICE_MISSING_PERMISSION");
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00026B7C File Offset: 0x00024D7C
		public static int DRIVE_EXTERNAL_STORAGE_REQUIRED
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "DRIVE_EXTERNAL_STORAGE_REQUIRED");
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00026B90 File Offset: 0x00024D90
		public static object CREATOR
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/common/ConnectionResult", "CREATOR", "Landroid/os/Parcelable$Creator;");
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00026BA8 File Offset: 0x00024DA8
		public static string NULL
		{
			get
			{
				return JavaObjWrapper.GetStaticStringField("com/google/android/gms/common/ConnectionResult", "NULL");
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00026BBC File Offset: 0x00024DBC
		public static int CONTENTS_FILE_DESCRIPTOR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "CONTENTS_FILE_DESCRIPTOR");
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00026BD0 File Offset: 0x00024DD0
		public static int PARCELABLE_WRITE_RETURN_VALUE
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/ConnectionResult", "PARCELABLE_WRITE_RETURN_VALUE");
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00026BE4 File Offset: 0x00024DE4
		public bool equals(object arg_object_1)
		{
			return base.InvokeCall<bool>("equals", "(Ljava/lang/Object;)Z", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00026C00 File Offset: 0x00024E00
		public string toString()
		{
			return base.InvokeCall<string>("toString", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00026C18 File Offset: 0x00024E18
		public int hashCode()
		{
			return base.InvokeCall<int>("hashCode", "()I", new object[0]);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00026C30 File Offset: 0x00024E30
		public int describeContents()
		{
			return base.InvokeCall<int>("describeContents", "()I", new object[0]);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00026C48 File Offset: 0x00024E48
		public object getResolution()
		{
			return base.InvokeCall<object>("getResolution", "()Landroid/app/PendingIntent;", new object[0]);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00026C60 File Offset: 0x00024E60
		public bool hasResolution()
		{
			return base.InvokeCall<bool>("hasResolution", "()Z", new object[0]);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00026C78 File Offset: 0x00024E78
		public void startResolutionForResult(object arg_object_1, int arg_int_2)
		{
			base.InvokeCallVoid("startResolutionForResult", "(Landroid/app/Activity;I)V", new object[]
			{
				arg_object_1,
				arg_int_2
			});
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00026CA0 File Offset: 0x00024EA0
		public void writeToParcel(object arg_object_1, int arg_int_2)
		{
			base.InvokeCallVoid("writeToParcel", "(Landroid/os/Parcel;I)V", new object[]
			{
				arg_object_1,
				arg_int_2
			});
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00026CC8 File Offset: 0x00024EC8
		public int getErrorCode()
		{
			return base.InvokeCall<int>("getErrorCode", "()I", new object[0]);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00026CE0 File Offset: 0x00024EE0
		public string getErrorMessage()
		{
			return base.InvokeCall<string>("getErrorMessage", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00026CF8 File Offset: 0x00024EF8
		public bool isSuccess()
		{
			return base.InvokeCall<bool>("isSuccess", "()Z", new object[0]);
		}

		// Token: 0x040007E6 RID: 2022
		private const string CLASS_NAME = "com/google/android/gms/common/ConnectionResult";
	}
}
