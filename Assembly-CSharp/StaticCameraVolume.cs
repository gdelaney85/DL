using System;
using UnityEngine;

// Token: 0x02000907 RID: 2311
public class StaticCameraVolume : MonoBehaviour
{
	// Token: 0x0600410B RID: 16651 RVA: 0x0011BF28 File Offset: 0x0011A128
	private void OnActivateTrigger()
	{
		this._sC.ConfigureParameters(base.transform.GetChild(0));
	}

	// Token: 0x0600410C RID: 16652 RVA: 0x0011BF44 File Offset: 0x0011A144
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			this._sC = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_HIDDEN_SPACES) as StaticCamera);
			this.OnActivateTrigger();
		}
	}

	// Token: 0x040033EC RID: 13292
	private StaticCamera _sC;
}
