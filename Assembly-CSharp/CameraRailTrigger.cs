using System;
using UnityEngine;

// Token: 0x020008F2 RID: 2290
public class CameraRailTrigger : MonoBehaviour
{
	// Token: 0x060040A9 RID: 16553 RVA: 0x00118F3C File Offset: 0x0011713C
	private void Start()
	{
		this._cOT = Camera.main.GetComponent<CameraRail>();
		this._cOTRig = Camera.main.GetComponent<CameraOrientativeTrigger>();
		this._offset = Vector3.Distance(this.dummy.GetChild(0).position, this.dummy.position);
	}

	// Token: 0x060040AA RID: 16554 RVA: 0x00118F90 File Offset: 0x00117190
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			if (Camera.main.GetComponent<CameraController>())
			{
				this._cOT = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS) as CameraRail);
			}
			else
			{
				if (this._cOTRig)
				{
					this._cOTRig.enabled = false;
				}
				if (this._cOT)
				{
					this._cOT.enabled = false;
				}
				if (!this._cOT.enabled)
				{
					this._cOT.enabled = true;
				}
			}
			this.OnActivateTrigger();
		}
	}

	// Token: 0x060040AB RID: 16555 RVA: 0x0011905C File Offset: 0x0011725C
	private void OnActivateTrigger()
	{
		this._cOT.ConfigureParameters(this.Route, this.timeTransition, this.ElasticityCamera, this.ApplyHeight, this.dummy, this._offset);
	}

	// Token: 0x04003367 RID: 13159
	public bool ApplyHeight = true;

	// Token: 0x04003368 RID: 13160
	public Transform dummy;

	// Token: 0x04003369 RID: 13161
	public Transform Route;

	// Token: 0x0400336A RID: 13162
	public float timeTransition = 1f;

	// Token: 0x0400336B RID: 13163
	public float ElasticityCamera = 0.01f;

	// Token: 0x0400336C RID: 13164
	private CameraRail _cOT;

	// Token: 0x0400336D RID: 13165
	private CameraOrientativeTrigger _cOTRig;

	// Token: 0x0400336E RID: 13166
	private float _offset = 10f;
}
