using System;
using UnityEngine;

// Token: 0x02000BA3 RID: 2979
public class GizmoDrawLine : GizmoDraw
{
	// Token: 0x0600597E RID: 22910 RVA: 0x00197428 File Offset: 0x00195628
	private void OnDrawGizmosSelected()
	{
		Vector3 zero = Vector3.zero;
		Gizmos.DrawSphere(base.transform.position + zero, 0.1f);
		for (int i = 1; i < this.numPoints; i++)
		{
			Vector3 center = base.transform.position + (float)i / (float)this.numPoints * this.distance * base.transform.forward;
			Gizmos.DrawSphere(center, 0.1f);
		}
	}
}
