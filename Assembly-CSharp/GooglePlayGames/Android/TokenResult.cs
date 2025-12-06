using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace GooglePlayGames.Android
{
	// Token: 0x0200011B RID: 283
	internal class TokenResult : JavaObjWrapper, Result
	{
		// Token: 0x060009B3 RID: 2483 RVA: 0x00025A3C File Offset: 0x00023C3C
		public TokenResult(IntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00025A48 File Offset: 0x00023C48
		public Status getStatus()
		{
			IntPtr ptr = base.InvokeCall<IntPtr>("getStatus", "()Lcom/google/android/gms/common/api/Status;", new object[0]);
			return new Status(ptr);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00025A74 File Offset: 0x00023C74
		public string getAccessToken()
		{
			return base.InvokeCall<string>("getAccessToken", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00025A8C File Offset: 0x00023C8C
		public string getEmail()
		{
			return base.InvokeCall<string>("getEmail", "()Ljava/lang/String;", new object[0]);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00025AA4 File Offset: 0x00023CA4
		public string getIdToken()
		{
			return base.InvokeCall<string>("getIdToken", "()Ljava/lang/String;", new object[0]);
		}
	}
}
