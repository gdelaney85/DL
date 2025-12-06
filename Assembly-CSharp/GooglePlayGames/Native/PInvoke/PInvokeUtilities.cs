using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001CC RID: 460
	internal static class PInvokeUtilities
	{
		// Token: 0x06000F1F RID: 3871 RVA: 0x0002FA18 File Offset: 0x0002DC18
		internal static HandleRef CheckNonNull(HandleRef reference)
		{
			if (PInvokeUtilities.IsNull(reference))
			{
				throw new InvalidOperationException();
			}
			return reference;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0002FA2C File Offset: 0x0002DC2C
		internal static bool IsNull(HandleRef reference)
		{
			return PInvokeUtilities.IsNull(HandleRef.ToIntPtr(reference));
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0002FA3C File Offset: 0x0002DC3C
		internal static bool IsNull(IntPtr pointer)
		{
			return pointer.Equals(IntPtr.Zero);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0002FA50 File Offset: 0x0002DC50
		internal static DateTime FromMillisSinceUnixEpoch(long millisSinceEpoch)
		{
			return PInvokeUtilities.UnixEpoch.Add(TimeSpan.FromMilliseconds((double)millisSinceEpoch));
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0002FA74 File Offset: 0x0002DC74
		internal static string OutParamsToString(PInvokeUtilities.OutStringMethod outStringMethod)
		{
			UIntPtr out_size = outStringMethod(null, UIntPtr.Zero);
			if (out_size.Equals(UIntPtr.Zero))
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder((int)out_size.ToUInt32());
			outStringMethod(stringBuilder, out_size);
			return stringBuilder.ToString();
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0002FAC4 File Offset: 0x0002DCC4
		internal static T[] OutParamsToArray<T>(PInvokeUtilities.OutMethod<T> outMethod)
		{
			UIntPtr out_size = outMethod(null, UIntPtr.Zero);
			if (out_size.Equals(UIntPtr.Zero))
			{
				return new T[0];
			}
			T[] array = new T[out_size.ToUInt64()];
			outMethod(array, out_size);
			return array;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0002FB14 File Offset: 0x0002DD14
		internal static IEnumerable<T> ToEnumerable<T>(UIntPtr size, Func<UIntPtr, T> getElement)
		{
			for (ulong i = 0UL; i < size.ToUInt64(); i += 1UL)
			{
				yield return getElement(new UIntPtr(i));
			}
			yield break;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0002FB4C File Offset: 0x0002DD4C
		internal static IEnumerator<T> ToEnumerator<T>(UIntPtr size, Func<UIntPtr, T> getElement)
		{
			return PInvokeUtilities.ToEnumerable<T>(size, getElement).GetEnumerator();
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0002FB5C File Offset: 0x0002DD5C
		internal static UIntPtr ArrayToSizeT<T>(T[] array)
		{
			if (array == null)
			{
				return UIntPtr.Zero;
			}
			return new UIntPtr((ulong)((long)array.Length));
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0002FB74 File Offset: 0x0002DD74
		internal static long ToMilliseconds(TimeSpan span)
		{
			double totalMilliseconds = span.TotalMilliseconds;
			if (totalMilliseconds > 9.223372036854776E+18)
			{
				return long.MaxValue;
			}
			if (totalMilliseconds < -9.223372036854776E+18)
			{
				return long.MinValue;
			}
			return Convert.ToInt64(totalMilliseconds);
		}

		// Token: 0x04000944 RID: 2372
		private static readonly DateTime UnixEpoch = DateTime.SpecifyKind(new DateTime(1970, 1, 1), DateTimeKind.Utc);

		// Token: 0x02000E1E RID: 3614
		// (Invoke) Token: 0x06006E36 RID: 28214
		internal delegate UIntPtr OutStringMethod(StringBuilder out_string, UIntPtr out_size);

		// Token: 0x02000E1F RID: 3615
		// (Invoke) Token: 0x06006E3A RID: 28218
		internal delegate UIntPtr OutMethod<T>([In] [Out] T[] out_bytes, UIntPtr out_size);
	}
}
