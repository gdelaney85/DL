using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A11 RID: 2577
public class SpecialPropertiesDragonBlizzard : ISpecialProperties
{
	// Token: 0x06004CA3 RID: 19619 RVA: 0x0015806C File Offset: 0x0015626C
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(ParticleManager.MediumPoolSize);
	}

	// Token: 0x06004CA4 RID: 19620 RVA: 0x001580A8 File Offset: 0x001562A8
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK, position, LayerMask.NameToLayer("Projectile"));
			gameObject.transform.parent = component.Bone;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<DragonIceBreath>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonMetal", 1f, null, 0f, null);
		}
	}
}
