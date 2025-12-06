using System;
using UnityEngine;

// Token: 0x02000C87 RID: 3207
public class RotateCollectable : MonoBehaviour
{
	// Token: 0x06005F90 RID: 24464 RVA: 0x001BA02C File Offset: 0x001B822C
	private void Update()
	{
		base.transform.Rotate(new Vector3(0f, Time.fixedDeltaTime * this.AngularSpeed, 0f));
	}

	// Token: 0x0400508A RID: 20618
	public float AngularSpeed;
}
