using System;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A2 RID: 1186
	public static class AndroidContext
	{
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x000B8E88 File Offset: 0x000B7088
		public static AndroidJavaObject CurrentActivity
		{
			get
			{
				if (AndroidContext._currentActivity == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					AndroidContext._currentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				}
				return AndroidContext._currentActivity;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060026D5 RID: 9941 RVA: 0x000B8EC0 File Offset: 0x000B70C0
		public static AndroidJavaObject CurrentApplication
		{
			get
			{
				if (AndroidContext._currentApplication == null)
				{
					AndroidContext._currentApplication = AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getApplication", new object[0]);
				}
				return AndroidContext._currentApplication;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x000B8EEC File Offset: 0x000B70EC
		public static AndroidJavaObject ContentResolver
		{
			get
			{
				if (AndroidContext._contentResolver == null)
				{
					AndroidContext._contentResolver = AndroidContext.CurrentActivity.Call<AndroidJavaObject>("getContentResolver", new object[0]);
				}
				return AndroidContext._contentResolver;
			}
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x000B8F18 File Offset: 0x000B7118
		public static void RunOnMainThread(AndroidJavaRunnable runnable)
		{
			AndroidContext.CurrentActivity.Call("runOnUiThread", new object[]
			{
				runnable
			});
		}

		// Token: 0x04001C23 RID: 7203
		private static AndroidJavaObject _currentActivity;

		// Token: 0x04001C24 RID: 7204
		private static AndroidJavaObject _currentApplication;

		// Token: 0x04001C25 RID: 7205
		private static AndroidJavaObject _contentResolver;
	}
}
