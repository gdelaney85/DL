using System;
using UnityEngine;

// Token: 0x02000BE6 RID: 3046
public class RepelZone : MonoBehaviour
{
	// Token: 0x06005B75 RID: 23413 RVA: 0x0019FB20 File Offset: 0x0019DD20
	private void Update()
	{
		if (this.DisappearIfNull == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005B76 RID: 23414 RVA: 0x0019FB40 File Offset: 0x0019DD40
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Vector3 repelDir = this.RepelTo.transform.position - other.transform.position;
			repelDir.y = 0f;
			repelDir = repelDir.normalized * 20f;
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DragonMovementController.AddRepelDirection(repelDir);
			component.DragonMovementController.SetYSpeed(1f);
			component.DragonMovementController.ResetSpecialAbilities();
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_DiamondSplash"), component.transform.position, Quaternion.LookRotation(Vector3.up)), 2f);
		}
	}

	// Token: 0x04004C0E RID: 19470
	public GameObject RepelTo;

	// Token: 0x04004C0F RID: 19471
	public GameObject DisappearIfNull;
}
