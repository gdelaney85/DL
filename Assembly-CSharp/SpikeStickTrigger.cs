using System;
using UnityEngine;

// Token: 0x02000C94 RID: 3220
public class SpikeStickTrigger : MonoBehaviour
{
	// Token: 0x06005FC8 RID: 24520 RVA: 0x001BB644 File Offset: 0x001B9844
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && !other.GetComponent<DragonCharacterController>().GetLifePlayer().Dead && !other.GetComponent<DragonCharacterController>().GetCollisionController().IsInmune)
		{
			Vector3 vector = base.transform.position - IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
			vector.x = 0f;
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(-vector.normalized, 20, "SpikeStickTrigger", false, null);
		}
		else if (other.tag == "Enemy" && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().TakesDamage(20);
		}
	}

	// Token: 0x040050D0 RID: 20688
	private const int kDamage = 20;
}
