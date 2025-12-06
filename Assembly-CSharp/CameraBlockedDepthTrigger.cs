using System;
using UnityEngine;

// Token: 0x020008DF RID: 2271
public class CameraBlockedDepthTrigger : CameraDragonLandVolume
{
	// Token: 0x06003FDD RID: 16349 RVA: 0x00112B54 File Offset: 0x00110D54
	public void OnActivateTrigger()
	{
		this._cFE.ConfigureParameters(this.CameraDistance, this.Elasticity, this.TiltDegrees, this.TimeZoom, base.transform, this.LockY, this.ElasticityHeight);
	}

	// Token: 0x06003FDE RID: 16350 RVA: 0x00112B98 File Offset: 0x00110D98
	public bool GetDragonIsInside()
	{
		return this._dragonIsInside;
	}

	// Token: 0x06003FDF RID: 16351 RVA: 0x00112BA0 File Offset: 0x00110DA0
	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.CompareTag("Player") && dragon.gameObject == other.gameObject)
		{
			this._dragonIsInside = true;
			this._cFE = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS_BASIC) as CameraRailBasic);
			this.OnActivateTrigger();
		}
	}

	// Token: 0x06003FE0 RID: 16352 RVA: 0x00112C08 File Offset: 0x00110E08
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._dragonIsInside = false;
		}
	}

	// Token: 0x0400326C RID: 12908
	public float TiltDegrees = 33f;

	// Token: 0x0400326D RID: 12909
	public float CameraDistance = 10f;

	// Token: 0x0400326E RID: 12910
	public bool LockY;

	// Token: 0x0400326F RID: 12911
	public float TimeZoom = 2f;

	// Token: 0x04003270 RID: 12912
	public float Elasticity = 0.1f;

	// Token: 0x04003271 RID: 12913
	public float HeightOffset;

	// Token: 0x04003272 RID: 12914
	public float ElasticityHeight = 0.05f;

	// Token: 0x04003273 RID: 12915
	private CameraRailBasic _cFE;

	// Token: 0x04003274 RID: 12916
	private bool _dragonIsInside;
}
