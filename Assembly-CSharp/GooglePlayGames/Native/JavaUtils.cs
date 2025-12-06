using System;
using System.Reflection;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Native
{
	// Token: 0x02000186 RID: 390
	internal static class JavaUtils
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x00027390 File Offset: 0x00025590
		internal static AndroidJavaObject JavaObjectFromPointer(IntPtr jobject)
		{
			if (jobject == IntPtr.Zero)
			{
				return null;
			}
			return (AndroidJavaObject)JavaUtils.IntPtrConstructor.Invoke(new object[]
			{
				jobject
			});
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x000273D0 File Offset: 0x000255D0
		internal static AndroidJavaObject NullSafeCall(this AndroidJavaObject target, string methodName, params object[] args)
		{
			AndroidJavaObject result;
			try
			{
				result = target.Call<AndroidJavaObject>(methodName, args);
			}
			catch (Exception ex)
			{
				if (ex.Message.Contains("null"))
				{
					result = null;
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w("CallObjectMethod exception: " + ex);
					result = null;
				}
			}
			return result;
		}

		// Token: 0x040008D2 RID: 2258
		private static ConstructorInfo IntPtrConstructor = typeof(AndroidJavaObject).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
		{
			typeof(IntPtr)
		}, null);
	}
}
