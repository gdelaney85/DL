using System;
using UnityEngine;

// Token: 0x02000B6C RID: 2924
public class AdjustPlayerToZ : MonoBehaviour
{
	// Token: 0x0600587A RID: 22650 RVA: 0x00191D34 File Offset: 0x0018FF34
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && other.transform.position.z != base.transform.position.z)
		{
			Vector3 position = other.transform.position;
			position.z = base.transform.position.z;
			other.transform.position = position;
		}
	}
}
