using System;
using UnityEngine;

// Token: 0x02000BED RID: 3053
public class Teleport : MonoBehaviour
{
	// Token: 0x06005BAA RID: 23466 RVA: 0x001A0DBC File Offset: 0x0019EFBC
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.position = this.TeleportTo.transform.position;
			other.transform.rotation = this.TeleportTo.transform.rotation;
		}
	}

	// Token: 0x04004C3C RID: 19516
	public GameObject TeleportTo;
}
