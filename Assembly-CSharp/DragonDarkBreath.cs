using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009CA RID: 2506
public class DragonDarkBreath : MonoBehaviour
{
	// Token: 0x06004A40 RID: 19008 RVA: 0x0014A694 File Offset: 0x00148894
	private void OnEnable()
	{
		this._enemyDeaths.Clear();
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x0014A6A4 File Offset: 0x001488A4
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
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(2f);
			this._enemyDeaths.Add(component);
		}
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x0014A744 File Offset: 0x00148944
	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	// Token: 0x06004A43 RID: 19011 RVA: 0x0014A790 File Offset: 0x00148990
	public void OnDarkDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x040039EF RID: 14831
	public int AttackPower = 10;

	// Token: 0x040039F0 RID: 14832
	private List<IEnemy> _enemyDeaths = new List<IEnemy>();
}
