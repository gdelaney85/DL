using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A1A RID: 2586
public class SpecialPropertiesDragonRockFire : ISpecialProperties
{
	// Token: 0x06004CC9 RID: 19657 RVA: 0x00158D80 File Offset: 0x00156F80
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x06004CCA RID: 19658 RVA: 0x00158DBC File Offset: 0x00156FBC
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_SHOT, position, base.transform.rotation, -1);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOUNCING_FIREBALL, position, base.transform.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<BouncingFireball>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackCommon", 1f, null, 0f, null);
		}
	}
}
