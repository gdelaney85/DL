using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A17 RID: 2583
public class SpecialPropertiesDragonPharaoh : ISpecialProperties
{
	// Token: 0x06004CBD RID: 19645 RVA: 0x001589DC File Offset: 0x00156BDC
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.LIGHT).CreatePool(ParticleManager.MediumPoolSize);
	}

	// Token: 0x06004CBE RID: 19646 RVA: 0x00158A18 File Offset: 0x00156C18
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PHARAOH_SPECIALATTACK, base.transform.position, LayerMask.NameToLayer("Projectile"));
			gameObject.transform.parent = component.Bone;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<DragonLightRay>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonPharaoh", 1f, null, 0f, null);
		}
	}
}
