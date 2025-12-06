using System;
using UnityEngine;

// Token: 0x02000A2E RID: 2606
[Serializable]
public struct HSBColor
{
	// Token: 0x06004D22 RID: 19746 RVA: 0x0015A93C File Offset: 0x00158B3C
	public HSBColor(float h, float s, float b, float a)
	{
		this.h = h;
		this.s = s;
		this.b = b;
		this.a = a;
	}

	// Token: 0x06004D23 RID: 19747 RVA: 0x0015A95C File Offset: 0x00158B5C
	public HSBColor(float h, float s, float b)
	{
		this.h = h;
		this.s = s;
		this.b = b;
		this.a = 1f;
	}

	// Token: 0x06004D24 RID: 19748 RVA: 0x0015A98C File Offset: 0x00158B8C
	public HSBColor(Color col)
	{
		HSBColor hsbcolor = HSBColor.FromColor(col);
		this.h = hsbcolor.h;
		this.s = hsbcolor.s;
		this.b = hsbcolor.b;
		this.a = hsbcolor.a;
	}

	// Token: 0x06004D25 RID: 19749 RVA: 0x0015A9D4 File Offset: 0x00158BD4
	public static HSBColor FromColor(Color color)
	{
		HSBColor result = new HSBColor(0f, 0f, 0f, color.a);
		float r = color.r;
		float g = color.g;
		float num = color.b;
		float num2 = Mathf.Max(r, Mathf.Max(g, num));
		if (num2 <= 0f)
		{
			return result;
		}
		float num3 = Mathf.Min(r, Mathf.Min(g, num));
		float num4 = num2 - num3;
		if (num2 > num3)
		{
			if (g == num2)
			{
				result.h = (num - r) / num4 * 60f + 120f;
			}
			else if (num == num2)
			{
				result.h = (r - g) / num4 * 60f + 240f;
			}
			else if (num > g)
			{
				result.h = (g - num) / num4 * 60f + 360f;
			}
			else
			{
				result.h = (g - num) / num4 * 60f;
			}
			if (result.h < 0f)
			{
				result.h += 360f;
			}
		}
		else
		{
			result.h = 0f;
		}
		result.h *= 0.0027777778f;
		result.s = num4 / num2 * 1f;
		result.b = num2;
		return result;
	}

	// Token: 0x06004D26 RID: 19750 RVA: 0x0015AB3C File Offset: 0x00158D3C
	public static Color ToColor(HSBColor hsbColor)
	{
		float value = hsbColor.b;
		float value2 = hsbColor.b;
		float value3 = hsbColor.b;
		if (hsbColor.s != 0f)
		{
			float num = hsbColor.b;
			float num2 = hsbColor.b * hsbColor.s;
			float num3 = hsbColor.b - num2;
			float num4 = hsbColor.h * 360f;
			if (num4 < 60f)
			{
				value = num;
				value2 = num4 * num2 / 60f + num3;
				value3 = num3;
			}
			else if (num4 < 120f)
			{
				value = -(num4 - 120f) * num2 / 60f + num3;
				value2 = num;
				value3 = num3;
			}
			else if (num4 < 180f)
			{
				value = num3;
				value2 = num;
				value3 = (num4 - 120f) * num2 / 60f + num3;
			}
			else if (num4 < 240f)
			{
				value = num3;
				value2 = -(num4 - 240f) * num2 / 60f + num3;
				value3 = num;
			}
			else if (num4 < 300f)
			{
				value = (num4 - 240f) * num2 / 60f + num3;
				value2 = num3;
				value3 = num;
			}
			else if (num4 <= 360f)
			{
				value = num;
				value2 = num3;
				value3 = -(num4 - 360f) * num2 / 60f + num3;
			}
			else
			{
				value = 0f;
				value2 = 0f;
				value3 = 0f;
			}
		}
		return new Color(Mathf.Clamp01(value), Mathf.Clamp01(value2), Mathf.Clamp01(value3), hsbColor.a);
	}

	// Token: 0x06004D27 RID: 19751 RVA: 0x0015ACD8 File Offset: 0x00158ED8
	public Color ToColor()
	{
		return HSBColor.ToColor(this);
	}

	// Token: 0x06004D28 RID: 19752 RVA: 0x0015ACE8 File Offset: 0x00158EE8
	public override string ToString()
	{
		return string.Concat(new object[]
		{
			"H:",
			this.h,
			" S:",
			this.s,
			" B:",
			this.b
		});
	}

	// Token: 0x06004D29 RID: 19753 RVA: 0x0015AD44 File Offset: 0x00158F44
	public static HSBColor Lerp(HSBColor a, HSBColor b, float t)
	{
		float num;
		float num2;
		if (a.b == 0f)
		{
			num = b.h;
			num2 = b.s;
		}
		else if (b.b == 0f)
		{
			num = a.h;
			num2 = a.s;
		}
		else
		{
			if (a.s == 0f)
			{
				num = b.h;
			}
			else if (b.s == 0f)
			{
				num = a.h;
			}
			else
			{
				float num3;
				for (num3 = Mathf.LerpAngle(a.h * 360f, b.h * 360f, t); num3 < 0f; num3 += 360f)
				{
				}
				while (num3 > 360f)
				{
					num3 -= 360f;
				}
				num = num3 / 360f;
			}
			num2 = Mathf.Lerp(a.s, b.s, t);
		}
		return new HSBColor(num, num2, Mathf.Lerp(a.b, b.b, t), Mathf.Lerp(a.a, b.a, t));
	}

	// Token: 0x06004D2A RID: 19754 RVA: 0x0015AE78 File Offset: 0x00159078
	public static void Test()
	{
		HSBColor hsbcolor = new HSBColor(Color.red);
		Debug.Log("red: " + hsbcolor);
		hsbcolor = new HSBColor(Color.green);
		Debug.Log("green: " + hsbcolor);
		hsbcolor = new HSBColor(Color.blue);
		Debug.Log("blue: " + hsbcolor);
		hsbcolor = new HSBColor(Color.grey);
		Debug.Log("grey: " + hsbcolor);
		hsbcolor = new HSBColor(Color.white);
		Debug.Log("white: " + hsbcolor);
		hsbcolor = new HSBColor(new Color(0.4f, 1f, 0.84f, 1f));
		Debug.Log("0.4, 1f, 0.84: " + hsbcolor);
		Debug.Log("164,82,84   .... 0.643137f, 0.321568f, 0.329411f  :" + HSBColor.ToColor(new HSBColor(new Color(0.643137f, 0.321568f, 0.329411f))));
	}

	// Token: 0x04003C83 RID: 15491
	public float h;

	// Token: 0x04003C84 RID: 15492
	public float s;

	// Token: 0x04003C85 RID: 15493
	public float b;

	// Token: 0x04003C86 RID: 15494
	public float a;
}
