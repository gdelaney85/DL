using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A10 RID: 2576
public class ISpecialProperties : MonoBehaviour
{
	// Token: 0x06004C9A RID: 19610 RVA: 0x00157F18 File Offset: 0x00156118
	public virtual void Start()
	{
		this._dcc = base.GetComponent<DragonCharacterController>();
		if (this._dcc.IsLocalPlayer && UserState.Instance.IsDragonOwned(this._dcc.DragonID))
		{
			this._attackPower = (int)UserState.Instance.GetDragonOwnedById(this._dcc.DragonID).AttackDamage();
		}
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x00157F7C File Offset: 0x0015617C
	public virtual void SetParticles()
	{
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x00157F80 File Offset: 0x00156180
	public virtual bool CanBeHitByEnemy(IEnemy enemy)
	{
		return true;
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x00157F84 File Offset: 0x00156184
	public virtual void EnemyHitSpecialAttack(IEnemy enemy)
	{
	}

	// Token: 0x06004C9E RID: 19614 RVA: 0x00157F88 File Offset: 0x00156188
	public virtual bool CanDestroyObject()
	{
		return false;
	}

	// Token: 0x06004C9F RID: 19615 RVA: 0x00157F8C File Offset: 0x0015618C
	public virtual void PerformSpecialAttack()
	{
	}

	// Token: 0x06004CA0 RID: 19616 RVA: 0x00157F90 File Offset: 0x00156190
	public virtual void ReleaseAttack()
	{
	}

	// Token: 0x06004CA1 RID: 19617 RVA: 0x00157F94 File Offset: 0x00156194
	public virtual void PerformAttackFireball()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_SHOT, position, base.transform.rotation, -1);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL, position, base.transform.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<FireBall>().AttackPower = this._attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackCommon", 1f, null, 0f, null);
		}
	}

	// Token: 0x04003C10 RID: 15376
	protected DragonCharacterController _dcc;

	// Token: 0x04003C11 RID: 15377
	protected int _attackPower = 10;
}
