using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Google.Developers;
using UnityEngine;

namespace Com.Google.Android.Gms.Common.Api
{
	// Token: 0x02000123 RID: 291
	public abstract class ResultCallbackProxy<R> : JavaInterfaceProxy, ResultCallback<R> where R : Result
	{
		// Token: 0x060009EC RID: 2540 RVA: 0x00026630 File Offset: 0x00024830
		public ResultCallbackProxy() : base("com/google/android/gms/common/api/ResultCallback")
		{
		}

		// Token: 0x060009ED RID: 2541
		public abstract void OnResult(R arg_Result_1);

		// Token: 0x060009EE RID: 2542 RVA: 0x00026640 File Offset: 0x00024840
		public void onResult(R arg_Result_1)
		{
			this.OnResult(arg_Result_1);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002664C File Offset: 0x0002484C
		public void onResult(AndroidJavaObject arg_Result_1)
		{
			IntPtr rawObject = arg_Result_1.GetRawObject();
			ConstructorInfo constructor = typeof(R).GetConstructor(new Type[]
			{
				rawObject.GetType()
			});
			R r;
			if (constructor != null)
			{
				r = (R)((object)constructor.Invoke(new object[]
				{
					rawObject
				}));
			}
			else
			{
				ConstructorInfo constructor2 = typeof(R).GetConstructor(new Type[0]);
				r = (R)((object)constructor2.Invoke(new object[0]));
				Marshal.PtrToStructure(rawObject, r);
			}
			this.OnResult(r);
		}

		// Token: 0x040007E4 RID: 2020
		private const string CLASS_NAME = "com/google/android/gms/common/api/ResultCallback";
	}
}
