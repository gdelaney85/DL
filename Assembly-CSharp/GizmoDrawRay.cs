using System;
using UnityEngine;

// Token: 0x02000BA5 RID: 2981
public class GizmoDrawRay : MonoBehaviour
{
	// Token: 0x06005982 RID: 22914 RVA: 0x00197560 File Offset: 0x00195760
	private void OnDrawGizmos()
	{
		if (base.transform.childCount >= 2)
		{
			PrototypeHelper.DrawGizmos(base.transform);
		}
	}
}
