using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009CF RID: 2511
public class DragonFireball : MonoBehaviour
{
	// Token: 0x06004A50 RID: 19024 RVA: 0x0014AC98 File Offset: 0x00148E98
	private void OnEnable()
	{
		this._enemyDeaths.Clear();
	}

	// Token: 0x06004A51 RID: 19025 RVA: 0x0014ACA8 File Offset: 0x00148EA8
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
		if (component != null && component.GetEnemyType() != EnemyType.KICKING_BOMB && !this._enemyDeaths.Contains(component.gameObject))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.LookRotation(Vector3.up), other.transform, -1);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, other.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(1f);
			this._enemyDeaths.Add(other.gameObject);
		}
	}

	// Token: 0x06004A52 RID: 19026 RVA: 0x0014AD9C File Offset: 0x00148F9C
	public void OnFlameBoxes(Collider other)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.LookRotation(Vector3.up), other.transform, -1);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, other.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
		if (other.GetComponentInChildren<Box>())
		{
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	// Token: 0x06004A53 RID: 19027 RVA: 0x0014AE28 File Offset: 0x00149028
	public void OnFlameDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), destroyableElement.transform, -1);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, destroyableElement.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x040039F8 RID: 14840
	public int AttackPower = 10;

	// Token: 0x040039F9 RID: 14841
	private List<GameObject> _enemyDeaths = new List<GameObject>();
}
