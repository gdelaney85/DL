using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009ED RID: 2541
public class MoonBoss : IEnemy
{
	// Token: 0x170008C6 RID: 2246
	// (get) Token: 0x06004B19 RID: 19225 RVA: 0x00150408 File Offset: 0x0014E608
	private bool IsStunned
	{
		get
		{
			return this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun;
		}
	}

	// Token: 0x06004B1A RID: 19226 RVA: 0x00150418 File Offset: 0x0014E618
	protected override void Start()
	{
		this.EnemyVisual.gameObject.SetActive(false);
		base.Start();
		this._angryMoonBoss = (this._behaviorController.ActiveBehavior as MoonBossActive);
		this._passiveMoonBoss = (this._behaviorController.PassiveBehavior as MoonBossPassive);
		this.HitByPlayerCollider.SetOverrideImpactForce(5f);
		this.mortarRight.AddCallbackFromBoss(new MoonBoss.CheckBlocksCallback(this.CheckBlockMortarBall));
		this.mortarLeft.AddCallbackFromBoss(new MoonBoss.CheckBlocksCallback(this.CheckBlockMortarBall));
		this.Button.SetCallbackAllEventThrown(new MoonBoss.AllEventsThrownCallback(this.EventsThrown), new MoonBoss.CancelActionsBehaviour(this.CancelActions));
	}

	// Token: 0x06004B1B RID: 19227 RVA: 0x001504CC File Offset: 0x0014E6CC
	public void ResetBlockShoot()
	{
		this._blockShoot = false;
	}

	// Token: 0x06004B1C RID: 19228 RVA: 0x001504D8 File Offset: 0x0014E6D8
	private void EventsThrown(bool allEventsThrown)
	{
		this._blockShoot = true;
	}

	// Token: 0x06004B1D RID: 19229 RVA: 0x001504E4 File Offset: 0x0014E6E4
	public void InitParameters(float timeDash, int numberDashes, float timeBetweenDashes, float delayDash, int maxAsteroidByBurst, float waitTimeBetweenBurst, float timeMinBetweenAsteroid, float timeMaxBetweenAsteroid, float delayTime, float radiusToBreakGround, int numberAsteroids, int numberMaxAsteroids, float percentageAsteroid, float distancePrediction, CoreographyMoonBoss.AddDestroyableGroundCallback callbackDestroyableGround, CoreographyMoonBoss.GetGroundCallback getGroundCallback, CoreographyMoonBoss.GetGroundCallback getGroundForRockCallback, CoreographyMoonBoss.GetSpawnAsteroid getSpawnAsteroidCallback, CoreographyMoonBoss.InstantiateProjectileCallback instantiateProjectileCallback, Action callbackIncrementStep)
	{
		this._numDashesByStep = (float)numberDashes;
		this._callbackIncrementStep = callbackIncrementStep;
		this._passiveMoonBoss.SetParameters(maxAsteroidByBurst, waitTimeBetweenBurst, timeMinBetweenAsteroid, timeMaxBetweenAsteroid, delayTime, radiusToBreakGround, numberAsteroids, numberMaxAsteroids, percentageAsteroid, distancePrediction, callbackDestroyableGround, getGroundCallback, getGroundForRockCallback, getSpawnAsteroidCallback, instantiateProjectileCallback, new MoonBoss.CanThrowInvocationAnimation(this.CanThrowAnimationInvocation), new MoonBoss.ActivateAngryStateCallback(this.ActivateAngryState));
		this._angryMoonBoss.InitParameters(timeDash, numberDashes, timeBetweenDashes, delayDash, new Action(this.ChangeToPassive));
	}

	// Token: 0x06004B1E RID: 19230 RVA: 0x00150560 File Offset: 0x0014E760
	private void CancelActions()
	{
		if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
		{
			this._angryMoonBoss.CleanAction();
		}
		else if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
		{
			this._passiveMoonBoss.CleanAction();
		}
	}

