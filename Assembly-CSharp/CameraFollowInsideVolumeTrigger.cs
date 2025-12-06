using System;
using UnityEngine;

// Token: 0x020008E8 RID: 2280
public class CameraFollowInsideVolumeTrigger : CameraDragonLandVolume
{
	// Token: 0x06004030 RID: 16432 RVA: 0x00114BA0 File Offset: 0x00112DA0
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._dragonIsInside = false;
		}
	}

	// Token: 0x06004031 RID: 16433 RVA: 0x00114BE8 File Offset: 0x00112DE8
	public bool IsInside()
	{
		return this._dragonIsInside;
	}

	// Token: 0x06004032 RID: 16434 RVA: 0x00114BF0 File Offset: 0x00112DF0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._dragonIsInside = true;
			CameraFollowInsideVolume cameraFollowInsideVolume = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD) as CameraFollowInsideVolume;
			if (cameraFollowInsideVolume && this._isFirst)
			{
				cameraFollowInsideVolume.SetVolume(this);
				this._isFirst = false;
			}
		}
	}

	// Token: 0x040032BB RID: 12987
	public bool LockY = true;

	// Token: 0x040032BC RID: 12988
	public bool FollowX = true;

	// Token: 0x040032BD RID: 12989
	public float OffsetHeight;

	// Token: 0x040032BE RID: 12990
	private bool _isFirst = true;

	// Token: 0x040032BF RID: 12991
	private bool _dragonIsInside;
}
