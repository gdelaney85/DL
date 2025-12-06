using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009D9 RID: 2521
public class DragonLightRay : MonoBehaviour
{
	// Token: 0x06004A7A RID: 19066 RVA: 0x0014BE88 File Offset: 0x0014A088
	private void OnEnable()
	{
		this._enemyDeaths.Clear();
	}

	// Token: 0x06004A7B RID: 19067 RVA: 0x0014BE98 File Offset: 0x0014A098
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
		if (component && !this._enemyDeaths.Contains(component))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.LIGHT, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(1f);
			this._enemyDeaths.Add(component);
		}
	}

	// Token: 0x06004A7C RID: 19068 RVA: 0x0014BF38 File Offset: 0x0014A138
	public void OnFlameBoxes(Collider other)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.LIGHT, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		other.GetComponentInChildren<Box>().OnHitPlayer(false);
	}

	// Token: 0x06004A7D RID: 19069 RVA: 0x0014BF74 File Offset: 0x0014A174
	public void OnLightDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.LIGHT, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x04003A30 RID: 14896
	public int AttackPower = 10;

	// Token: 0x04003A31 RID: 14897
	private List<IEnemy> _enemyDeaths = new List<IEnemy>();
}
