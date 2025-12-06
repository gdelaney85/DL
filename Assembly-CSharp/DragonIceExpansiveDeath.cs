using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009D3 RID: 2515
public class DragonIceExpansiveDeath : MonoBehaviour
{
	// Token: 0x06004A60 RID: 19040 RVA: 0x0014B238 File Offset: 0x00149438
	private void OnEnable()
	{
		this._enemyHits.Clear();
	}

	// Token: 0x06004A61 RID: 19041 RVA: 0x0014B248 File Offset: 0x00149448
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
		if (component && !this._enemyHits.Contains(component))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(2f);
			this._enemyHits.Add(component);
		}
	}

	// Token: 0x06004A62 RID: 19042 RVA: 0x0014B2E8 File Offset: 0x001494E8
	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	// Token: 0x06004A63 RID: 19043 RVA: 0x0014B334 File Offset: 0x00149534
	public void OnIceDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x04003A09 RID: 14857
	public int AttackPower = 10;

	// Token: 0x04003A0A RID: 14858
	private List<IEnemy> _enemyHits = new List<IEnemy>();
}
