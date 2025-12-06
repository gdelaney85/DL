using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api
{
	// Token: 0x02000124 RID: 292
	public class Status : JavaObjWrapper, Result
	{
		// Token: 0x060009F0 RID: 2544 RVA: 0x000266E8 File Offset: 0x000248E8
		public Status(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000266F4 File Offset: 0x000248F4
		public Status(int arg_int_1, string arg_string_2, object arg_object_3)
		{
			base.CreateInstance("com/google/android/gms/common/api/Status", new object[]
			{
				arg_int_1,
				arg_string_2,
				arg_object_3
			});
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0002672C File Offset: 0x0002492C
		public Status(int arg_int_1, string arg_string_2)
		{
			base.CreateInstance("com/google/android/gms/common/api/Status", new object[]
			{
				arg_int_1,
				arg_string_2
			});
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00026760 File Offset: 0x00024960
		public Status(int arg_int_1)
		{
			base.CreateInstance("com/google/android/gms/common/api/Status", new object[]
			{
				arg_int_1
			});
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00026790 File Offset: 0x00024990
		public static object CREATOR
		{
			get
			{
				return JavaObjWrapper.GetStaticObjectField<object>("com/google/android/gms/common/api/Status", "CREATOR", "Landroid/os/Parcelable$Creator;");
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x000267A8 File Offset: 0x000249A8
		public static string NULL
		{
			get
			{
				return JavaObjWrapper.GetStaticStringField("com/google/android/gms/common/api/Status", "NULL");
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x000267BC File Offset: 0x000249BC
		public static int CONTENTS_FILE_DESCRIPTOR
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/api/Status", "CONTENTS_FILE_DESCRIPTOR");
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x000267D0 File Offset: 0x000249D0
		public static int PARCELABLE_WRITE_RETURN_VALUE
		{
			get
			{
				return JavaObjWrapper.GetStaticIntField("com/google/android/gms/common/api/Status", "PARCELABLE_WRITE_RETURN_VALUE");
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000267E4 File Offset: 0x000249E4
		public bool equals(object arg_object_1)
		{
			return base.InvokeCall<bool>("equals", "(Ljava/lang/Object;)Z", new object[]
			{
				arg_object_1
			});
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00026800 File Offset: 0x00024A00
		public string toString()
		{
			return base.InvokeCall<string>("toString", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00026818 File Offset: 0x00024A18
		public int hashCode()
		{
			return base.InvokeCall<int>("hashCode", "()I", new object[0]);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00026830 File Offset: 0x00024A30
		public bool isInterrupted()
		{
			return base.InvokeCall<bool>("isInterrupted", "()Z", new object[0]);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00026848 File Offset: 0x00024A48
		public Status getStatus()
		{
			return base.InvokeCall<Status>("getStatus", "()Lcom/google/android/gms/common/api/Status;", new object[0]);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00026860 File Offset: 0x00024A60
		public bool isCanceled()
		{
			return base.InvokeCall<bool>("isCanceled", "()Z", new object[0]);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00026878 File Offset: 0x00024A78
		public int describeContents()
		{
			return base.InvokeCall<int>("describeContents", "()I", new object[0]);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00026890 File Offset: 0x00024A90
		public object getResolution()
		{
			return base.InvokeCall<object>("getResolution", "()Landroid/app/PendingIntent;", new object[0]);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x000268A8 File Offset: 0x00024AA8
		public int getStatusCode()
		{
			return base.InvokeCall<int>("getStatusCode", "()I", new object[0]);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x000268C0 File Offset: 0x00024AC0
		public string getStatusMessage()
		{
			return base.InvokeCall<string>("getStatusMessage", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x000268D8 File Offset: 0x00024AD8
		public bool hasResolution()
		{
			return base.InvokeCall<bool>("hasResolution", "()Z", new object[0]);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000268F0 File Offset: 0x00024AF0
		public void startResolutionForResult(object arg_object_1, int arg_int_2)
		{
			base.InvokeCallVoid("startResolutionForResult", "(Landroid/app/Activity;I)V", new object[]
			{
				arg_object_1,
				arg_int_2
			});
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00026918 File Offset: 0x00024B18
		public void writeToParcel(object arg_object_1, int arg_int_2)
		{
			base.InvokeCallVoid("writeToParcel", "(Landroid/os/Parcel;I)V", new object[]
			{
				arg_object_1,
				arg_int_2
			});
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00026940 File Offset: 0x00024B40
		public bool isSuccess()
		{
			return base.InvokeCall<bool>("isSuccess", "()Z", new object[0]);
		}

		// Token: 0x040007E5 RID: 2021
		private const string CLASS_NAME = "com/google/android/gms/common/api/Status";
	}
}
