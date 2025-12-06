using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009EB RID: 2539
public class EnemyWalker : IEnemy
{
	// Token: 0x06004AF7 RID: 19191 RVA: 0x0014F41C File Offset: 0x0014D61C
	protected override void Awake()
	{
		base.Awake();
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004AF8 RID: 19192 RVA: 0x0014F430 File Offset: 0x0014D630
	protected override void Start()
	{
		this._usePlayMaker = (base.GetComponent<PlayMakerFSM>() != null && this._behaviorController.ActiveBehavior == null && this._behaviorController.PassiveBehavior == null);
		base.Start();
		this.UseGravity = true;
	}

	// Token: 0x06004AF9 RID: 19193 RVA: 0x0014F48C File Offset: 0x0014D68C
	public override float GetVisionDistance()
	{
		return this.VisionDistance;
	}

	// Token: 0x06004AFA RID: 19194 RVA: 0x0014F494 File Offset: 0x0014D694
	protected override void OnDisable()
	{
		base.OnDisable();
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x0014F49C File Offset: 0x0014D69C
	public override EnemyType GetEnemyType()
	{
		return EnemyType.WALKER;
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x0014F4A0 File Offset: 0x0014D6A0
	protected override void Update()
	{
		base.Update();
		if (!this._dead && IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted && this.CanAffectWater && !this._usePlayMaker && this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.None)
		{
			base.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), 0.1f);
			this._animator.SetFloat("speed", this._behaviorController.GetSpeed());
			if (base.CanChangeBehaviourState())
			{
				if (!this._canGetAngry)
				{
					this._timeCounter += Time.deltaTime;
					if (this._timeCounter > this.TimeIdleAfterHit)
					{
						this._canGetAngry = true;
					}
				}
				for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
				{
					ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
					if (!this._isEnemyAngry && this._canGetAngry && this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
					{
						Vector3 vector = proxyPlayer.GetDragon().transform.position - base.transform.position;
						if (this.VisionDistance > 0f && Vector3.Angle(vector, base.transform.forward) < this.VisionAngle && vector.y <= GameData.Instance.GetGlobalsEnemyByKey("enemy_height_angry", 1.5f) && Vector3.SqrMagnitude(vector) < this.VisionDistance * this.VisionDistance)
						{
							if (this.EnemyMob == null)
							{
								this.SetAngry(proxyPlayer);
							}
							else
							{
								this.CheckStateAngry();
								this._isEnemyAngry = true;
								this.EnemyMob.ChangeMobState(BehaviorController.BehaviorState.Active, proxyPlayer);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004AFD RID: 19197 RVA: 0x0014F688 File Offset: 0x0014D888
	protected override void OnMobActionStart(object sender, OnMobActionStart e)
	{
		base.OnMobActionStart(sender, e);
		BehaviorController.BehaviorState state = e._state;
		if (state == BehaviorController.BehaviorState.Active)
		{
			this.SetAngry(e._dragon);
		}
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x0014F6C4 File Offset: 0x0014D8C4
	protected override void OnMobActionEnd(object sender, OnMobActionEnd e)
	{
		base.OnMobActionEnd(sender, e);
		this._isEnemyAngry = false;
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x0014F6E4 File Offset: 0x0014D8E4
	public override void SetAngry(ProxyPlayer player)
	{
		base.SetAngry(player);
		this.CheckStateAngry();
		if (this._behaviorController.GetCurrentBehavior().ShouldPlaySurpriseAnimation())
		{
			this._animator.SetTrigger("Alert");
		}
	}

	// Token: 0x06004B00 RID: 19200 RVA: 0x0014F724 File Offset: 0x0014D924
	protected virtual void CheckStateAngry()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	// Token: 0x06004B01 RID: 19201 RVA: 0x0014F734 File Offset: 0x0014D934
	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		if (this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.None && base.CanChangeBehaviourState())
		{
			this._animator.SetTrigger("Attack");
			this._canGetAngry = false;
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	// Token: 0x06004B02 RID: 19202 RVA: 0x0014F788 File Offset: 0x0014D988
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == IEnemy.Hit.PHYSIC)
		{
			if (!this._usePlayMaker)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
			}
			if (this.EnemyVisual)
			{
				SmashEnemy smashEnemy = this.EnemyVisual.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	// Token: 0x06004B03 RID: 19203 RVA: 0x0014F810 File Offset: 0x0014DA10
	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath", 1f, null, 0f, null);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		if (this._animator != null)
		{
			this._animator.SetTrigger("Death");
		}
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004B04 RID: 19204 RVA: 0x0014F880 File Offset: 0x0014DA80
	public override string GetEnemyName()
	{
		return "EnemyWalker" + base.GetTierString();
	}

	// Token: 0x06004B05 RID: 19205 RVA: 0x0014F894 File Offset: 0x0014DA94
	protected void OnDrawGizmosSelected()
	{
	}

	// Token: 0x04003AA1 RID: 15009
	private bool _isEnemyAngry;

	// Token: 0x04003AA2 RID: 15010
	protected Animator _animator;

	// Token: 0x04003AA3 RID: 15011
	public float VisionAngle = 90f;

	// Token: 0x04003AA4 RID: 15012
	public float VisionDistance = 7f;

	// Token: 0x04003AA5 RID: 15013
	public float TimeIdleAfterHit = 2f;

	// Token: 0x04003AA6 RID: 15014
	private float _timeCounter;

	// Token: 0x04003AA7 RID: 15015
	private bool _canGetAngry = true;

	// Token: 0x04003AA8 RID: 15016
	private bool _usePlayMaker;
}
