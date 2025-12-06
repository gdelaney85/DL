using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009E2 RID: 2530
public class EnemyFrog : IEnemy
{
	// Token: 0x06004AAA RID: 19114 RVA: 0x0014D20C File Offset: 0x0014B40C
	protected override void Awake()
	{
		base.Awake();
	}

	// Token: 0x06004AAB RID: 19115 RVA: 0x0014D214 File Offset: 0x0014B414
	protected override void Start()
	{
		base.Start();
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004AAC RID: 19116 RVA: 0x0014D228 File Offset: 0x0014B428
	protected override void Update()
	{
		base.Update();
		if (!this._dead)
		{
			base.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), 0.1f);
			Vector3 position = base.transform.position;
			if (this.GuardPoint != null)
			{
				position = this.GuardPoint.transform.position;
			}
			if (this._behaviorController.GetCurrentBehavior().CanChangeState())
			{
				float num = Vector3.Distance(position, this._player.GetDragon().transform.position);
				if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive && num < this.AngryDistance)
				{
					this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
				}
				else if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && num > this.PassiveDistance)
				{
					this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
				}
			}
		}
	}

	// Token: 0x06004AAD RID: 19117 RVA: 0x0014D314 File Offset: 0x0014B514
	public override EnemyType GetEnemyType()
	{
		return EnemyType.FROG;
	}

	// Token: 0x06004AAE RID: 19118 RVA: 0x0014D318 File Offset: 0x0014B518
	public override bool SpecialPhysicsCaseCanBeHit()
	{
		float verticalSpeed = this._behaviorController.GetCurrentBehavior().GetVerticalSpeed();
		return verticalSpeed > 0f && base.transform.position.y < this._player.GetDragon().transform.position.y;
	}

	// Token: 0x06004AAF RID: 19119 RVA: 0x0014D378 File Offset: 0x0014B578
	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		if (this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.None && base.CanChangeBehaviourState())
		{
			this._animator.SetTrigger("Attack");
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	// Token: 0x06004AB0 RID: 19120 RVA: 0x0014D3C4 File Offset: 0x0014B5C4
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == IEnemy.Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
			if (this.EnemyVisual)
			{
				SmashEnemy smashEnemy = this.EnemyVisual.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	// Token: 0x06004AB1 RID: 19121 RVA: 0x0014D440 File Offset: 0x0014B640
	protected override void Death()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath", 1f, null, 0f, null);
		int num = UnityEngine.Random.Range(1, 3);
		this._animator.SetBool("Death" + num, true);
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004AB2 RID: 19122 RVA: 0x0014D4B4 File Offset: 0x0014B6B4
	public override string GetEnemyName()
	{
		return "EnemyFrog" + base.GetTierString();
	}

	// Token: 0x06004AB3 RID: 19123 RVA: 0x0014D4C8 File Offset: 0x0014B6C8
	private void OnDrawGizmosSelected()
	{
		Vector3 position = base.transform.position;
		if (this.GuardPoint != null)
		{
			position = this.GuardPoint.transform.position;
		}
		Gizmos.color = new Color(0f, 255f, 0f, 0.25f);
		Gizmos.DrawSphere(position, this.AngryDistance);
		Gizmos.color = new Color(255f, 0f, 0f, 0.25f);
		Gizmos.DrawSphere(position, this.PassiveDistance);
	}

	// Token: 0x04003A63 RID: 14947
	public float AngryDistance = 10f;

	// Token: 0x04003A64 RID: 14948
	public float PassiveDistance = 15f;

	// Token: 0x04003A65 RID: 14949
	public GameObject GuardPoint;

	// Token: 0x04003A66 RID: 14950
	protected Animator _animator;
}
