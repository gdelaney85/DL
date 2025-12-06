using System;
using UnityEngine;

// Token: 0x02000BAE RID: 2990
public class PathGizmoObject : MonoBehaviour
{
	// Token: 0x060059AA RID: 22954 RVA: 0x00197F44 File Offset: 0x00196144
	private void OnDrawGizmos()
	{
		Gizmos.color = this.PathColor;
		Gizmos.DrawSphere(base.transform.position, 0.25f);
	}

	// Token: 0x04004AFB RID: 19195
	private const float kRadius = 0.25f;

	// Token: 0x04004AFC RID: 19196
	public Color PathColor;
}
