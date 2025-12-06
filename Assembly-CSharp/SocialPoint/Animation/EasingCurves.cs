using System;
using UnityEngine;

namespace SocialPoint.Animation
{
	// Token: 0x02000439 RID: 1081
	public static class EasingCurves
	{
		// Token: 0x060023B9 RID: 9145 RVA: 0x000ABD0C File Offset: 0x000A9F0C
		public static float applyEasingCurve(float start, float end, float value, EasingCurves.EaseType easeType)
		{
			switch (easeType)
			{
			case EasingCurves.EaseType.easeInQuad:
				return EasingCurves.easeInQuad(start, end, value);
			case EasingCurves.EaseType.easeOutQuad:
				return EasingCurves.easeOutQuad(start, end, value);
			case EasingCurves.EaseType.easeInOutQuad:
				return EasingCurves.easeInOutQuad(start, end, value);
			case EasingCurves.EaseType.easeInCubic:
				return EasingCurves.easeInCubic(start, end, value);
			case EasingCurves.EaseType.easeOutCubic:
				return EasingCurves.easeOutCubic(start, end, value);
			case EasingCurves.EaseType.easeInOutCubic:
				return EasingCurves.easeInOutCubic(start, end, value);
			case EasingCurves.EaseType.easeInQuart:
				return EasingCurves.easeInQuart(start, end, value);
			case EasingCurves.EaseType.easeOutQuart:
				return EasingCurves.easeOutQuart(start, end, value);
			case EasingCurves.EaseType.easeInOutQuart:
				return EasingCurves.easeInOutQuart(start, end, value);
			case EasingCurves.EaseType.easeInQuint:
				return EasingCurves.easeInQuint(start, end, value);
			case EasingCurves.EaseType.easeOutQuint:
				return EasingCurves.easeOutQuint(start, end, value);
			case EasingCurves.EaseType.easeInOutQuint:
				return EasingCurves.easeInOutQuint(start, end, value);
			case EasingCurves.EaseType.easeInSine:
				return EasingCurves.easeInSine(start, end, value);
			case EasingCurves.EaseType.easeOutSine:
				return EasingCurves.easeOutSine(start, end, value);
			case EasingCurves.EaseType.easeInOutSine:
				return EasingCurves.easeInOutSine(start, end, value);
			case EasingCurves.EaseType.easeInExpo:
				return EasingCurves.easeInExpo(start, end, value);
			case EasingCurves.EaseType.easeOutExpo:
				return EasingCurves.easeOutExpo(start, end, value);
			case EasingCurves.EaseType.easeInOutExpo:
				return EasingCurves.easeInOutExpo(start, end, value);
			case EasingCurves.EaseType.easeInCirc:
				return EasingCurves.easeInCirc(start, end, value);
			case EasingCurves.EaseType.easeOutCirc:
				return EasingCurves.easeOutCirc(start, end, value);
			case EasingCurves.EaseType.easeInOutCirc:
				return EasingCurves.easeInOutCirc(start, end, value);
			case EasingCurves.EaseType.linear:
				return EasingCurves.linear(start, end, value);
			case EasingCurves.EaseType.spring:
				return EasingCurves.spring(start, end, value);
			case EasingCurves.EaseType.easeInBounce:
				return EasingCurves.easeInBounce(start, end, value);
			case EasingCurves.EaseType.easeOutBounce:
				return EasingCurves.easeOutBounce(start, end, value);
			case EasingCurves.EaseType.easeInOutBounce:
				return EasingCurves.easeInOutBounce(start, end, value);
			case EasingCurves.EaseType.easeInBack:
				return EasingCurves.easeInBack(start, end, value);
			case EasingCurves.EaseType.easeOutBack:
				return EasingCurves.easeOutBack(start, end, value);
			case EasingCurves.EaseType.easeInOutBack:
				return EasingCurves.easeInOutBack(start, end, value);
			case EasingCurves.EaseType.easeInElastic:
				return EasingCurves.easeInElastic(start, end, value);
			case EasingCurves.EaseType.easeOutElastic:
				return EasingCurves.easeOutElastic(start, end, value);
			case EasingCurves.EaseType.easeInOutElastic:
				return EasingCurves.easeInOutElastic(start, end, value);
			default:
				return EasingCurves.linear(start, end, value);
			}
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000ABED0 File Offset: 0x000AA0D0
		public static float linear(float start, float end, float value)
		{
			return Mathf.Lerp(start, end, value);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000ABEDC File Offset: 0x000AA0DC
		public static float clerp(float start, float end, float value)
		{
			float num = 0f;
			float num2 = 360f;
			float num3 = Mathf.Abs((num2 - num) * 0.5f);
			float result;
			if (end - start < -num3)
			{
				float num4 = (num2 - start + end) * value;
				result = start + num4;
			}
			else if (end - start > num3)
			{
				float num4 = -(num2 - end + start) * value;
				result = start + num4;
			}
			else
			{
				result = start + (end - start) * value;
			}
			return result;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000ABF54 File Offset: 0x000AA154
		public static float spring(float start, float end, float value)
		{
			value = Mathf.Clamp01(value);
			value = (Mathf.Sin(value * 3.1415927f * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
			return start + (end - start) * value;
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000ABFB8 File Offset: 0x000AA1B8
		public static float easeInQuad(float start, float end, float value)
		{
			end -= start;
			return end * value * value + start;
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000ABFC8 File Offset: 0x000AA1C8
		public static float easeOutQuad(float start, float end, float value)
		{
			end -= start;
			return -end * value * (value - 2f) + start;
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000ABFE0 File Offset: 0x000AA1E0
		public static float easeInOutQuad(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value + start;
			}
			value -= 1f;
			return -end * 0.5f * (value * (value - 2f) - 1f) + start;
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000AC038 File Offset: 0x000AA238
		public static float easeInCubic(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value + start;
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000AC048 File Offset: 0x000AA248
		public static float easeOutCubic(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value + 1f) + start;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000AC068 File Offset: 0x000AA268
		public static float easeInOutCubic(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value + start;
			}
			value -= 2f;
			return end * 0.5f * (value * value * value + 2f) + start;
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000AC0BC File Offset: 0x000AA2BC
		public static float easeInQuart(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value + start;
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000AC0D0 File Offset: 0x000AA2D0
		public static float easeOutQuart(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return -end * (value * value * value * value - 1f) + start;
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000AC100 File Offset: 0x000AA300
		public static float easeInOutQuart(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value * value + start;
			}
			value -= 2f;
			return -end * 0.5f * (value * value * value * value - 2f) + start;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x000AC15C File Offset: 0x000AA35C
		public static float easeInQuint(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value * value + start;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x000AC170 File Offset: 0x000AA370
		public static float easeOutQuint(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value * value * value + 1f) + start;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000AC194 File Offset: 0x000AA394
		public static float easeInOutQuint(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value * value * value + start;
			}
			value -= 2f;
			return end * 0.5f * (value * value * value * value * value + 2f) + start;
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000AC1F0 File Offset: 0x000AA3F0
		public static float easeInSine(float start, float end, float value)
		{
			end -= start;
			return -end * Mathf.Cos(value * 1.5707964f) + end + start;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000AC20C File Offset: 0x000AA40C
		public static float easeOutSine(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Sin(value * 1.5707964f) + start;
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000AC224 File Offset: 0x000AA424
		public static float easeInOutSine(float start, float end, float value)
		{
			end -= start;
			return -end * 0.5f * (Mathf.Cos(3.1415927f * value) - 1f) + start;
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000AC254 File Offset: 0x000AA454
		public static float easeInExpo(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000AC284 File Offset: 0x000AA484
		public static float easeOutExpo(float start, float end, float value)
		{
			end -= start;
			return end * (-Mathf.Pow(2f, -10f * value) + 1f) + start;
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000AC2A8 File Offset: 0x000AA4A8
		public static float easeInOutExpo(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
			}
			value -= 1f;
			return end * 0.5f * (-Mathf.Pow(2f, -10f * value) + 2f) + start;
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000AC31C File Offset: 0x000AA51C
		public static float easeInCirc(float start, float end, float value)
		{
			end -= start;
			return -end * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000AC33C File Offset: 0x000AA53C
		public static float easeOutCirc(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * Mathf.Sqrt(1f - value * value) + start;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000AC36C File Offset: 0x000AA56C
		public static float easeInOutCirc(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return -end * 0.5f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
			}
			value -= 2f;
			return end * 0.5f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000AC3DC File Offset: 0x000AA5DC
		public static float easeInBounce(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			return end - EasingCurves.easeOutBounce(0f, end, num - value) + start;
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000AC408 File Offset: 0x000AA608
		public static float easeOutBounce(float start, float end, float value)
		{
			value /= 1f;
			end -= start;
			if (value < 0.36363637f)
			{
				return end * (7.5625f * value * value) + start;
			}
			if (value < 0.72727275f)
			{
				value -= 0.54545456f;
				return end * (7.5625f * value * value + 0.75f) + start;
			}
			if ((double)value < 0.9090909090909091)
			{
				value -= 0.8181818f;
				return end * (7.5625f * value * value + 0.9375f) + start;
			}
			value -= 0.95454544f;
			return end * (7.5625f * value * value + 0.984375f) + start;
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000AC4B0 File Offset: 0x000AA6B0
		public static float easeInOutBounce(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			if (value < num * 0.5f)
			{
				return EasingCurves.easeInBounce(0f, end, value * 2f) * 0.5f + start;
			}
			return EasingCurves.easeOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000AC514 File Offset: 0x000AA714
		public static float easeInBack(float start, float end, float value)
		{
			end -= start;
			value /= 1f;
			float num = 1.70158f;
			return end * value * value * ((num + 1f) * value - num) + start;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000AC548 File Offset: 0x000AA748
		public static float easeOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value -= 1f;
			return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000AC584 File Offset: 0x000AA784
		public static float easeInOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value /= 0.5f;
			if (value < 1f)
			{
				num *= 1.525f;
				return end * 0.5f * (value * value * ((num + 1f) * value - num)) + start;
			}
			value -= 2f;
			num *= 1.525f;
			return end * 0.5f * (value * value * ((num + 1f) * value + num) + 2f) + start;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000AC604 File Offset: 0x000AA804
		public static float punch(float amplitude, float value)
		{
			if (value == 0f)
			{
				return 0f;
			}
			if (value == 1f)
			{
				return 0f;
			}
			float num = 0.3f;
			float num2 = num / 6.2831855f * Mathf.Asin(0f);
			return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num2) * 6.2831855f / num);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000AC67C File Offset: 0x000AA87C
		public static float easeInElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num) == 1f)
			{
				return start + end;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(end))
			{
				num3 = end;
				num4 = num2 / 4f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
			}
			return -(num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000AC734 File Offset: 0x000AA934
		public static float easeOutElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num) == 1f)
			{
				return start + end;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(end))
			{
				num3 = end;
				num4 = num2 * 0.25f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
			}
			return num3 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) + end + start;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000AC7E4 File Offset: 0x000AA9E4
		public static float easeInOutElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num * 0.5f) == 2f)
			{
				return start + end;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(end))
			{
				num3 = end;
				num4 = num2 / 4f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
			}
			if (value < 1f)
			{
				return -0.5f * (num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
			}
			return num3 * Mathf.Pow(2f, -10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) * 0.5f + end + start;
		}

		// Token: 0x0200043A RID: 1082
		public enum EaseType
		{
			// Token: 0x04001AE6 RID: 6886
			easeInQuad,
			// Token: 0x04001AE7 RID: 6887
			easeOutQuad,
			// Token: 0x04001AE8 RID: 6888
			easeInOutQuad,
			// Token: 0x04001AE9 RID: 6889
			easeInCubic,
			// Token: 0x04001AEA RID: 6890
			easeOutCubic,
			// Token: 0x04001AEB RID: 6891
			easeInOutCubic,
			// Token: 0x04001AEC RID: 6892
			easeInQuart,
			// Token: 0x04001AED RID: 6893
			easeOutQuart,
			// Token: 0x04001AEE RID: 6894
			easeInOutQuart,
			// Token: 0x04001AEF RID: 6895
			easeInQuint,
			// Token: 0x04001AF0 RID: 6896
			easeOutQuint,
			// Token: 0x04001AF1 RID: 6897
			easeInOutQuint,
			// Token: 0x04001AF2 RID: 6898
			easeInSine,
			// Token: 0x04001AF3 RID: 6899
			easeOutSine,
			// Token: 0x04001AF4 RID: 6900
			easeInOutSine,
			// Token: 0x04001AF5 RID: 6901
			easeInExpo,
			// Token: 0x04001AF6 RID: 6902
			easeOutExpo,
			// Token: 0x04001AF7 RID: 6903
			easeInOutExpo,
			// Token: 0x04001AF8 RID: 6904
			easeInCirc,
			// Token: 0x04001AF9 RID: 6905
			easeOutCirc,
			// Token: 0x04001AFA RID: 6906
			easeInOutCirc,
			// Token: 0x04001AFB RID: 6907
			linear,
			// Token: 0x04001AFC RID: 6908
			spring,
			// Token: 0x04001AFD RID: 6909
			easeInBounce,
			// Token: 0x04001AFE RID: 6910
			easeOutBounce,
			// Token: 0x04001AFF RID: 6911
			easeInOutBounce,
			// Token: 0x04001B00 RID: 6912
			easeInBack,
			// Token: 0x04001B01 RID: 6913
			easeOutBack,
			// Token: 0x04001B02 RID: 6914
			easeInOutBack,
			// Token: 0x04001B03 RID: 6915
			easeInElastic,
			// Token: 0x04001B04 RID: 6916
			easeOutElastic,
			// Token: 0x04001B05 RID: 6917
			easeInOutElastic
		}
	}
}
