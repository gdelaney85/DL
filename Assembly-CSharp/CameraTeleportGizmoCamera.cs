using System;
using UnityEngine;

// Token: 0x020008F8 RID: 2296
public class CameraTeleportGizmoCamera : MonoBehaviour
{
	// Token: 0x060040BC RID: 16572 RVA: 0x0011956C File Offset: 0x0011776C
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one);
		Gizmos.DrawFrustum(base.transform.position, Camera.main.fieldOfView, Camera.main.farClipPlane, Camera.main.nearClipPlane, Camera.main.aspect);
	}
}
