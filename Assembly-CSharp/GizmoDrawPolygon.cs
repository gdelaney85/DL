using System;
using UnityEngine;

// Token: 0x02000BA4 RID: 2980
public class GizmoDrawPolygon : GizmoDraw
{
	// Token: 0x06005980 RID: 22912 RVA: 0x001974B4 File Offset: 0x001956B4
	private void OnDrawGizmosSelected()
	{
		float num = 360f / (float)this.numPoints;
		float num2 = (this.numPoints % 2 != 0) ? 0f : (num / 2f);
		for (int i = 0; i < this.numPoints; i++)
		{
			Vector3 vector = base.transform.forward;
			vector = Quaternion.Euler(Vector3.up * (num * (float)i + num2)) * vector;
			Vector3 center = base.transform.position + this.distance * vector;
			Gizmos.DrawSphere(center, 0.1f);
		}
	}

	// Token: 0x04004AE8 RID: 19176
	private const int kCicle = 5;
}
