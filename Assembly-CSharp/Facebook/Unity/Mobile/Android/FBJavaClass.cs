using System;
using UnityEngine;

namespace Facebook.Unity.Mobile.Android
{
	// Token: 0x0200008F RID: 143
	internal class FBJavaClass : IAndroidJavaClass
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		public T CallStatic<T>(string methodName)
		{
			return this.facebookJavaClass.CallStatic<T>(methodName, new object[0]);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001E9E0 File Offset: 0x0001CBE0
		public void CallStatic(string methodName, params object[] args)
		{
			this.facebookJavaClass.CallStatic(methodName, args);
		}

		// Token: 0x040005E9 RID: 1513
		private const string FacebookJavaClassName = "com.facebook.unity.FB";

		// Token: 0x040005EA RID: 1514
		private AndroidJavaClass facebookJavaClass = new AndroidJavaClass("com.facebook.unity.FB");
	}
}
