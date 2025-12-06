using System;
using UnityEngine;

// Token: 0x02000C2A RID: 3114
public class DestroyObject : MonoBehaviour
{
	// Token: 0x06005D32 RID: 23858 RVA: 0x001AADFC File Offset: 0x001A8FFC
	public void DestroyParticle()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
