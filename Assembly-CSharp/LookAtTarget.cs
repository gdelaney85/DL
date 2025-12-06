using System;
using UnityEngine;

// Token: 0x02000299 RID: 665
[AddComponentMenu("NGUI/Examples/Look At Target")]
public class LookAtTarget : MonoBehaviour
{
	// Token: 0x06001542 RID: 5442 RVA: 0x0004DCFC File Offset: 0x0004BEFC
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x0004DD0C File Offset: 0x0004BF0C
	private void LateUpdate()
	{
		if (this.target != null)
		{
			Vector3 forward = this.target.position - this.mTrans.position;
			float magnitude = forward.magnitude;
			if (magnitude > 0.001f)
			{
				Quaternion b = Quaternion.LookRotation(forward);
				this.mTrans.rotation = Quaternion.Slerp(this.mTrans.rotation, b, Mathf.Clamp01(this.speed * Time.deltaTime));
			}
		}
	}

	// Token: 0x04000F0A RID: 3850
	public int level;

	// Token: 0x04000F0B RID: 3851
	public Transform target;

	// Token: 0x04000F0C RID: 3852
	public float speed = 8f;

	// Token: 0x04000F0D RID: 3853
	private Transform mTrans;
}
