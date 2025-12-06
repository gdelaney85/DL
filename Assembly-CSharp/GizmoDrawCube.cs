using System;
using UnityEngine;

// Token: 0x02000BA2 RID: 2978
public class GizmoDrawCube : MonoBehaviour
{
	// Token: 0x0600597B RID: 22907 RVA: 0x0019723C File Offset: 0x0019543C
	private void OnDrawGizmos()
	{
		Gizmos.color = this.c;
		BoxCollider component = base.GetComponent<BoxCollider>();
		Vector3 one = Vector3.one;
		Vector3 worldScale = this.GetWorldScale(base.transform);
		one.x = worldScale.x * ((!(component != null)) ? 1f : component.size.x);
		one.y = worldScale.y * ((!(component != null)) ? 1f : component.size.y);
		one.z = worldScale.z * ((!(component != null)) ? 1f : component.size.z);
		Vector3 b = Vector3.zero;
		if (component != null)
		{
			b = base.transform.right * component.center.x + base.transform.up * component.center.y + base.transform.forward * component.center.z;
		}
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(base.transform.position + b, base.transform.rotation, one);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	// Token: 0x0600597C RID: 22908 RVA: 0x001973D4 File Offset: 0x001955D4
	private Vector3 GetWorldScale(Transform transfor)
	{
		Vector3 vector = base.transform.localScale;
		Transform parent = base.transform.parent;
		while (parent != null)
		{
			vector = Vector3.Scale(vector, parent.localScale);
			parent = parent.parent;
		}
		return vector;
	}

	// Token: 0x04004AE6 RID: 19174
	public Color c = new Color(0f, 0f, 1f, 0.5f);

	// Token: 0x04004AE7 RID: 19175
	public float radius = 0.25f;
}
