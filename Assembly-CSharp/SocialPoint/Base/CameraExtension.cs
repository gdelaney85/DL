using System;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A4 RID: 1188
	public static class CameraExtension
	{
		// Token: 0x060026DE RID: 9950 RVA: 0x000B8F8C File Offset: 0x000B718C
		public static Vector3 WorldPosFromScreenPos(this Camera camera, Vector2 screenPos)
		{
			Vector3 point = new Vector3(0f, 0f, 0f);
			Ray ray = camera.ScreenPointToRay(screenPos);
			float distance;
			if (CameraExtension._groundPlane.Raycast(ray, out distance))
			{
				point = ray.GetPoint(distance);
			}
			return point;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000B8FD8 File Offset: 0x000B71D8
		public static Vector3 WorldPosFromScreenNormalized(this Camera camera, Vector2 screenPos)
		{
			float fieldOfView = camera.fieldOfView;
			float num = fieldOfView * 0.017453292f;
			float f = num * 0.5f;
			float num2 = Mathf.Tan(f);
			float num3 = (float)Screen.width / (float)Screen.height;
			float d = num2 * num3;
			Vector3 direction = camera.transform.forward.normalized + camera.transform.right.normalized * d * screenPos.x + camera.transform.up.normalized * num2 * screenPos.y;
			direction.Normalize();
			Vector3 point = new Vector3(0f, 0f, 0f);
			Ray ray = new Ray(camera.transform.position, direction);
			float distance;
			if (CameraExtension._groundPlane.Raycast(ray, out distance))
			{
				point = ray.GetPoint(distance);
			}
			return point;
		}

		// Token: 0x04001C26 RID: 7206
		private static Plane _groundPlane = new Plane(Vector3.up, Vector3.zero);
	}
}
