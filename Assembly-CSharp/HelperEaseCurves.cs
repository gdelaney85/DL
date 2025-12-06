using System;
using UnityEngine;

// Token: 0x02000BA9 RID: 2985
public class HelperEaseCurves : MonoBehaviour
{
	// Token: 0x06005990 RID: 22928 RVA: 0x001979E4 File Offset: 0x00195BE4
	public static float GetLerpEaseOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return Mathf.Sin(num * 3.1415927f * 0.5f);
	}

	// Token: 0x06005991 RID: 22929 RVA: 0x00197A08 File Offset: 0x00195C08
	public static float GetLerpEaseOut(float perc)
	{
		return Mathf.Sin(perc * 3.1415927f * 0.5f);
	}

	// Token: 0x06005992 RID: 22930 RVA: 0x00197A1C File Offset: 0x00195C1C
	public static float NormalizeValue(float value, float min, float max)
	{
		return (value - min) / (max - min);
	}

	// Token: 0x06005993 RID: 22931 RVA: 0x00197A28 File Offset: 0x00195C28
	public static Vector3 GetLerpEaseInOutElastic(Vector3 startPosition, Vector3 endPosition, float time, float maxTime)
	{
		float num = time / maxTime;
		if (num <= 0.2f)
		{
			return startPosition;
		}
		if (num >= 0.8f)
		{
			return endPosition;
		}
		if (num >= 0.2f && num <= 0.3f)
		{
			num = HelperEaseCurves.NormalizeValue(num, 0.2f, 0.3f);
			return Vector3.Lerp(startPosition, startPosition + 0.15f * Vector3.up, HelperEaseCurves.GetLerpEaseOut(num));
		}
		if (num >= 0.3f && num <= 0.4f)
		{
			num = HelperEaseCurves.NormalizeValue(num, 0.3f, 0.4f);
			return Vector3.Lerp(startPosition + 0.15f * Vector3.up, startPosition - 0.45000002f * Vector3.up, HelperEaseCurves.GetLerpEaseInOut(num));
		}
		if (num >= 0.4f && num <= 0.6f)
		{
			num = HelperEaseCurves.NormalizeValue(num, 0.4f, 0.6f);
			return Vector3.Lerp(startPosition - 0.45000002f * Vector3.up, endPosition + 0.45000002f * Vector3.up, num);
		}
		if (num >= 0.6f && num <= 0.7f)
		{
			num = HelperEaseCurves.NormalizeValue(num, 0.6f, 0.7f);
			return Vector3.Lerp(endPosition + 0.45000002f * Vector3.up, endPosition - 0.15f * Vector3.up, HelperEaseCurves.GetLerpEaseInOut(num));
		}
		if (num >= 0.7f && num <= 0.8f)
		{
			num = HelperEaseCurves.NormalizeValue(num, 0.6f, 0.7f);
			return Vector3.Lerp(endPosition - 0.15f * Vector3.up, endPosition, HelperEaseCurves.GetLerpEaseOut(num));
		}
		return endPosition;
	}

	// Token: 0x06005994 RID: 22932 RVA: 0x00197BF8 File Offset: 0x00195DF8
	public static float GetLerpLinear(float time, float maxTime)
	{
		return time / maxTime;
	}

	// Token: 0x06005995 RID: 22933 RVA: 0x00197C00 File Offset: 0x00195E00
	public static float GetLerpEaseIn(float time, float maxTime)
	{
		float num = time / maxTime;
		return 1f - Mathf.Cos(num * 3.1415927f * 0.5f);
	}

	// Token: 0x06005996 RID: 22934 RVA: 0x00197C2C File Offset: 0x00195E2C
	public static float GetLerpEaseIn(float perc)
	{
		return 1f - Mathf.Cos(perc * 3.1415927f * 0.5f);
	}

	// Token: 0x06005997 RID: 22935 RVA: 0x00197C48 File Offset: 0x00195E48
	public static float GetLerpExponential(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num;
	}

	// Token: 0x06005998 RID: 22936 RVA: 0x00197C5C File Offset: 0x00195E5C
	public static float GetLerpExponential(float perc)
	{
		return perc * perc;
	}

	// Token: 0x06005999 RID: 22937 RVA: 0x00197C64 File Offset: 0x00195E64
	public static float GetLerpEaseInOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num * (3f - 2f * num);
	}

	// Token: 0x0600599A RID: 22938 RVA: 0x00197C88 File Offset: 0x00195E88
	public static float GetLerpEaseInOut(float perc)
	{
		return perc * perc * (3f - 2f * perc);
	}

	// Token: 0x0600599B RID: 22939 RVA: 0x00197CA8 File Offset: 0x00195EA8
	public static float GetLerpSmootherInOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num * num * (num * (6f * num - 15f) + 10f);
	}

	// Token: 0x04004AF4 RID: 19188
	private const float kFirtsCurve = 0.1f;

	// Token: 0x04004AF5 RID: 19189
	private const float kSecondCurve = 0.3f;

	// Token: 0x04004AF6 RID: 19190
	private const float kOffsetElastic = 1.5f;
}
