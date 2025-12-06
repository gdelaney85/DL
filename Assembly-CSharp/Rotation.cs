using System;
using UnityEngine;

// Token: 0x02000C8B RID: 3211
public class Rotation : MonoBehaviour
{
	// Token: 0x06005F9D RID: 24477 RVA: 0x001BA3F0 File Offset: 0x001B85F0
	private void Update()
	{
		base.transform.Rotate(Vector3.forward * -this.rotation * Time.deltaTime);
	}

	// Token: 0x0400509A RID: 20634
	public float rotation = 360f;
}
