using System;
using UnityEngine;

// Token: 0x02000C86 RID: 3206
public class RotateAround : MonoBehaviour
{
	// Token: 0x06005F8E RID: 24462 RVA: 0x001B9FDC File Offset: 0x001B81DC
	private void Update()
	{
		if (this.AroundPoint != null)
		{
			base.transform.RotateAround(this.AroundPoint.position, Vector3.up, this.speed * Time.deltaTime);
		}
	}

	// Token: 0x04005088 RID: 20616
	public Transform AroundPoint;

	// Token: 0x04005089 RID: 20617
	private float speed = 20f;
}
