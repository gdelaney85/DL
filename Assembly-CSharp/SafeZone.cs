using System;
using UnityEngine;

// Token: 0x02000C8C RID: 3212
public class SafeZone : MonoBehaviour
{
	// Token: 0x06005F9F RID: 24479 RVA: 0x001BA42C File Offset: 0x001B862C
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
			RaycastHit raycastHit;
			if (Physics.Raycast(other.transform.position, -Vector3.up, out raycastHit, 10f, defaultCollisionLayer))
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(raycastHit.point + Vector3.up * 0.1f);
			}
			else
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(other.transform.position);
			}
		}
	}

	// Token: 0x06005FA0 RID: 24480 RVA: 0x001BA4C4 File Offset: 0x001B86C4
	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
			RaycastHit raycastHit;
			if (Physics.Raycast(other.transform.position, -Vector3.up, out raycastHit, 10f, defaultCollisionLayer))
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(raycastHit.point + Vector3.up * 0.1f);
			}
			else
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(other.transform.position);
			}
		}
	}
}
