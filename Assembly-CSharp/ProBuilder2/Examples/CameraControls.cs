using System;
using UnityEngine;

namespace ProBuilder2.Examples
{
	// Token: 0x020003C1 RID: 961
	public class CameraControls : MonoBehaviour
	{
		// Token: 0x06001F77 RID: 8055 RVA: 0x00095690 File Offset: 0x00093890
		private void Start()
		{
			this.distance = Vector3.Distance(base.transform.position, Vector3.zero);
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000956B8 File Offset: 0x000938B8
		private void LateUpdate()
		{
			Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
			eulerAngles.z = 0f;
			if (Input.GetMouseButton(0))
			{
				float axis = Input.GetAxis("Mouse X");
				float num = -Input.GetAxis("Mouse Y");
				eulerAngles.x += num * this.orbitSpeed;
				eulerAngles.y += axis * this.orbitSpeed;
				this.dir.x = axis;
				this.dir.y = num;
				this.dir.Normalize();
			}
			else
			{
				eulerAngles.y += Time.deltaTime * this.idleRotation * this.dir.x;
				eulerAngles.x += Time.deltaTime * Mathf.PerlinNoise(Time.time, 0f) * this.idleRotation * this.dir.y;
			}
			base.transform.localRotation = Quaternion.Euler(eulerAngles);
			base.transform.position = base.transform.localRotation * (Vector3.forward * -this.distance);
			if (Input.GetAxis("Mouse ScrollWheel") != 0f)
			{
				float axis2 = Input.GetAxis("Mouse ScrollWheel");
				this.distance -= axis2 * (this.distance / 40f) * (this.zoomSpeed * 1000f) * Time.deltaTime;
				this.distance = Mathf.Clamp(this.distance, 10f, 40f);
				base.transform.position = base.transform.localRotation * (Vector3.forward * -this.distance);
			}
		}

		// Token: 0x040017EC RID: 6124
		private const string INPUT_MOUSE_SCROLLWHEEL = "Mouse ScrollWheel";

		// Token: 0x040017ED RID: 6125
		private const string INPUT_MOUSE_X = "Mouse X";

		// Token: 0x040017EE RID: 6126
		private const string INPUT_MOUSE_Y = "Mouse Y";

		// Token: 0x040017EF RID: 6127
		private const float MIN_CAM_DISTANCE = 10f;

		// Token: 0x040017F0 RID: 6128
		private const float MAX_CAM_DISTANCE = 40f;

		// Token: 0x040017F1 RID: 6129
		[Range(2f, 15f)]
		public float orbitSpeed = 6f;

		// Token: 0x040017F2 RID: 6130
		[Range(0.3f, 2f)]
		public float zoomSpeed = 0.8f;

		// Token: 0x040017F3 RID: 6131
		private float distance;

		// Token: 0x040017F4 RID: 6132
		public float idleRotation = 1f;

		// Token: 0x040017F5 RID: 6133
		private Vector2 dir = new Vector2(0.8f, 0.2f);
	}
}
