using System;
using UnityEngine;

// Token: 0x020008F4 RID: 2292
public class CameraRotateXAxisTrigger : MonoBehaviour
{
	// Token: 0x060040B1 RID: 16561 RVA: 0x001192D8 File Offset: 0x001174D8
	private void Start()
	{
	}

	// Token: 0x060040B2 RID: 16562 RVA: 0x001192DC File Offset: 0x001174DC
	private void ActivateTrigger()
	{
		this._cFE.RotationXAxis(this.TimeTransition, this.TiltDegrees);
	}

	// Token: 0x060040B3 RID: 16563 RVA: 0x001192F8 File Offset: 0x001174F8
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			this._cFE = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity);
			this.ActivateTrigger();
		}
	}

	// Token: 0x04003373 RID: 13171
	public float TiltDegrees = 33f;

	// Token: 0x04003374 RID: 13172
	public float TimeTransition = 2f;

	// Token: 0x04003375 RID: 13173
	private CameraForwardElasticity _cFE;
}
