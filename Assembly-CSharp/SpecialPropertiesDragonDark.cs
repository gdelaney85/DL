using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A12 RID: 2578
public class SpecialPropertiesDragonDark : ISpecialProperties
{
	// Token: 0x06004CA6 RID: 19622 RVA: 0x0015819C File Offset: 0x0015639C
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.DARK_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x06004CA7 RID: 19623 RVA: 0x001581B4 File Offset: 0x001563B4
	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK_SPECIALATTACK, base.transform.position, LayerMask.NameToLayer("Projectile"));
			gameObject.transform.position = component.Bone.position;
			gameObject.transform.forward = component.transform.forward;
			gameObject.GetComponent<DragonDarkBreath>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonBlizzard", 1f, null, 0f, null);
		}
	}
}
