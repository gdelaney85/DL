using System;
using UnityEngine;

// Token: 0x020008E9 RID: 2281
public class CameraFollowOnVolume : CameraDragonLandVolume
{
	// Token: 0x06004034 RID: 16436 RVA: 0x00114CDC File Offset: 0x00112EDC
	private void Start()
	{
	}

	// Token: 0x06004035 RID: 16437 RVA: 0x00114CE0 File Offset: 0x00112EE0
	public void SetDistance(float distance)
	{
		this._distanceToCamera = distance;
	}

	// Token: 0x06004036 RID: 16438 RVA: 0x00114CEC File Offset: 0x00112EEC
	public float GetDistance()
	{
		return this._distanceToCamera;
	}

	// Token: 0x06004037 RID: 16439 RVA: 0x00114CF4 File Offset: 0x00112EF4
	public Vector3 GetPreviousForwardPoint()
	{
		return this._previousForwardPoint;
	}

	// Token: 0x06004038 RID: 16440 RVA: 0x00114CFC File Offset: 0x00112EFC
	public void OnActivateTrigger()
	{
		this._cFE.ConfigureParameters(this.CameraDistance, this.Elasticity, this.TiltDegrees, this.TimeZoom, base.transform, this.LockZ, this.HeightOffset, this.ElasticityHeight, this.LockX, this.LockY);
	}

	// Token: 0x06004039 RID: 16441 RVA: 0x00114D50 File Offset: 0x00112F50
	public bool GetDragonIsInside()
	{
		return this._dragonIsInside;
	}

	// Token: 0x0600403A RID: 16442 RVA: 0x00114D58 File Offset: 0x00112F58
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._dragonIsInside = true;
			this._cFE = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity);
			this.OnActivateTrigger();
			this._pointOnVolume = PhysicsHelper.DectectVolumeCamera(Camera.main.transform.position, Camera.main.transform.forward);
		}
	}

	// Token: 0x0600403B RID: 16443 RVA: 0x00114DE8 File Offset: 0x00112FE8
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._cFE.SetDistanceInHeightCameraDragon();
			this._dragonIsInside = false;
			this._previousForwardPoint = this._cFE.GetPointForwardToPlayer();
		}
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x00114E4C File Offset: 0x0011304C
	private void OnDrawGizmos()
	{
		Gizmos.DrawSphere(this._pointOnVolume, 0.25f);
	}

	// Token: 0x040032C0 RID: 12992
	public float TiltDegrees = 33f;

	// Token: 0x040032C1 RID: 12993
	public float CameraDistance = 10f;

	// Token: 0x040032C2 RID: 12994
	public bool LockZ;

	// Token: 0x040032C3 RID: 12995
	public bool LockX;

	// Token: 0x040032C4 RID: 12996
	public bool LockY;

	// Token: 0x040032C5 RID: 12997
	public float TimeZoom = 2f;

	// Token: 0x040032C6 RID: 12998
	public float Elasticity = 0.1f;

	// Token: 0x040032C7 RID: 12999
	public float ElasticityHeight = 0.05f;

	// Token: 0x040032C8 RID: 13000
	public float HeightOffset = -1f;

	// Token: 0x040032C9 RID: 13001
	private Vector3 _pointOnVolume = Vector3.zero;

	// Token: 0x040032CA RID: 13002
	private CameraForwardElasticity _cFE;

	// Token: 0x040032CB RID: 13003
	private bool _dragonIsInside;

	// Token: 0x040032CC RID: 13004
	private Vector3 _previousForwardPoint = Vector3.zero;

	// Token: 0x040032CD RID: 13005
	private float _distanceToCamera;
}
