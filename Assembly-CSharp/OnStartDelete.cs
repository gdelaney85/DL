using System;
using UnityEngine;

// Token: 0x020003AE RID: 942
public class OnStartDelete : MonoBehaviour
{
	// Token: 0x06001F2A RID: 7978 RVA: 0x000941A4 File Offset: 0x000923A4
	private void Start()
	{
		UnityEngine.Object.DestroyObject(base.gameObject);
	}
}
