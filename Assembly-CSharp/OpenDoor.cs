using System;
using UnityEngine;

// Token: 0x02000CC1 RID: 3265
public class OpenDoor : MonoBehaviour
{
	// Token: 0x06006084 RID: 24708 RVA: 0x001C061C File Offset: 0x001BE81C
	private void OnPositionCamera()
	{
		this._oldPosition = Camera.main.transform;
		Transform transform = base.transform.FindChild("PivotCamera");
		GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
		Camera.main.transform.position = transform.position;
		Camera.main.transform.rotation = transform.rotation;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
	}

	// Token: 0x06006085 RID: 24709 RVA: 0x001C06A0 File Offset: 0x001BE8A0
	private void OnRestoreCamera()
	{
		Camera.main.transform.position = this._oldPosition.position;
		Camera.main.transform.rotation = this._oldPosition.rotation;
		GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("mobile"))
			{
				transform.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x04005214 RID: 21012
	private Transform _oldPosition;
}
