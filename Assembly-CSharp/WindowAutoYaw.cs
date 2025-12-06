using System;
using UnityEngine;

// Token: 0x020002A2 RID: 674
[AddComponentMenu("NGUI/Examples/Window Auto-Yaw")]
public class WindowAutoYaw : MonoBehaviour
{
	// Token: 0x0600155C RID: 5468 RVA: 0x0004E6FC File Offset: 0x0004C8FC
	private void OnDisable()
	{
		this.mTrans.localRotation = Quaternion.identity;
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x0004E710 File Offset: 0x0004C910
	private void OnEnable()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mTrans = base.transform;
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x0004E750 File Offset: 0x0004C950
	private void Update()
	{
		if (this.uiCamera != null)
		{
			Vector3 vector = this.uiCamera.WorldToViewportPoint(this.mTrans.position);
			this.mTrans.localRotation = Quaternion.Euler(0f, (vector.x * 2f - 1f) * this.yawAmount, 0f);
		}
	}

	// Token: 0x04000F25 RID: 3877
	public int updateOrder;

	// Token: 0x04000F26 RID: 3878
	public Camera uiCamera;

	// Token: 0x04000F27 RID: 3879
	public float yawAmount = 20f;

	// Token: 0x04000F28 RID: 3880
	private Transform mTrans;
}
