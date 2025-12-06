using System;
using UnityEngine;

// Token: 0x02000BA1 RID: 2977
public class GizmoDrawCircle : GizmoDraw
{
	// Token: 0x06005979 RID: 22905 RVA: 0x00197094 File Offset: 0x00195294
	private void OnDrawGizmosSelected()
	{
		float num = 0f;
		Gizmos.DrawSphere(base.transform.position + base.transform.right * this.distance, 0.1f);
		for (int i = 1; i < this.numPoints; i++)
		{
			float num2 = 360f * ((float)i / (float)this.numPoints);
			float d = this.distance * Mathf.Cos(3.1415927f * num / 180f);
			float d2 = this.distance * Mathf.Sin(3.1415927f * num / 180f);
			Vector3 a = base.transform.position;
			a += d * base.transform.right;
			a += d2 * base.transform.up;
			d = this.distance * Mathf.Cos(3.1415927f * num2 / 180f);
			d2 = this.distance * Mathf.Sin(3.1415927f * num2 / 180f);
			Vector3 vector = base.transform.position;
			vector += d * base.transform.right;
			vector += d2 * base.transform.up;
			Gizmos.DrawSphere(vector, 0.1f);
			num = num2;
		}
	}
}
