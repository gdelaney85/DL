using System;
using UnityEngine;

// Token: 0x02000C2B RID: 3115
public class DestroyParent : MonoBehaviour
{
	// Token: 0x06005D34 RID: 23860 RVA: 0x001AAE14 File Offset: 0x001A9014
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (this.parentGameObject != null)
			{
				UnityEngine.Object.Destroy(this.parentGameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(base.gameObject.transform.parent.gameObject);
			}
		}
	}

	// Token: 0x04004DFD RID: 19965
	public GameObject parentGameObject;
}
