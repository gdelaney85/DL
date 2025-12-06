using System;
using UnityEngine;

// Token: 0x02000BDF RID: 3039
public class Obstacle : MonoBehaviour
{
	// Token: 0x06005B57 RID: 23383 RVA: 0x0019F874 File Offset: 0x0019DA74
	protected virtual void PlayerHit(DragonCollisionController player)
	{
	}

	// Token: 0x06005B58 RID: 23384 RVA: 0x0019F878 File Offset: 0x0019DA78
	protected virtual void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCollisionController component = other.GetComponent<DragonCollisionController>();
			if (component && component.HitByTrap(other.transform.position - base.transform.position, this.AttackPower, "Obstacle", false, null))
			{
				this.PlayerHit(component);
			}
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x04004BF1 RID: 19441
	public int AttackPower = 5;
}
