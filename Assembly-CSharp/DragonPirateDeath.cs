using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009DB RID: 2523
public class DragonPirateDeath : MonoBehaviour
{
	// Token: 0x06004A81 RID: 19073 RVA: 0x0014C090 File Offset: 0x0014A290
	private void OnEnable()
	{
		this._enemiesHit.Clear();
	}

	// Token: 0x06004A82 RID: 19074 RVA: 0x0014C0A0 File Offset: 0x0014A2A0
	public void OnFlameEnemy(Collider other)
	{
		IEnemy component;
		if (other.GetComponent<EnemyCollision>())
		{
			component = other.transform.parent.GetComponent<IEnemy>();
		}
		else
		{
			component = other.GetComponent<IEnemy>();
		}
		if (component && !this._enemiesHit.Contains(component))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(1f);
			this._enemiesHit.Add(component);
		}
	}

	// Token: 0x06004A83 RID: 19075 RVA: 0x0014C140 File Offset: 0x0014A340
	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	// Token: 0x06004A84 RID: 19076 RVA: 0x0014C18C File Offset: 0x0014A38C
	public void OnIceDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x04003A32 RID: 14898
	public int AttackPower = 10;

	// Token: 0x04003A33 RID: 14899
	private List<IEnemy> _enemiesHit = new List<IEnemy>();
}
