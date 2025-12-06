using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A15 RID: 2581
public class SpecialPropertiesDragonIceCube : ISpecialProperties
{
	// Token: 0x06004CB7 RID: 19639 RVA: 0x0015882C File Offset: 0x00156A2C
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICECUBE_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(ParticleManager.MediumPoolSize);
	}

	// Token: 0x06004CB8 RID: 19640 RVA: 0x00158868 File Offset: 0x00156A68
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICECUBE_SPECIALATTACK, base.transform.position, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<DragonIceExpansiveDeath>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonBlizzard", 1f, null, 0f, null);
		}
	}
}
