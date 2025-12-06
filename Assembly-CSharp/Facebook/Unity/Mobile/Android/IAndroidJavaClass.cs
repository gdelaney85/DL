using System;

namespace Facebook.Unity.Mobile.Android
{
	// Token: 0x02000090 RID: 144
	internal interface IAndroidJavaClass
	{
		// Token: 0x060005D7 RID: 1495
		T CallStatic<T>(string methodName);

		// Token: 0x060005D8 RID: 1496
		void CallStatic(string methodName, params object[] args);
	}
}
