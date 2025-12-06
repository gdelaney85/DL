using System;
using System.Collections.Generic;

// Token: 0x02000BEC RID: 3052
public static class StringConversionExtensions
{
	// Token: 0x06005BA5 RID: 23461 RVA: 0x001A0D3C File Offset: 0x0019EF3C
	public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
	{
		TValue result;
		dictionary.TryGetValue(key, out result);
		return result;
	}

	// Token: 0x06005BA6 RID: 23462 RVA: 0x001A0D54 File Offset: 0x0019EF54
	public static int ToInt(this string str, int defaultValue = 0)
	{
		int result;
		if (int.TryParse(str, out result))
		{
			return result;
		}
		return defaultValue;
	}

	// Token: 0x06005BA7 RID: 23463 RVA: 0x001A0D74 File Offset: 0x0019EF74
	public static float ToFloat(this string str, float defaultValue = 0f)
	{
		float result;
		if (float.TryParse(str, out result))
		{
			return result;
		}
		return defaultValue;
	}

	// Token: 0x06005BA8 RID: 23464 RVA: 0x001A0D94 File Offset: 0x0019EF94
	public static bool ToBool(this string str)
	{
		bool flag;
		return bool.TryParse(str, out flag) && flag;
	}
}
