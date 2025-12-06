using System;
using UnityEngine;

// Token: 0x02000C8A RID: 3210
public class RotateWithElasticitySimple : MonoBehaviour
{
	// Token: 0x06005F9B RID: 24475 RVA: 0x001BA3BC File Offset: 0x001B85BC
	private void Update()
	{
		base.transform.Rotate(this.direction * Time.deltaTime);
	}

	// Token: 0x04005099 RID: 20633
	public Vector3 direction;
}
