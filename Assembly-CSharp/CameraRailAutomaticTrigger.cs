using System;
using UnityEngine;

// Token: 0x020008F0 RID: 2288
public class CameraRailAutomaticTrigger : CameraDragonLandVolume
{
	// Token: 0x0600409F RID: 16543 RVA: 0x0011887C File Offset: 0x00116A7C
	private void Start()
	{
	}

	// Token: 0x060040A0 RID: 16544 RVA: 0x00118880 File Offset: 0x00116A80
	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.CompareTag("Player") && dragon.gameObject == other.gameObject)
		{
			this._cOTA = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO) as CameraRailAutomatic);
			this.OnActivateTrigger(dragon);
		}
	}

	// Token: 0x060040A1 RID: 16545 RVA: 0x001188E0 File Offset: 0x00116AE0
	private void OnActivateTrigger(DragonCharacterController dcc)
	{
		IGameController.IGCInstance.RestartController.RotationDefaultCamera = this.Route.rotation;
		this._cOTA.ConfigureParameters(this.Route, this.ElasticityCamera, Camera.main.transform, this.TimeBetweenNodes);
		this._cOTA.ConfigureDeadZones(this.LeftDead, this.UpDead, this.RightDead, this.DownDead);
	}

	// Token: 0x0400334D RID: 13133
	public float TimeBetweenNodes = 5f;

	// Token: 0x0400334E RID: 13134
	public Transform Route;

	// Token: 0x0400334F RID: 13135
	public float ElasticityCamera = 0.01f;

	// Token: 0x04003350 RID: 13136
	public bool LeftDead = true;

	// Token: 0x04003351 RID: 13137
	public bool UpDead;

	// Token: 0x04003352 RID: 13138
	public bool DownDead;

	// Token: 0x04003353 RID: 13139
	public bool RightDead;

	// Token: 0x04003354 RID: 13140
	private CameraRailAutomatic _cOTA;
}
