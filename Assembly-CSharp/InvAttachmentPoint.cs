using System;
using UnityEngine;

// Token: 0x02000287 RID: 647
[AddComponentMenu("NGUI/Examples/Item Attachment Point")]
public class InvAttachmentPoint : MonoBehaviour
{
	// Token: 0x06001503 RID: 5379 RVA: 0x0004CAC8 File Offset: 0x0004ACC8
	public GameObject Attach(GameObject prefab)
	{
		if (this.mPrefab != prefab)
		{
			this.mPrefab = prefab;
			if (this.mChild != null)
			{
				UnityEngine.Object.Destroy(this.mChild);
			}
			if (this.mPrefab != null)
			{
				Transform transform = base.transform;
				this.mChild = (UnityEngine.Object.Instantiate(this.mPrefab, transform.position, transform.rotation) as GameObject);
				Transform transform2 = this.mChild.transform;
				transform2.parent = transform;
				transform2.localPosition = Vector3.zero;
				transform2.localRotation = Quaternion.identity;
				transform2.localScale = Vector3.one;
			}
		}
		return this.mChild;
	}

	// Token: 0x04000EAE RID: 3758
	public InvBaseItem.Slot slot;

	// Token: 0x04000EAF RID: 3759
	private GameObject mPrefab;

	// Token: 0x04000EB0 RID: 3760
	private GameObject mChild;
}
