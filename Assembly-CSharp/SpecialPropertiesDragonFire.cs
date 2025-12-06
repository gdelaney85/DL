using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A14 RID: 2580
public class SpecialPropertiesDragonFire : ISpecialProperties
{
	// Token: 0x06004CB3 RID: 19635 RVA: 0x001586F0 File Offset: 0x001568F0
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME_BIG).CreatePool(ParticleManager.MediumPoolSize);
	}

	// Token: 0x06004CB4 RID: 19636 RVA: 0x00158728 File Offset: 0x00156928
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			this._particleFire = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME, base.transform.position, component.Bone, LayerMask.NameToLayer("Projectile"));
			this._particleFire.transform.localPosition = Vector3.zero;
			this._particleFire.transform.localRotation = Quaternion.identity;
			this._particleFire.transform.localScale = Vector3.one;
			this._particleFire.GetComponent<DragonFireball>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonFire", 1f, null, 0f, null);
		}
	}

	// Token: 0x06004CB5 RID: 19637 RVA: 0x001587F4 File Offset: 0x001569F4
	public override void ReleaseAttack()
	{
		if (this._particleFire != null && this._particleFire.activeSelf)
		{
			this._particleFire.SetActive(false);
		}
	}

	// Token: 0x04003C1A RID: 15386
	private GameObject _particleFire;
}
