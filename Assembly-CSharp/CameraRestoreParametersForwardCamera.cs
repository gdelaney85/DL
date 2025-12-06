using System;
using UnityEngine;

// Token: 0x020008F3 RID: 2291
public class CameraRestoreParametersForwardCamera : MonoBehaviour
{
	// Token: 0x060040AD RID: 16557 RVA: 0x001190B0 File Offset: 0x001172B0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this.OnActivateTrigger();
		}
	}

	// Token: 0x060040AE RID: 16558 RVA: 0x001190C8 File Offset: 0x001172C8
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this._cFE = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity);
			this._cFE.ResetCurrentElasticity();
		}
	}

	// Token: 0x060040AF RID: 16559 RVA: 0x001190FC File Offset: 0x001172FC
	private void OnActivateTrigger()
	{
		this._cFE = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity);
		this._pointVolume = PhysicsHelper.DectectVolumeCamera(base.transform.position, (this.UseThisCamera.transform.position - base.transform.position).normalized);
		this._pointRestore = PhysicsHelper.DectectVolumeRestoreCamera(this.UseThisCamera.transform.position, (base.transform.position - this.UseThisCamera.transform.position).normalized);
		this._pointRestore.y = this._pointVolume.y;
		float num = Vector3.Distance(this._pointRestore, this._pointVolume);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 pointRestore = this._pointRestore;
		pointRestore.y = dragon.transform.position.y;
		Vector3 vector = dragon.transform.position - pointRestore;
		Vector3 a = Vector3.Project(vector, this.UseThisCamera.transform.forward);
		float num2 = Vector3.Distance(dragon.transform.position, Camera.main.transform.position);
		float a2 = Vector3.Distance(dragon.transform.position, a + pointRestore);
		float zoom = num + Mathf.Min(a2, a.magnitude) - num2 + this.UseThisCamera.CameraDistance * 0.9f;
		this._cFE.RestoreCamera(this.UseThisCamera.TimeZoom, this.UseThisCamera.TiltDegrees, zoom, this.UseThisCamera.transform);
	}

	// Token: 0x0400336F RID: 13167
	public CameraFollowOnVolume UseThisCamera;

	// Token: 0x04003370 RID: 13168
	private CameraForwardElasticity _cFE;

	// Token: 0x04003371 RID: 13169
	private Vector3 _pointRestore = Vector3.zero;

	// Token: 0x04003372 RID: 13170
	private Vector3 _pointVolume = Vector3.zero;
}
