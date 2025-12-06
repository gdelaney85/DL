using System;
using UnityEngine;

// Token: 0x02000C62 RID: 3170
public class DestroyableObject : MonoBehaviour
{
	// Token: 0x06005ED6 RID: 24278 RVA: 0x001B4A80 File Offset: 0x001B2C80
	public void OnHit(GameObject target)
	{
		this.Element.OnHit(target);
	}

	// Token: 0x04004F8A RID: 20362
	public Egg Element;
}
