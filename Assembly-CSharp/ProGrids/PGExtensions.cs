using System;
using UnityEngine;

namespace ProGrids
{
	// Token: 0x020003CC RID: 972
	public static class PGExtensions
	{
		// Token: 0x06001FA1 RID: 8097 RVA: 0x00096E20 File Offset: 0x00095020
		public static bool Contains(this Transform[] t_arr, Transform t)
		{
			for (int i = 0; i < t_arr.Length; i++)
			{
				if (t_arr[i] == t)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00096E54 File Offset: 0x00095054
		public static float Sum(this Vector3 v)
		{
			return v[0] + v[1] + v[2];
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x00096E7C File Offset: 0x0009507C
		public static bool InFrustum(this Camera cam, Vector3 point)
		{
			Vector3 vector = cam.WorldToViewportPoint(point);
			return vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z >= 0f;
		}
	}
}
