using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A16 RID: 2582
public class SpecialPropertiesDragonMetal : ISpecialProperties
{
	// Token: 0x06004CBA RID: 19642 RVA: 0x001588EC File Offset: 0x00156AEC
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.METAL_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x06004CBB RID: 19643 RVA: 0x00158904 File Offset: 0x00156B04
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_SHOT, position, base.transform.rotation, -1);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.METAL_SPECIALATTACK, position, base.transform.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<MetalBall>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonMetal", 1f, null, 0f, null);
		}
	}
}
