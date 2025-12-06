using System;
using UnityEngine;

// Token: 0x02000BA6 RID: 2982
public class GizmoDrawSphere : MonoBehaviour
{
	// Token: 0x06005984 RID: 22916 RVA: 0x001975A0 File Offset: 0x001957A0
	private void OnDrawGizmos()
	{
		Gizmos.color = this.c;
		Gizmos.DrawSphere(base.transform.position, this.radius);
	}

	// Token: 0x04004AE9 RID: 19177
	public Color c = Color.blue;

	// Token: 0x04004AEA RID: 19178
	public float radius = 0.25f;
}
