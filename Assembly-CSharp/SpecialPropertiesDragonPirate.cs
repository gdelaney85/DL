using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A18 RID: 2584
public class SpecialPropertiesDragonPirate : ISpecialProperties
{
	// Token: 0x06004CC0 RID: 19648 RVA: 0x00158AE0 File Offset: 0x00156CE0
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PIRATE).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.SPAWN).CreatePool(ParticleManager.MediumPoolSize);
	}

	// Token: 0x06004CC1 RID: 19649 RVA: 0x00158B1C File Offset: 0x00156D1C
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PIRATE, component.Bone.position, component.Bone.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponentInChildren<DragonPirateDeath>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonPirate", 1f, null, 0f, null);
		}
	}
}
