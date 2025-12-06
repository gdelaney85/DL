using System;
using UnityEngine;

// Token: 0x0200029E RID: 670
[AddComponentMenu("NGUI/Examples/Spin")]
public class Spin : MonoBehaviour
{
	// Token: 0x0600154F RID: 5455 RVA: 0x0004E330 File Offset: 0x0004C530
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRb = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x0004E34C File Offset: 0x0004C54C
	private void Update()
	{
		if (this.mRb == null)
		{
			this.ApplyDelta((!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime);
		}
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x0004E380 File Offset: 0x0004C580
	private void FixedUpdate()
	{
		if (this.mRb != null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0004E3A0 File Offset: 0x0004C5A0
	public void ApplyDelta(float delta)
	{
		delta *= 360f;
		Quaternion rhs = Quaternion.Euler(this.rotationsPerSecond * delta);
		if (this.mRb == null)
		{
			this.mTrans.rotation = this.mTrans.rotation * rhs;
		}
		else
		{
			this.mRb.MoveRotation(this.mRb.rotation * rhs);
		}
	}

	// Token: 0x04000F1A RID: 3866
	public Vector3 rotationsPerSecond = new Vector3(0f, 0.1f, 0f);

	// Token: 0x04000F1B RID: 3867
	public bool ignoreTimeScale;

	// Token: 0x04000F1C RID: 3868
	private Rigidbody mRb;

	// Token: 0x04000F1D RID: 3869
	private Transform mTrans;
}
