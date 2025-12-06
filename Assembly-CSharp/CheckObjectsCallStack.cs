using System;
using UnityEngine;

// Token: 0x02000DBA RID: 3514
public class CheckObjectsCallStack : MonoBehaviour
{
	// Token: 0x06006B7D RID: 27517 RVA: 0x001F71F0 File Offset: 0x001F53F0
	private void OnEnable()
	{
		Debug.Log("ENABLE: " + base.gameObject.name, this);
	}

	// Token: 0x06006B7E RID: 27518 RVA: 0x001F7210 File Offset: 0x001F5410
	private void OnDisable()
	{
		Debug.Log("DISABLE: " + base.gameObject.name, this);
	}

	// Token: 0x06006B7F RID: 27519 RVA: 0x001F7230 File Offset: 0x001F5430
	private void OnDestroy()
	{
		Debug.Log("Destroy: " + base.transform.parent.name);
		Debug.Log("DESTROY: " + base.gameObject.name, this);
	}
}
