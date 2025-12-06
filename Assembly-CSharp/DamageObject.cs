using System;
using UnityEngine;

// Token: 0x02000CB8 RID: 3256
public class DamageObject : UnsafeMapElement
{
	// Token: 0x06006059 RID: 24665 RVA: 0x001BF5A8 File Offset: 0x001BD7A8
	public virtual void Start()
	{
		GameplayElementsValues.TrapValues trapValues = GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, this.Type.ToString(), base.gameObject.name);
		if (trapValues != null)
		{
			this.AttackPower = trapValues.Damage;
		}
	}

	// Token: 0x0600605A RID: 24666 RVA: 0x001BF604 File Offset: 0x001BD804
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, this.Type.ToString(), false, null);
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x0600605B RID: 24667 RVA: 0x001BF698 File Offset: 0x001BD898
	public override bool IsSafe()
	{
		return false;
	}

	// Token: 0x040051D4 RID: 20948
	public DamageObject.ObstacleType Type;

	// Token: 0x040051D5 RID: 20949
	public int AttackPower = 5;

	// Token: 0x02000CB9 RID: 3257
	public enum ObstacleType
	{
		// Token: 0x040051D7 RID: 20951
		NONE,
		// Token: 0x040051D8 RID: 20952
		SPIKES,
		// Token: 0x040051D9 RID: 20953
		CANNON_BALL,
		// Token: 0x040051DA RID: 20954
		SHMASH_LOG,
		// Token: 0x040051DB RID: 20955
		FIRE_RING,
		// Token: 0x040051DC RID: 20956
		SPIKE_BALL,
		// Token: 0x040051DD RID: 20957
		SPIKE_STICK,
		// Token: 0x040051DE RID: 20958
		TENTACLE,
		// Token: 0x040051DF RID: 20959
		CROSS_FIRE,
		// Token: 0x040051E0 RID: 20960
		CONTINUOUS_DAMAGE
	}
}
