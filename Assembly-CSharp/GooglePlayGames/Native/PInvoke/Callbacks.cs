using System;
using System.Collections;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001A5 RID: 421
	internal static class Callbacks
	{
		// Token: 0x06000D9F RID: 3487 RVA: 0x0002C908 File Offset: 0x0002AB08
		internal static IntPtr ToIntPtr<T>(Action<T> callback, Func<IntPtr, T> conversionFunction) where T : BaseReferenceHolder
		{
			Action<IntPtr> callback2 = delegate(IntPtr result)
			{
				using (T t = conversionFunction(result))
				{
					if (callback != null)
					{
						callback(t);
					}
				}
			};
			return Callbacks.ToIntPtr(callback2);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0002C93C File Offset: 0x0002AB3C
		internal static IntPtr ToIntPtr<T, P>(Action<T, P> callback, Func<IntPtr, P> conversionFunction) where P : BaseReferenceHolder
		{
			Action<T, IntPtr> callback2 = delegate(T param1, IntPtr param2)
			{
				using (P p = conversionFunction(param2))
				{
					if (callback != null)
					{
						callback(param1, p);
					}
				}
			};
			return Callbacks.ToIntPtr(callback2);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0002C970 File Offset: 0x0002AB70
		internal static IntPtr ToIntPtr(Delegate callback)
		{
			if (callback == null)
			{
				return IntPtr.Zero;
			}
			GCHandle value = GCHandle.Alloc(callback);
			return GCHandle.ToIntPtr(value);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0002C998 File Offset: 0x0002AB98
		internal static T IntPtrToTempCallback<T>(IntPtr handle) where T : class
		{
			return Callbacks.IntPtrToCallback<T>(handle, true);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0002C9A4 File Offset: 0x0002ABA4
		private static T IntPtrToCallback<T>(IntPtr handle, bool unpinHandle) where T : class
		{
			if (PInvokeUtilities.IsNull(handle))
			{
				return (T)((object)null);
			}
			GCHandle gchandle = GCHandle.FromIntPtr(handle);
			T result;
			try
			{
				result = (T)((object)gchandle.Target);
			}
			catch (InvalidCastException ex)
			{
				Logger.e(string.Concat(new object[]
				{
					"GC Handle pointed to unexpected type: ",
					gchandle.Target.ToString(),
					". Expected ",
					typeof(T)
				}));
				throw ex;
			}
			finally
			{
				if (unpinHandle)
				{
					gchandle.Free();
				}
			}
			return result;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0002CA68 File Offset: 0x0002AC68
		internal static T IntPtrToPermanentCallback<T>(IntPtr handle) where T : class
		{
			return Callbacks.IntPtrToCallback<T>(handle, false);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0002CA74 File Offset: 0x0002AC74
		[MonoPInvokeCallback(typeof(Callbacks.ShowUICallbackInternal))]
		internal static void InternalShowUICallback(CommonErrorStatus.UIStatus status, IntPtr data)
		{
			Logger.d("Showing UI Internal callback: " + status);
			Action<CommonErrorStatus.UIStatus> action = Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.UIStatus>>(data);
			try
			{
				action(status);
			}
			catch (Exception arg)
			{
				Logger.e("Error encountered executing InternalShowAllUICallback. Smothering to avoid passing exception into Native: " + arg);
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0002CADC File Offset: 0x0002ACDC
		internal static void PerformInternalCallback(string callbackName, Callbacks.Type callbackType, IntPtr response, IntPtr userData)
		{
			Logger.d("Entering internal callback for " + callbackName);
			Action<IntPtr> action = (callbackType != Callbacks.Type.Permanent) ? Callbacks.IntPtrToTempCallback<Action<IntPtr>>(userData) : Callbacks.IntPtrToPermanentCallback<Action<IntPtr>>(userData);
			if (action == null)
			{
				return;
			}
			try
			{
				action(response);
			}
			catch (Exception ex)
			{
				Logger.e(string.Concat(new object[]
				{
					"Error encountered executing ",
					callbackName,
					". Smothering to avoid passing exception into Native: ",
					ex
				}));
			}
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0002CB70 File Offset: 0x0002AD70
		internal static void PerformInternalCallback<T>(string callbackName, Callbacks.Type callbackType, T param1, IntPtr param2, IntPtr userData)
		{
			Logger.d("Entering internal callback for " + callbackName);
			Action<T, IntPtr> action = null;
			try
			{
				action = ((callbackType != Callbacks.Type.Permanent) ? Callbacks.IntPtrToTempCallback<Action<T, IntPtr>>(userData) : Callbacks.IntPtrToPermanentCallback<Action<T, IntPtr>>(userData));
			}
			catch (Exception ex)
			{
				Logger.e(string.Concat(new object[]
				{
					"Error encountered converting ",
					callbackName,
					". Smothering to avoid passing exception into Native: ",
					ex
				}));
				return;
			}
			Logger.d("Internal Callback converted to action");
			if (action == null)
			{
				return;
			}
			try
			{
				action(param1, param2);
			}
			catch (Exception ex2)
			{
				Logger.e(string.Concat(new object[]
				{
					"Error encountered executing ",
					callbackName,
					". Smothering to avoid passing exception into Native: ",
					ex2
				}));
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0002CC64 File Offset: 0x0002AE64
		internal static Action<T> AsOnGameThreadCallback<T>(Action<T> toInvokeOnGameThread)
		{
			return delegate(T result)
			{
				if (toInvokeOnGameThread == null)
				{
					return;
				}
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toInvokeOnGameThread(result);
				});
			};
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0002CC8C File Offset: 0x0002AE8C
		internal static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(Action<T1, T2> toInvokeOnGameThread)
		{
			return delegate(T1 result1, T2 result2)
			{
				if (toInvokeOnGameThread == null)
				{
					return;
				}
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					toInvokeOnGameThread(result1, result2);
				});
			};
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0002CCB4 File Offset: 0x0002AEB4
		internal static void AsCoroutine(IEnumerator routine)
		{
			PlayGamesHelperObject.RunCoroutine(routine);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0002CCBC File Offset: 0x0002AEBC
		internal static byte[] IntPtrAndSizeToByteArray(IntPtr data, UIntPtr dataLength)
		{
			if (dataLength.ToUInt64() == 0UL)
			{
				return null;
			}
			byte[] array = new byte[dataLength.ToUInt32()];
			Marshal.Copy(data, array, 0, (int)dataLength.ToUInt32());
			return array;
		}

		// Token: 0x04000935 RID: 2357
		internal static readonly Action<CommonErrorStatus.UIStatus> NoopUICallback = delegate(CommonErrorStatus.UIStatus status)
		{
			Logger.d("Received UI callback: " + status);
		};

		// Token: 0x020001A6 RID: 422
		internal enum Type
		{
			// Token: 0x04000938 RID: 2360
			Permanent,
			// Token: 0x04000939 RID: 2361
			Temporary
		}

		// Token: 0x02000E1A RID: 3610
		// (Invoke) Token: 0x06006E26 RID: 28198
		internal delegate void ShowUICallbackInternal(CommonErrorStatus.UIStatus status, IntPtr data);
	}
}
