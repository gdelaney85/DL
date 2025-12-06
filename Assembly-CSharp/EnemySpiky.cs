using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009E9 RID: 2537
public class EnemySpiky : IEnemy
{
	// Token: 0x06004AE4 RID: 19172 RVA: 0x0014E8D8 File Offset: 0x0014CAD8
	protected override void Start()
	{
		base.Start();
		this._animator = this.EnemyVisual.GetComponent<Animator>();
		this.UseGravity = true;
	}

	// Token: 0x06004AE5 RID: 19173 RVA: 0x0014E8F8 File Offset: 0x0014CAF8
	public override EnemyType GetEnemyType()
	{
		return EnemyType.SPIKY;
	}

	// Token: 0x06004AE6 RID: 19174 RVA: 0x0014E8FC File Offset: 0x0014CAFC
	protected override void Update()
	{
		base.Update();
		if (!this._dead)
		{
			base.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), 0.075f);
			if (this.Tier == IEnemy.EnemyTier.TBOSS && this._behaviorController.ActiveBehavior != null && this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().IsGrounded && Vector3.Distance(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, base.transform.position) < 20f)
			{
				this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
		}
	}

	// Token: 0x06004AE7 RID: 19175 RVA: 0x0014E9BC File Offset: 0x0014CBBC
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == IEnemy.Hit.PHYSIC)
		{
			base.GetComponent<Collider>().isTrigger = false;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
		}
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	// Token: 0x06004AE8 RID: 19176 RVA: 0x0014EA34 File Offset: 0x0014CC34
	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemySpikyDeath", 1f, null, 0f, null);
		if (this._animator)
		{
			this._animator.SetTrigger("Death");
		}
		if (this._behaviorController)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		}
		UnityEngine.Object.Destroy(this.EnemyVisual.GetComponent<Shadow>());
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x0014EAC4 File Offset: 0x0014CCC4
	public override string GetEnemyName()
	{
		return "EnemySpiky" + base.GetTierString();
	}

	// Token: 0x04003A96 RID: 14998
	private Animator _animator;
}
