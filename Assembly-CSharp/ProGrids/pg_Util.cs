using System;
using System.Linq;
using UnityEngine;

namespace ProGrids
{
	// Token: 0x020003CB RID: 971
	public static class pg_Util
	{
		// Token: 0x06001F92 RID: 8082 RVA: 0x00096800 File Offset: 0x00094A00
		public static Color ColorWithString(string value)
		{
			string valid = "01234567890.,";
			value = new string((from c in value
			where valid.Contains(c)
			select c).ToArray<char>());
			string[] array = value.Split(new char[]
			{
				','
			});
			if (array.Length < 4)
			{
				return new Color(1f, 0f, 1f, 1f);
			}
			return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00096898 File Offset: 0x00094A98
		private static Vector3 VectorToMask(Vector3 vec)
		{
			return new Vector3((Mathf.Abs(vec.x) <= Mathf.Epsilon) ? 0f : 1f, (Mathf.Abs(vec.y) <= Mathf.Epsilon) ? 0f : 1f, (Mathf.Abs(vec.z) <= Mathf.Epsilon) ? 0f : 1f);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0009691C File Offset: 0x00094B1C
		private static Axis MaskToAxis(Vector3 vec)
		{
			Axis axis = Axis.None;
			if (Mathf.Abs(vec.x) > 0f)
			{
				axis |= Axis.X;
			}
			if (Mathf.Abs(vec.y) > 0f)
			{
				axis |= Axis.Y;
			}
			if (Mathf.Abs(vec.z) > 0f)
			{
				axis |= Axis.Z;
			}
			return axis;
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x0009697C File Offset: 0x00094B7C
		private static Axis BestAxis(Vector3 vec)
		{
			float num = Mathf.Abs(vec.x);
			float num2 = Mathf.Abs(vec.y);
			float num3 = Mathf.Abs(vec.z);
			return (num <= num2 || num <= num3) ? ((num2 <= num || num2 <= num3) ? Axis.Z : Axis.Y) : Axis.X;
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000969DC File Offset: 0x00094BDC
		public static Axis CalcDragAxis(Vector3 movement, Camera cam)
		{
			Vector3 vector = pg_Util.VectorToMask(movement);
			if (vector.x + vector.y + vector.z == 2f)
			{
				return pg_Util.MaskToAxis(Vector3.one - vector);
			}
			switch (pg_Util.MaskToAxis(vector))
			{
			case Axis.X:
				if (Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.up)) < Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.forward)))
				{
					return Axis.Z;
				}
				return Axis.Y;
			case Axis.Y:
				if (Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.right)) < Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.forward)))
				{
					return Axis.Z;
				}
				return Axis.X;
			case Axis.Z:
				if (Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.right)) < Mathf.Abs(Vector3.Dot(cam.transform.forward, Vector3.up)))
				{
					return Axis.Y;
				}
				return Axis.X;
			}
			return Axis.None;
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x00096B00 File Offset: 0x00094D00
		public static float ValueFromMask(Vector3 val, Vector3 mask)
		{
			if (Mathf.Abs(mask.x) > 0.0001f)
			{
				return val.x;
			}
			if (Mathf.Abs(mask.y) > 0.0001f)
			{
				return val.y;
			}
			return val.z;
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x00096B50 File Offset: 0x00094D50
		public static Vector3 SnapValue(Vector3 val, float snapValue)
		{
			float x = val.x;
			float y = val.y;
			float z = val.z;
			return new Vector3(pg_Util.Snap(x, snapValue), pg_Util.Snap(y, snapValue), pg_Util.Snap(z, snapValue));
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x00096B90 File Offset: 0x00094D90
		public static Vector3 SnapValue(Vector3 val, Vector3 mask, float snapValue)
		{
			float x = val.x;
			float y = val.y;
			float z = val.z;
			return new Vector3((Mathf.Abs(mask.x) >= 0.0001f) ? pg_Util.Snap(x, snapValue) : x, (Mathf.Abs(mask.y) >= 0.0001f) ? pg_Util.Snap(y, snapValue) : y, (Mathf.Abs(mask.z) >= 0.0001f) ? pg_Util.Snap(z, snapValue) : z);
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x00096C24 File Offset: 0x00094E24
		public static Vector3 SnapToCeil(Vector3 val, Vector3 mask, float snapValue)
		{
			float x = val.x;
			float y = val.y;
			float z = val.z;
			return new Vector3((Mathf.Abs(mask.x) >= 0.0001f) ? pg_Util.SnapToCeil(x, snapValue) : x, (Mathf.Abs(mask.y) >= 0.0001f) ? pg_Util.SnapToCeil(y, snapValue) : y, (Mathf.Abs(mask.z) >= 0.0001f) ? pg_Util.SnapToCeil(z, snapValue) : z);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x00096CB8 File Offset: 0x00094EB8
		public static Vector3 SnapToFloor(Vector3 val, float snapValue)
		{
			float x = val.x;
			float y = val.y;
			float z = val.z;
			return new Vector3(pg_Util.SnapToFloor(x, snapValue), pg_Util.SnapToFloor(y, snapValue), pg_Util.SnapToFloor(z, snapValue));
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x00096CF8 File Offset: 0x00094EF8
		public static Vector3 SnapToFloor(Vector3 val, Vector3 mask, float snapValue)
		{
			float x = val.x;
			float y = val.y;
			float z = val.z;
			return new Vector3((Mathf.Abs(mask.x) >= 0.0001f) ? pg_Util.SnapToFloor(x, snapValue) : x, (Mathf.Abs(mask.y) >= 0.0001f) ? pg_Util.SnapToFloor(y, snapValue) : y, (Mathf.Abs(mask.z) >= 0.0001f) ? pg_Util.SnapToFloor(z, snapValue) : z);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x00096D8C File Offset: 0x00094F8C
		public static float Snap(float val, float round)
		{
			return round * Mathf.Round(val / round);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00096D98 File Offset: 0x00094F98
		public static float SnapToFloor(float val, float snapValue)
		{
			return snapValue * Mathf.Floor(val / snapValue);
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x00096DA4 File Offset: 0x00094FA4
		public static float SnapToCeil(float val, float snapValue)
		{
			return snapValue * Mathf.Ceil(val / snapValue);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x00096DB0 File Offset: 0x00094FB0
		public static Vector3 CeilFloor(Vector3 v)
		{
			v.x = (float)((v.x >= 0f) ? 1 : -1);
			v.y = (float)((v.y >= 0f) ? 1 : -1);
			v.z = (float)((v.z >= 0f) ? 1 : -1);
			return v;
		}

		// Token: 0x0400184C RID: 6220
		private const float EPSILON = 0.0001f;
	}
}
