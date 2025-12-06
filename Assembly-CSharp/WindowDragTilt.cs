using System;
using UnityEngine;

// Token: 0x020002A3 RID: 675
[AddComponentMenu("NGUI/Examples/Window Drag Tilt")]
public class WindowDragTilt : MonoBehaviour
{
	// Token: 0x06001560 RID: 5472 RVA: 0x0004E7D0 File Offset: 0x0004C9D0
	private void OnEnable()
	{
		this.mTrans = base.transform;
		this.mLastPos = this.mTrans.position;
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
	private void Update()
	{
		Vector3 vector = this.mTrans.position - this.mLastPos;
		this.mLastPos = this.mTrans.position;
		this.mAngle += vector.x * this.degrees;
		this.mAngle = NGUIMath.SpringLerp(this.mAngle, 0f, 20f, Time.deltaTime);
		this.mTrans.localRotation = Quaternion.Euler(0f, 0f, -this.mAngle);
	}

	// Token: 0x04000F29 RID: 3881
	public int updateOrder;

	// Token: 0x04000F2A RID: 3882
	public float degrees = 30f;

	// Token: 0x04000F2B RID: 3883
	private Vector3 mLastPos;

	// Token: 0x04000F2C RID: 3884
	private Transform mTrans;

	// Token: 0x04000F2D RID: 3885
	private float mAngle;
}
