using System;
using UnityEngine;

// Token: 0x02000CAE RID: 3246
public class TutorialTrigger : MonoBehaviour
{
	// Token: 0x06006035 RID: 24629 RVA: 0x001BE6B4 File Offset: 0x001BC8B4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			TutorialController.instance.OnTriggerEvent();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
