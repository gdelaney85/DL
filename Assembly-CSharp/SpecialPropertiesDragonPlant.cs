using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A19 RID: 2585
public class SpecialPropertiesDragonPlant : ISpecialProperties
{
	// Token: 0x06004CC3 RID: 19651 RVA: 0x00158BAC File Offset: 0x00156DAC
	private void FixedUpdate()
	{
		if (this._active)
		{
			this._durationCounter += Time.fixedDeltaTime;
			if (this._durationCounter >= 1.15f)
			{
				this._active = false;
			}
		}
	}

	// Token: 0x06004CC4 RID: 19652 RVA: 0x00158BF0 File Offset: 0x00156DF0
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK1).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK2).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x06004CC5 RID: 19653 RVA: 0x00158C2C File Offset: 0x00156E2C
	public override bool CanBeHitByEnemy(IEnemy enemy)
	{
		return !this._active;
	}

	// Token: 0x06004CC6 RID: 19654 RVA: 0x00158C38 File Offset: 0x00156E38
	public override void EnemyHitSpecialAttack(IEnemy enemy)
	{
		enemy.InstantDeath();
		EffectDeathSpecialEarth effectDeathSpecialEarth = enemy.gameObject.AddComponent<EffectDeathSpecialEarth>();
		effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), enemy.gameObject.transform, -1);
	}

	// Token: 0x06004CC7 RID: 19655 RVA: 0x00158CBC File Offset: 0x00156EBC
	public override void PerformSpecialAttack()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PlantSpecialAttackHitBox")) as GameObject;
		gameObject.GetComponent<PlantSpecialAttackHitBox>().SetProperties(1.5f, 0.2f, 0.2f, 3.1f);
		gameObject.transform.position = base.transform.position;
		gameObject.transform.parent = base.transform;
		gameObject.GetComponent<PlantSpecialAttackHitBox>().AttackPower = this._attackPower;
		this._dcc.SetAnimatorTrigger("SpecialAttack");
		MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonPlant", 1f, null, 0f, null);
		this._durationCounter = 0f;
		this._active = true;
	}

	// Token: 0x04003C1B RID: 15387
	private const float Duration = 1.15f;

	// Token: 0x04003C1C RID: 15388
	private bool _active;

	// Token: 0x04003C1D RID: 15389
	private float _durationCounter;
}
