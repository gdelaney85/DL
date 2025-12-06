using System;
using UnityEngine;

// Token: 0x02000CB5 RID: 3253
public class ChangeParentPlayer : MonoBehaviour
{
	// Token: 0x0600604E RID: 24654 RVA: 0x001BF24C File Offset: 0x001BD44C
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = base.transform.parent;
		}
	}

	// Token: 0x0600604F RID: 24655 RVA: 0x001BF280 File Offset: 0x001BD480
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = null;
		}
	}
}
