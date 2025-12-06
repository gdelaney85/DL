using System;
using UnityEngine;

// Token: 0x020008DE RID: 2270
public class BasicCinematic : MonoBehaviour
{
	// Token: 0x06003FDA RID: 16346 RVA: 0x00112A74 File Offset: 0x00110C74
	private void Start()
	{
		this._currentOrientation = base.transform.position + base.transform.forward * 5f;
	}

	// Token: 0x06003FDB RID: 16347 RVA: 0x00112AAC File Offset: 0x00110CAC
	private void FixedUpdate()
	{
		Vector3 vector = Vector3.Lerp(base.transform.position, this.position, this.Elasticity);
		Vector3 vector2 = Vector3.Lerp(this._currentOrientation, this.orientation.position, this.Elasticity);
		base.transform.position = vector;
		base.transform.LookAt(vector2);
		this._currentOrientation = vector2;
	}

	// Token: 0x04003268 RID: 12904
	public float Elasticity = 0.02f;

	// Token: 0x04003269 RID: 12905
	public Vector3 position;

	// Token: 0x0400326A RID: 12906
	public Transform orientation;

	// Token: 0x0400326B RID: 12907
	private Vector3 _currentOrientation;
}