	// Token: 0x06004B1F RID: 19231 RVA: 0x001505A0 File Offset: 0x0014E7A0
	private void CheckHitPlayer()
	{
		DragonCharacterController dragon = this._player.GetDragon();
		Vector3 position = dragon.transform.position;
		Vector3 position2 = base.transform.position;
		if (position.y - position2.y < 1f && Vector3.SqrMagnitude(position - position2) < 9f && dragon.PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
		{
			dragon.GetCollisionController().HitByEnemyProjectile(position - base.transform.position, base.gameObject, this.AttackPower);
		}
	}

	// Token: 0x06004B20 RID: 19232 RVA: 0x00150640 File Offset: 0x0014E840
	private bool ActivateAngryState()
	{
		bool flag = this._numDashesByStep > 0f;
		if (flag)
		{
			this.ChangeToAngry(false);
		}
		return flag;
	}

	// Token: 0x06004B21 RID: 19233 RVA: 0x0015066C File Offset: 0x0014E86C
	public override void TakesDamage(int damage)
	{
	}

	// Token: 0x06004B22 RID: 19234 RVA: 0x00150670 File Offset: 0x0014E870
	public override void StunEnemy(float seconds)
	{
	}

	// Token: 0x06004B23 RID: 19235 RVA: 0x00150674 File Offset: 0x0014E874
	public void Init()
	{
		this.ChangeToPassive();
	}

	// Token: 0x06004B24 RID: 19236 RVA: 0x0015067C File Offset: 0x0014E87C
	private void ChangeToAngry(bool incrementStep)
	{
		if (incrementStep && this._callbackIncrementStep != null)
		{
			this._callbackIncrementStep();
		}
		this._angryMoonBoss.ResetState(incrementStep);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x001506C0 File Offset: 0x0014E8C0
	private void ChangeToPassive()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		this._passiveMoonBoss.ResetState();
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x001506DC File Offset: 0x0014E8DC
	private bool CanThrowAnimationInvocation()
	{
		return !this._disableBlock && !this._blockShoot;
	}

	// Token: 0x06004B27 RID: 19239 RVA: 0x001506F8 File Offset: 0x0014E8F8
	private void CheckBlockMortarBall(GameObject ball)
	{
		if (this._blockShoot)
		{
			this._blockShoot = false;
			if (base.transform.InverseTransformPoint(ball.transform.position).x < 0f)
			{
				this.colliderLeft.gameObject.SetActive(true);
				this._behaviorController.SetSpeedAnimator(1f);
				this._behaviorController.SetTriggerAnimator("SHIELD_L");
			}
			else
			{
				this.colliderRight.gameObject.SetActive(true);
				this._behaviorController.SetSpeedAnimator(1f);
				this._behaviorController.SetTriggerAnimator("SHIELD_R");
			}
			this._disableBlock = true;
		}
	}

	// Token: 0x06004B28 RID: 19240 RVA: 0x001507B0 File Offset: 0x0014E9B0
	private void HitAnimation()
	{
		this._behaviorController.SetSpeedAnimator(1f);
		MasterAudio.PlaySoundAndForget("GPRocketExplosion", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("BossEp10Angry", 1f, null, 0f, null);
		this._behaviorController.SetTriggerAnimator("HIT");
	}

	// Token: 0x06004B29 RID: 19241 RVA: 0x0015081C File Offset: 0x0014EA1C
	protected override void Update()
	{
		if (this._disableBlock)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= 2f)
			{
				this._deltaTime = 0f;
				this._disableBlock = false;
				this.colliderLeft.gameObject.SetActive(false);
				this.colliderRight.gameObject.SetActive(false);
				if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
				{
					this._passiveMoonBoss.ResetState();
				}
			}
		}
	}

	// Token: 0x06004B2A RID: 19242 RVA: 0x001508A8 File Offset: 0x0014EAA8
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit typeHit, int damage)
	{
		if (typeHit == IEnemy.Hit.PROJECTILE && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead)
		{
			base.Damage(damage);
			this.HitAnimation();
			if (!this.IsDead())
			{
				this.ChangeToAngry(true);
			}
			else
			{
				this.Death();
			}
		}
	}

