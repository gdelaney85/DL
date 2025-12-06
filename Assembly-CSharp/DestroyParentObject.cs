using System;
using UnityEngine;

// Token: 0x02000C61 RID: 3169
public class DestroyParentObject : MonoBehaviour
{
	// Token: 0x06005ED4 RID: 24276 RVA: 0x001B4A2C File Offset: 0x001B2C2C
	private void Awake()
	{
		Transform parent = base.transform.parent;
		while (base.transform.childCount > 0)
		{
			base.transform.GetChild(0).SetParent(parent);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
