using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009D1 RID: 2513
public class DragonIceBreath : MonoBehaviour
{
	// Token: 0x06004A58 RID: 19032 RVA: 0x0014AFC0 File Offset: 0x001491C0
	private void OnEnable()
	{
		this._enemyDeaths.Clear();
	}

	// Token: 0x06004A59 RID: 19033 RVA: 0x0014AFD0 File Offset: 0x001491D0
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
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			component.TakesDamage(this.AttackPower);
			component.StunEnemy(2f);
			this._enemyDeaths.Add(component);
		}
	}

	// Token: 0x06004A5A RID: 19034 RVA: 0x0014B070 File Offset: 0x00149270
	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	// Token: 0x06004A5B RID: 19035 RVA: 0x0014B0BC File Offset: 0x001492BC
	public void OnIceDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		destroyableElement.OnHit(base.gameObject);
	}

	// Token: 0x04003A00 RID: 14848
	public int AttackPower = 10;

	// Token: 0x04003A01 RID: 14849
	private List<IEnemy> _enemyDeaths = new List<IEnemy>();
}
