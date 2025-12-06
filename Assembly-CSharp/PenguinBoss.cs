using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009EE RID: 2542
public class PenguinBoss : IEnemy
{
	// Token: 0x170008C7 RID: 2247
	// (get) Token: 0x06004B30 RID: 19248 RVA: 0x00150A08 File Offset: 0x0014EC08
	private bool IsStunned
	{
		get
		{
			return this._angryPenguin.StateBoss == AngryPenguinBossBehaviour.State.STUNNED;
		}
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x00150A18 File Offset: 0x0014EC18
	protected override void Start()
	{
		this._animator = base.GetComponentInChildren<Animator>();
		base.Start();
		this._angryPenguin = (this._behaviorController.ActiveBehavior as AngryPenguinBossBehaviour);
	}

	// Token: 0x06004B32 RID: 19250 RVA: 0x00150A50 File Offset: 0x0014EC50
	public void InitCallbacks(Action callbackAppearEggs, CoreographyPenguin.BreakEggs eggsBroken, Action callbackIncrementStep, Action cleanAllObjects, CoreographyPenguin.CallbackBombDestroy callbackDestroyBomb)
	{
		this._allEggsBroken = eggsBroken;
		callbackAppearEggs = (Action)Delegate.Combine(callbackAppearEggs, new Action(this.CheckHitPlayer));
		this._angryPenguin.SetCallbackAfterJumping(callbackAppearEggs);
		this._callbackIncrementStep = callbackIncrementStep;
		this._cleanAllObjects = cleanAllObjects;
		this._callbackDestroyBomb = callbackDestroyBomb;
	}

	// Token: 0x06004B33 RID: 19251 RVA: 0x00150AA0 File Offset: 0x0014ECA0
	private void CheckHitPlayer()
	{
		ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
		Vector3 position = playerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = base.transform.position;
		if (position.y - position2.y < this._heightDamage && Vector3.SqrMagnitude(position - position2) < this._distanceDamage * this._distanceDamage && playerControllerProxyRef.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
		{
			playerControllerProxyRef.GetDragon().GetCollisionController().HitByEnemyProjectile(playerControllerProxyRef.GetDragon().transform.position - base.transform.position, base.gameObject, this.AttackPower);
		}
	}

	// Token: 0x06004B34 RID: 19252 RVA: 0x00150B64 File Offset: 0x0014ED64
	public void InitParameters(float accelTime, float chaseSpeed, float maxRotation, float maxTimeStunned, float delayAppearEggs, int stepEnemy, float distanceDamage, float heightDamage, float forceImpact)
	{
		this._delayAppearEggs = delayAppearEggs;
		this._distanceDamage = distanceDamage;
		this._heightDamage = heightDamage;
		this._angryPenguin.SetParameters(accelTime, chaseSpeed, maxRotation, maxTimeStunned, stepEnemy);
		this.HitByPlayerCollider.SetOverrideImpactForce(forceImpact);
	}

	// Token: 0x06004B35 RID: 19253 RVA: 0x00150BA0 File Offset: 0x0014EDA0
	public void NeedRespawn()
	{
		this._needRespawnEggs = true;
	}

	// Token: 0x06004B36 RID: 19254 RVA: 0x00150BAC File Offset: 0x0014EDAC
	public bool CanDestroyEgg()
	{
		return this._angryPenguin.CanDestroyEggs;
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x00150BBC File Offset: 0x0014EDBC
	private void Stun()
	{
		this._angryPenguin.Stunned();
		this._needRespawnEggs = false;
		this._deltaTime = 0f;
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_Stunned_bosses"), base.transform.position + base.transform.up * 7f, Quaternion.LookRotation(Vector3.up)), 2f);
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x00150C30 File Offset: 0x0014EE30
	public override void TakesDamage(int damage)
	{
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x00150C34 File Offset: 0x0014EE34
	private void CheckStepBoss()
	{
		if (this._callbackIncrementStep != null)
		{
			this._callbackIncrementStep();
		}
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x00150C4C File Offset: 0x0014EE4C
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit typeHit, int damage)
	{
		if (typeHit == IEnemy.Hit.KICKING_BOMB)
		{
			base.Damage(damage);
			if (!this.IsDead())
			{
				MasterAudio.PlaySoundAndForget("BossDizzy", 1f, null, 0f, null);
				this.CheckStepBoss();
				this.Stun();
			}
			else
			{
				MasterAudio.PlaySoundAndForget("GPEnemyPenguinDie", 1f, null, 0f, null);
				this.Death();
			}
		}
	}

	// Token: 0x06004B3B RID: 19259 RVA: 0x00150CC8 File Offset: 0x0014EEC8
	protected override void Death()
	{
		base.Death();
		if (this._cleanAllObjects != null)
		{
			this._cleanAllObjects();
		}
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this._animator.SetBool("dead", true);
		this._animator.SetTrigger("Death");
		this._animator.ResetTrigger("Alive");
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004B3C RID: 19260 RVA: 0x00150D40 File Offset: 0x0014EF40
	public bool BreakEgg(EggPenguin egg)
	{
		if (this._allEggsBroken(egg) && !this.IsStunned)
		{
			this.RespawnEggs();
		}
		return true;
	}

	// Token: 0x06004B3D RID: 19261 RVA: 0x00150D68 File Offset: 0x0014EF68
	private void RespawnEggs()
	{
		if (this._cleanAllObjects != null)
		{
			this._cleanAllObjects();
		}
		this._needRespawnEggs = true;
		this._angryPenguin.ChangeAnimation("Search");
		this._angryPenguin.ChangeState(AngryPenguinBossBehaviour.State.IDLE);
		this._deltaTime = 0f;
	}

	// Token: 0x06004B3E RID: 19262 RVA: 0x00150DBC File Offset: 0x0014EFBC
	public bool DecrementBomb(EnemyKickingBomb bomb)
	{
		if (this._callbackDestroyBomb != null && this._callbackDestroyBomb(bomb) && !this.IsStunned)
		{
			this.RespawnEggs();
		}
		return true;
	}

	// Token: 0x06004B3F RID: 19263 RVA: 0x00150DF8 File Offset: 0x0014EFF8
	protected override void Update()
	{
		if (this._needRespawnEggs)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this._delayAppearEggs || this._firstRespawn)
			{
				if (this._firstRespawn)
				{
					this._angryPenguin.ChangeState(AngryPenguinBossBehaviour.State.JUMPING_PREPARING);
				}
				else
				{
					this._angryPenguin.ChangeStateWaiting(AngryPenguinBossBehaviour.State.JUMPING_PREPARING, true);
				}
				this._firstRespawn = false;
				this._needRespawnEggs = false;
				this._deltaTime = 0f;
			}
		}
		base.Update();
	}

	// Token: 0x06004B40 RID: 19264 RVA: 0x00150E88 File Offset: 0x0014F088
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.CompareTag("Enemy"))
		{
			IEnemy component = collision.collider.GetComponent<IEnemy>();
			if (component && component.GetEnemyType() != EnemyType.KICKING_BOMB && component.Tier != IEnemy.EnemyTier.TBOSS)
			{
				component.InstantDeath();
				Rigidbody component2 = component.GetComponent<Rigidbody>();
				if (component2 != null)
				{
					component2.detectCollisions = false;
				}
				EffectDeathSpecialEarth effectDeathSpecialEarth = component.gameObject.AddComponent<EffectDeathSpecialEarth>();
				effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
			}
			else if (component && component.GetEnemyType() == EnemyType.KICKING_BOMB)
			{
				EnemyKickingBomb enemyKickingBomb = component as EnemyKickingBomb;
				if (enemyKickingBomb.IsInMovement)
				{
					enemyKickingBomb.Explosion();
				}
			}
		}
	}

	// Token: 0x04003ACC RID: 15052
	private CoreographyPenguin.BreakEggs _allEggsBroken;

	// Token: 0x04003ACD RID: 15053
	private CoreographyPenguin.CallbackBombDestroy _callbackDestroyBomb;

	// Token: 0x04003ACE RID: 15054
	private Action _cleanAllObjects;

	// Token: 0x04003ACF RID: 15055
	private Action _callbackIncrementStep;

	// Token: 0x04003AD0 RID: 15056
	private bool _needRespawnEggs;

	// Token: 0x04003AD1 RID: 15057
	private float _heightDamage = 2f;

	// Token: 0x04003AD2 RID: 15058
	private float _distanceDamage = 2f;

	// Token: 0x04003AD3 RID: 15059
	private float _delayAppearEggs;

	// Token: 0x04003AD4 RID: 15060
	private float _deltaTime;

	// Token: 0x04003AD5 RID: 15061
	private bool _firstRespawn = true;

	// Token: 0x04003AD6 RID: 15062
	private Animator _animator;

	// Token: 0x04003AD7 RID: 15063
	private AngryPenguinBossBehaviour _angryPenguin;

	// Token: 0x02000E89 RID: 3721
	// (Invoke) Token: 0x06006FE2 RID: 28642
	public delegate bool BossCanDestroyEgg();
}
