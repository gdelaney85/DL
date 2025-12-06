using System;
using UnityEngine;

// Token: 0x02000CBA RID: 3258
public class GenericRotate : MonoBehaviour
{
	// Token: 0x0600605D RID: 24669 RVA: 0x001BF6B0 File Offset: 0x001BD8B0
	private void Update()
	{
		base.transform.Rotate(this.DegreesPerSecond * Time.deltaTime);
	}

	// Token: 0x040051E1 RID: 20961
	public Vector3 DegreesPerSecond = Vector3.up;
}
