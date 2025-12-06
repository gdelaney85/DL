using System;
using UnityEngine;

// Token: 0x02000BFB RID: 3067
public class CameraStartNetwork : MonoBehaviour
{
	// Token: 0x06005C01 RID: 23553 RVA: 0x001A25D0 File Offset: 0x001A07D0
	private void Update()
	{
		if (!this._player)
		{
			this._player = IGameController.IGCInstance.gameObject;
		}
	}

	// Token: 0x06005C02 RID: 23554 RVA: 0x001A2600 File Offset: 0x001A0800
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == this._player && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			CameraHelper.ChangeCameraToThirdCamera();
		}
	}

	// Token: 0x06005C03 RID: 23555 RVA: 0x001A2654 File Offset: 0x001A0854
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == this._player && !Camera.main.GetComponent<CameraOrientativeTrigger>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().changeCameraToOrientativeTrigger();
		}
	}

	// Token: 0x04004C9B RID: 19611
	private GameObject _player;
}
