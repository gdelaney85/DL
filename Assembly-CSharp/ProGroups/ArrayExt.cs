using System;
using System.Linq;

namespace ProGroups
{
	// Token: 0x020003CE RID: 974
	internal static class ArrayExt
	{
		// Token: 0x06001FAA RID: 8106 RVA: 0x00096FD4 File Offset: 0x000951D4
		public static void Add<T>(ref T[] array, T val)
		{
			T[] array2 = new T[array.Length + 1];
			Array.Copy(array, array2, array.Length);
			array2[array.Length] = val;
			array = array2;
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x00097008 File Offset: 0x00095208
		public static void AddRange<T>(ref T[] array, T[] values)
		{
			T[] array2 = new T[array.Length + values.Length];
			Array.Copy(array, array2, array.Length);
			Array.Copy(values, 0, array2, array.Length, values.Length);
			array = array2;
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00097044 File Offset: 0x00095244
		public static void Remove<T>(ref T[] array, T value)
		{
			array = (from x in array
			where !value.Equals(x)
			select x).ToArray<T>();
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x00097078 File Offset: 0x00095278
		public static void Remove<T>(ref T[] array, T[] values)
		{
			array = (from x in array
			where !values.Contains(x)
			select x).ToArray<T>();
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000970AC File Offset: 0x000952AC
		public static void RemoveAt<T>(ref T[] array, int index)
		{
			T[] array2 = new T[array.Length - 1];
			for (int i = 0; i < array.Length; i++)
			{
				if (i != index)
				{
					array2[(i <= index) ? i : (i - 1)] = array[i];
				}
			}
			array = array2;
		}
	}
}
