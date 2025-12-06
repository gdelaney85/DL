using System;
using UnityEngine;

// Token: 0x0200033B RID: 827
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class UIOrthoCamera : MonoBehaviour
{
	// Token: 0x06001B8C RID: 7052 RVA: 0x0007E6BC File Offset: 0x0007C8BC
	private void Start()
	{
		this.mCam = base.GetComponent<Camera>();
		this.mTrans = base.transform;
		this.mCam.orthographic = true;
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x0007E6F0 File Offset: 0x0007C8F0
	private void Update()
	{
		float num = this.mCam.rect.yMin * (float)Screen.height;
		float num2 = this.mCam.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * this.mTrans.lossyScale.y;
		if (!Mathf.Approximately(this.mCam.orthographicSize, num3))
		{
			this.mCam.orthographicSize = num3;
		}
	}

	// Token: 0x0400146A RID: 5226
	private Camera mCam;

	// Token: 0x0400146B RID: 5227
	private Transform mTrans;
}
