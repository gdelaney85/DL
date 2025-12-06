using System;
using ProBuilder2.Common;
using UnityEngine;

namespace ProBuilder2.Examples
{
	// Token: 0x020003C4 RID: 964
	public class HueCube : MonoBehaviour
	{
		// Token: 0x06001F7F RID: 8063 RVA: 0x00095EA4 File Offset: 0x000940A4
		private void Start()
		{
			this.pb = pb_ShapeGenerator.CubeGenerator(Vector3.one);
			int num = this.pb.sharedIndices.Length;
			Color[] array = new Color[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = HueCube.HSVtoRGB((float)i / (float)num * 360f, 1f, 1f);
			}
			Color[] colors = this.pb.colors;
			for (int j = 0; j < this.pb.sharedIndices.Length; j++)
			{
				foreach (int num2 in this.pb.sharedIndices[j].array)
				{
					colors[num2] = array[j];
				}
			}
			this.pb.SetColors(colors);
			this.pb.Refresh();
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00095FA4 File Offset: 0x000941A4
		private static Color HSVtoRGB(float h, float s, float v)
		{
			if (s == 0f)
			{
				return new Color(v, v, v, 1f);
			}
			h /= 60f;
			int num = (int)Mathf.Floor(h);
			float num2 = h - (float)num;
			float num3 = v * (1f - s);
			float num4 = v * (1f - s * num2);
			float num5 = v * (1f - s * (1f - num2));
			float r;
			float g;
			float b;
			switch (num)
			{
			case 0:
				r = v;
				g = num5;
				b = num3;
				break;
			case 1:
				r = num4;
				g = v;
				b = num3;
				break;
			case 2:
				r = num3;
				g = v;
				b = num5;
				break;
			case 3:
				r = num3;
				g = num4;
				b = v;
				break;
			case 4:
				r = num5;
				g = num3;
				b = v;
				break;
			default:
				r = v;
				g = num3;
				b = num4;
				break;
			}
			return new Color(r, g, b, 1f);
		}

		// Token: 0x0400181A RID: 6170
		private pb_Object pb;
	}
}