	// Token: 0x06004B2B RID: 19243 RVA: 0x00150904 File Offset: 0x0014EB04
	protected override void Death()
	{
		base.Death();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(true);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		if (this.CinematicEventControllerGO != null)
		{
			CinematicEventController[] components = this.CinematicEventControllerGO.GetComponents<CinematicEventController>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].ForceStartAnimation();
				if (components[i].IsMainCinematic)
				{
					components[i].SetEndCallback(new Action(this.OpenGate));
				}
			}
		}
		else
		{
			this.WaitAndReward();
		}
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x001509A4 File Offset: 0x0014EBA4
	private void OpenGate()
	{
		base.DestroyEnemy();
	}

	// Token: 0x06004B2D RID: 19245 RVA: 0x001509AC File Offset: 0x0014EBAC
	private void WaitAndReward()
	{
		base.StartCoroutine(base.WaitAndRewardAndDestroy(0f));
	}

	// Token: 0x06004B2E RID: 19246 RVA: 0x001509C0 File Offset: 0x0014EBC0
	private void OnDestroy()
	{
		if (this._passiveMoonBoss != null)
		{
			this._passiveMoonBoss.UnregisterCallbacks();
		}
	}

	// Token: 0x04003AB9 RID: 15033
	private const float kScaleShield = 2f;

	// Token: 0x04003ABA RID: 15034
	private const float kOffsetHeight = 1.75f;

	// Token: 0x04003ABB RID: 15035
	private const float kImpactForce = 5f;

	// Token: 0x04003ABC RID: 15036
	private const float kHeightDamage = 1f;

	// Token: 0x04003ABD RID: 15037
	private const float kDistanceDamage = 3f;

	// Token: 0x04003ABE RID: 15038
	private const float kTimeToDisableBlocks = 2f;

	// Token: 0x04003ABF RID: 15039
	public MortarShooter mortarRight;

	// Token: 0x04003AC0 RID: 15040
	public MortarShooter mortarLeft;

	// Token: 0x04003AC1 RID: 15041
	public Collider colliderRight;

	// Token: 0x04003AC2 RID: 15042
	public Collider colliderLeft;

	// Token: 0x04003AC3 RID: 15043
	public GenericButton Button;

	// Token: 0x04003AC4 RID: 15044
	public GameObject CinematicEventControllerGO;

	// Token: 0x04003AC5 RID: 15045
	private MoonBossActive _angryMoonBoss;

	// Token: 0x04003AC6 RID: 15046
	private MoonBossPassive _passiveMoonBoss;

	// Token: 0x04003AC7 RID: 15047
	private Action _callbackIncrementStep;

	// Token: 0x04003AC8 RID: 15048
	private bool _blockShoot;

	// Token: 0x04003AC9 RID: 15049
	private bool _disableBlock;

	// Token: 0x04003ACA RID: 15050
	private float _deltaTime;

	// Token: 0x04003ACB RID: 15051
	private float _numDashesByStep;

	// Token: 0x02000E84 RID: 3716
	// (Invoke) Token: 0x06006FCE RID: 28622
	public delegate void AllEventsThrownCallback(bool allEventsThrown);

	// Token: 0x02000E85 RID: 3717
	// (Invoke) Token: 0x06006FD2 RID: 28626
	public delegate void CancelActionsBehaviour();

	// Token: 0x02000E86 RID: 3718
	// (Invoke) Token: 0x06006FD6 RID: 28630
	public delegate void CheckBlocksCallback(GameObject mortarBall);

	// Token: 0x02000E87 RID: 3719
	// (Invoke) Token: 0x06006FDA RID: 28634
	public delegate bool ActivateAngryStateCallback();

	// Token: 0x02000E88 RID: 3720
	// (Invoke) Token: 0x06006FDE RID: 28638
	public delegate bool CanThrowInvocationAnimation();
}
