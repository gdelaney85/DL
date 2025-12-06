using System;
using UnityEngine;

// Token: 0x02000C78 RID: 3192
public class LookAtDirection : MonoBehaviour
{
	// Token: 0x06005F48 RID: 24392 RVA: 0x001B7C88 File Offset: 0x001B5E88
	private void Update()
	{
		if (this.AroundPoint != null)
		{
			Vector3 target = this.LookAtPosition - this.AroundPoint.position;
			float maxRadiansDelta = 20f * Time.deltaTime;
			base.transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(base.transform.forward, target, maxRadiansDelta, 0f));
		}
	}

	// Token: 0x04004FF7 RID: 20471
	public Transform AroundPoint;

	// Token: 0x04004FF8 RID: 20472
	public Vector3 LookAtPosition;
}
