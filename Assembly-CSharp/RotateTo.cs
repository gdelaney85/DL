using System;
using UnityEngine;

// Token: 0x02000CD0 RID: 3280
public class RotateTo : MonoBehaviour
{
	// Token: 0x060060DE RID: 24798 RVA: 0x001C22F8 File Offset: 0x001C04F8
	private void Start()
	{
		this.DefaultRotation = base.transform.rotation.eulerAngles;
	}

	// Token: 0x060060DF RID: 24799 RVA: 0x001C2320 File Offset: 0x001C0520
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		float num = this._timeCounter / this.Duration;
		base.transform.rotation = Quaternion.Euler(Vector3.Lerp(this.DefaultRotation, this.DestRotation, num));
		if (num > 1f)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x0400527E RID: 21118
	private Vector3 DefaultRotation;

	// Token: 0x0400527F RID: 21119
	public float Duration;

	// Token: 0x04005280 RID: 21120
	public Vector3 DestRotation;

	// Token: 0x04005281 RID: 21121
	private float _timeCounter;
}
