using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000999 RID: 2457
public class ShurikenSamuraiBossBehaviour : EnemyBehavior
{
	// Token: 0x060047F6 RID: 18422 RVA: 0x0013CADC File Offset: 0x0013ACDC
	private void Start()
	{
		this._rigidBody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x060047F7 RID: 18423 RVA: 0x0013CAEC File Offset: 0x0013ACEC
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
	}

	// Token: 0x060047F8 RID: 18424 RVA: 0x0013CAF8 File Offset: 0x0013ACF8
	public void SetParameters(float delayBeforeRotation, float timeRotatingBeforeThrowShuriken, float delayBetweenWaves, float delayBetweenShurikens, float delayBetweenWavesFollowingPlayer, float delayBetweenShurikenFollowingPlayer, int waves, int numberShuriken, int wavesFollowingPlayer, int numberShurikenFollowingPlayer, bool aimPlayer, string nameProjectile, float velocityShuriken, float lifeTimeShuriken, Action callback)
	{
		this._delayBeforeRotation = delayBeforeRotation;
		this._timeRotatingBeforeThrowShuriken = timeRotatingBeforeThrowShuriken;
		this._delayBetweenWaves = delayBetweenWaves;
		this._delayBetweenShurikens = delayBetweenShurikens;
		this._velocityShurikens = velocityShuriken;
		this._lifeTimeShuriken = lifeTimeShuriken;
		this._delayBetweenShurikensFollowingPlayer = delayBetweenShurikenFollowingPlayer;
		this._delayBetweenWavesFollowingPlayer = delayBetweenWavesFollowingPlayer;
		this._wavesFollowingPlayer = wavesFollowingPlayer;
		this._numberShurikenFollowingPlayer = numberShurikenFollowingPlayer;
		this._state = ShurikenSamuraiBossBehaviour.STATE.DELAY_BEFORE_ROTATION;
		this._waves = waves;
		this._numberShuriken = numberShuriken;
		this._nameProjectile = nameProjectile;
		this._currentWaves = 0;
		this._deltaTime = 0f;
		this._callbackEndState = callback;
	}

	// Token: 0x060047F9 RID: 18425 RVA: 0x0013CB8C File Offset: 0x0013AD8C
	public void ResetState()
	{
		this._deltaTime = 0f;
		this._currentWaves = 0;
		this._currentNumShurikenSpawned = 0;
		Vector3 a = this._player.GetDragon().transform.position - base.transform.position;
		a.y = 0f;
		a = a.normalized;
		this._startPositionLookAt = base.transform.position;
		this._endPositionLookAt = this._startPositionLookAt + a * 2f;
		this._endPositionLookAt.y = this._startPositionLookAt.y;
		this._state = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? ShurikenSamuraiBossBehaviour.STATE.LOOK_AT_PLAYER : ShurikenSamuraiBossBehaviour.STATE.DELAY_BEFORE_ROTATION);
		if (this._state == ShurikenSamuraiBossBehaviour.STATE.DELAY_BEFORE_ROTATION)
		{
			this.PreTwistterAnimation();
		}
		else
		{
			this.FreezeContrains((RigidbodyConstraints)80);
			MasterAudio.PlaySoundAndForget("GPBossJump", 1f, null, 0f, null);
		}
	}

	// Token: 0x060047FA RID: 18426 RVA: 0x0013CC84 File Offset: 0x0013AE84
	public void SetHeightPlayer(float height)
	{
		this._heightPlayer = height;
	}

	// Token: 0x060047FB RID: 18427 RVA: 0x0013CC90 File Offset: 0x0013AE90
	public void ChangeThrowShurikens(ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN type)
	{
		this._type = type;
	}

	// Token: 0x060047FC RID: 18428 RVA: 0x0013CC9C File Offset: 0x0013AE9C
	private void PreTwistterAnimation()
	{
		this._behaviorController.SetTriggerAnimator("PreTwistter");
	}

	// Token: 0x060047FD RID: 18429 RVA: 0x0013CCB0 File Offset: 0x0013AEB0
	private void PrepareAttackTargetAnimation()
	{
		this._behaviorController.SetTriggerAnimator("ShootingShuriken");
	}

	// Token: 0x060047FE RID: 18430 RVA: 0x0013CCC4 File Offset: 0x0013AEC4
	private void ResetChargeAttackAnimation()
	{
		this._behaviorController.ResetTriggerAnimator("ShootingShuriken");
	}

	// Token: 0x060047FF RID: 18431 RVA: 0x0013CCD8 File Offset: 0x0013AED8
	private void Update()
	{
		if (!this.IsDragonAlive())
		{
			return;
		}
		switch (this._state)
		{
		case ShurikenSamuraiBossBehaviour.STATE.DELAY_BEFORE_ROTATION:
			this.DelayBeforeRotation();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.FREEZE_CONSTRAINS:
			this.FreezeConstrainsFrame();
			break;
		}
	}

	// Token: 0x06004800 RID: 18432 RVA: 0x0013CD28 File Offset: 0x0013AF28
	private void LoadParticleCharge(bool enabledParticle, float lifeTime)
	{
		if (enabledParticle)
		{
			this.Particle.startLifetime = lifeTime;
			this.Particle.Simulate(0f, true, true);
			this.Particle.Stop(true);
			this.Particle.Clear(true);
			this.Particle.Play(true);
		}
		else
		{
			this.Particle.Stop();
		}
	}

	// Token: 0x06004801 RID: 18433 RVA: 0x0013CD90 File Offset: 0x0013AF90
	private bool IsDragonAlive()
	{
		return this._player.IsValidDragon() && !this._player.GetDragon().GetLifePlayer().Dead;
	}

	// Token: 0x06004802 RID: 18434 RVA: 0x0013CDC8 File Offset: 0x0013AFC8
	private void FixedUpdate()
	{
		switch (this._state)
		{
		case ShurikenSamuraiBossBehaviour.STATE.LOOK_AT_PLAYER:
			this.LookAtPlayer();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.PRE_THROW_SHURIKEN:
			this.DelayBeforeThrowShurikenLookAtPlayer();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.ROTATION_UP:
			this.RotationAccel();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY:
			this.RotationWaitingThrowShuriken();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.THROW_SHURIKEN:
			if (!this.IsDragonAlive())
			{
				return;
			}
			this.ThrowShurikens();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY_BETWEEN_SHURIKEN:
			if (!this.IsDragonAlive())
			{
				return;
			}
			this.RotationDelayBetweenShuriken();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.ROTATION_DOWN:
			this.RotationBrake();
			break;
		case ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY_WAVES:
			if (!this.IsDragonAlive())
			{
				return;
			}
			this.DelayBetweenWaves();
			break;
		}
	}

	// Token: 0x06004803 RID: 18435 RVA: 0x0013CE8C File Offset: 0x0013B08C
	private void LookAtPlayer()
	{
		this._deltaTime += Time.deltaTime;
		this.Rotating(0.5f);
		if (this._deltaTime >= 0.5f)
		{
			this._rigidBody.MovePosition(this._endPositionLookAt);
			this._deltaTime = 0f;
			this._state = ShurikenSamuraiBossBehaviour.STATE.FREEZE_CONSTRAINS;
			this._maxWaves = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._wavesFollowingPlayer : this._waves);
			this._maxShurikens = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._numberShurikenFollowingPlayer : this._numberShuriken);
			this._delayShurikens = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._delayBetweenShurikensFollowingPlayer : this._delayBetweenShurikens);
		}
		else
		{
			Vector3 vector = Vector3.Lerp(this._startPositionLookAt, this._endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, 0.5f));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpExponential(this._deltaTime, 0.5f)) * 2f * Vector3.up;
			this._rigidBody.MovePosition(vector);
		}
	}

	// Token: 0x06004804 RID: 18436 RVA: 0x0013CFB4 File Offset: 0x0013B1B4
	private void FreezeConstrainsFrame()
	{
		this._state = ShurikenSamuraiBossBehaviour.STATE.DELAY_BEFORE_ROTATION;
		this.LookAtPlayerShurikenAnimation(true);
		this.FreezeContrains((RigidbodyConstraints)84);
	}

	// Token: 0x06004805 RID: 18437 RVA: 0x0013CFCC File Offset: 0x0013B1CC
	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		if (this._rigidBody != null)
		{
			this._rigidBody.constraints = constrains;
		}
	}

	// Token: 0x06004806 RID: 18438 RVA: 0x0013CFEC File Offset: 0x0013B1EC
	private void Rotating(float maxTime)
	{
		Vector3 forward = this._player.GetDragon().transform.position - base.transform.position;
		forward.y = 0f;
		forward = forward.normalized;
		Vector3 eulerAngles = Quaternion.Lerp(this._rigidBody.rotation, Quaternion.LookRotation(forward), this._deltaTime / maxTime).eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		this._rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	// Token: 0x06004807 RID: 18439 RVA: 0x0013D084 File Offset: 0x0013B284
	private void CheckAnimationTrigger(float maxTime)
	{
		if (!this._animationTriggered && this._deltaTime >= maxTime * 0.8f)
		{
			this._animationTriggered = true;
			this.PrepareAttackTargetAnimation();
		}
	}

	// Token: 0x06004808 RID: 18440 RVA: 0x0013D0BC File Offset: 0x0013B2BC
	private void ResetAnimationTriggerPreShoot()
	{
		this._animationTriggered = false;
	}

	// Token: 0x06004809 RID: 18441 RVA: 0x0013D0C8 File Offset: 0x0013B2C8
	private void DelayBeforeRotation()
	{
		this._deltaTime += Time.deltaTime;
		this.CheckAnimationTrigger(this._delayBeforeRotation);
		if (this._deltaTime >= this._delayBeforeRotation)
		{
			this.TwisterAnimation(true);
			this.ResetAnimationTriggerPreShoot();
			this._state = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? ShurikenSamuraiBossBehaviour.STATE.PRE_THROW_SHURIKEN : ShurikenSamuraiBossBehaviour.STATE.ROTATION_UP);
			this._deltaTime = 0f;
			this._animationTriggered = false;
			if (this._state == ShurikenSamuraiBossBehaviour.STATE.ROTATION_UP)
			{
				this.LoadParticleCharge(true, this._timeRotatingBeforeThrowShuriken + this._timeRotatingBeforeThrowShuriken / 4f);
				MasterAudio.PlaySoundAndForget("BossShuriknWhirl", 1f, null, 0f, null);
			}
		}
		if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CONSECUTIVE)
		{
			this.LookAtPlayerWalking();
		}
	}

	// Token: 0x0600480A RID: 18442 RVA: 0x0013D194 File Offset: 0x0013B394
	private void DelayBeforeThrowShurikenLookAtPlayer()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 0.5f)
		{
			this._deltaTime = 0f;
			this._state = ShurikenSamuraiBossBehaviour.STATE.THROW_SHURIKEN;
			this.CalculateForward();
			this.ResetChargeAttackAnimation();
		}
	}

	// Token: 0x0600480B RID: 18443 RVA: 0x0013D1E4 File Offset: 0x0013B3E4
	private void LookAtPlayerWalking()
	{
		Vector3 forward = this._player.GetDragon().transform.position - base.transform.position;
		forward.y = 0f;
		forward = forward.normalized;
		this._rigidBody.MoveRotation(Quaternion.Lerp(this._rigidBody.rotation, Quaternion.LookRotation(forward), 0.9f));
	}

	// Token: 0x0600480C RID: 18444 RVA: 0x0013D254 File Offset: 0x0013B454
	private void TwisterAnimation(bool enabledAnimation)
	{
		this._behaviorController.SetBoolAnimator("twistter", enabledAnimation);
	}

	// Token: 0x0600480D RID: 18445 RVA: 0x0013D268 File Offset: 0x0013B468
	private void LookAtPlayerShurikenAnimation(bool enabledAnimation)
	{
		this._behaviorController.SetBoolAnimator("LookAtShooting", enabledAnimation);
	}

	// Token: 0x0600480E RID: 18446 RVA: 0x0013D27C File Offset: 0x0013B47C
	private void RotationAccel()
	{
		if (this._angularAccel < 1f)
		{
			this._angularAccel += Time.deltaTime * 2f;
			this._angularAccel = Mathf.Min(this._angularAccel, 1f);
		}
		this.Rotation();
		if (this._angularAccel >= 1f)
		{
			this._state = ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY;
		}
	}

	// Token: 0x0600480F RID: 18447 RVA: 0x0013D2E4 File Offset: 0x0013B4E4
	private void RotationWaitingThrowShuriken()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeRotatingBeforeThrowShuriken)
		{
			this._deltaTime = 0f;
			this._state = ShurikenSamuraiBossBehaviour.STATE.THROW_SHURIKEN;
			this.CalculateForward();
			this.LoadParticleCharge(false, 0f);
			this._maxWaves = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._wavesFollowingPlayer : this._waves);
			this._maxShurikens = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._numberShurikenFollowingPlayer : this._numberShuriken);
			this._delayShurikens = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._delayBetweenShurikensFollowingPlayer : this._delayBetweenShurikens);
		}
		this.Rotation();
	}

	// Token: 0x06004810 RID: 18448 RVA: 0x0013D3A4 File Offset: 0x0013B5A4
	private void CalculateForward()
	{
		Vector3 a = (!this._player.GetDragon().IsGrounded || this._player.GetDragon().DragonMovementController.GetMovementVector().magnitude <= 0f) ? this._player.GetDragon().transform.position : (this._player.GetDragon().transform.position + this._player.GetDragon().transform.forward * 1.5f);
		this._forwardDirection = a - base.transform.position;
		this._forwardDirection.y = 0f;
		this._forwardDirection = this._forwardDirection.normalized;
	}

	// Token: 0x06004811 RID: 18449 RVA: 0x0013D47C File Offset: 0x0013B67C
	private void ThrowShurikens()
	{
		this._deltaTime = 0f;
		if (this._delayShurikens == 0f)
		{
			this.ThrowAllShurikens();
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPEShuriknSpawn", 1f, null, 0f, null);
			this.ThrowShuriken();
		}
		this._deltaTime = 0f;
		this._currentNumShurikenSpawned++;
		if (this._currentNumShurikenSpawned >= this._maxShurikens)
		{
			this._currentWaves++;
			this._currentNumShurikenSpawned = 0;
			if (this._currentWaves >= this._maxWaves)
			{
				this._state = ShurikenSamuraiBossBehaviour.STATE.ROTATION_DOWN;
				this.LookAtPlayerShurikenAnimation(false);
			}
			else
			{
				this._state = ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY_WAVES;
				this._delayWaves = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? this._delayBetweenWavesFollowingPlayer : this._delayBetweenWaves);
				if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
				{
					this.LoadParticleCharge(true, this._delayBetweenWaves);
				}
			}
		}
		else
		{
			this._state = ShurikenSamuraiBossBehaviour.STATE.ROTATION_DELAY_BETWEEN_SHURIKEN;
		}
		if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
		{
			this.Rotation();
		}
		else
		{
			this.LookAtPlayerWalking();
		}
	}

	// Token: 0x06004812 RID: 18450 RVA: 0x0013D5A4 File Offset: 0x0013B7A4
	public bool SpawnShuriken(int maxShurikens, string nameProjectile)
	{
		nameProjectile = ResourcesFolderPathHelper.GetFullPath(nameProjectile, ResourcesFolderPathHelper.PROJECTILES);
		GenericProjectile component = (UnityEngine.Object.Instantiate(Resources.Load(nameProjectile), base.transform.position - Vector3.up * 1000f, Quaternion.identity) as GameObject).GetComponent<GenericProjectile>();
		component.gameObject.SetActive(false);
		this._projectilesUnused.Add(component);
		return this._projectilesUnused.Count < maxShurikens;
	}

	// Token: 0x06004813 RID: 18451 RVA: 0x0013D620 File Offset: 0x0013B820
	private void DelayBetweenWaves()
	{
		this._deltaTime += Time.deltaTime;
		this.CheckAnimationTrigger(this._delayWaves);
		if (this._deltaTime >= this._delayWaves)
		{
			this._deltaTime = 0f;
			this._state = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? ShurikenSamuraiBossBehaviour.STATE.PRE_THROW_SHURIKEN : ShurikenSamuraiBossBehaviour.STATE.THROW_SHURIKEN);
			this.ResetAnimationTriggerPreShoot();
			if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
			{
				this.LoadParticleCharge(false, 0f);
			}
			this._currentNumShurikenSpawned = 0;
			this.CalculateForward();
		}
		if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
		{
			this.Rotation();
		}
		else
		{
			this.LookAtPlayerWalking();
		}
	}

	// Token: 0x06004814 RID: 18452 RVA: 0x0013D6C8 File Offset: 0x0013B8C8
	private GenericProjectile GetShuriken()
	{
		GenericProjectile genericProjectile;
		if (this._projectilesUnused.Count > 0)
		{
			genericProjectile = this._projectilesUnused[0];
			this._projectilesUnused.Remove(genericProjectile);
			genericProjectile.gameObject.SetActive(true);
		}
		else
		{
			string fullPath = ResourcesFolderPathHelper.GetFullPath(this._nameProjectile, ResourcesFolderPathHelper.PROJECTILES);
			genericProjectile = (UnityEngine.Object.Instantiate(Resources.Load(fullPath)) as GameObject).GetComponent<GenericProjectile>();
		}
		this._projectilesInUse.Add(genericProjectile);
		return genericProjectile;
	}

	// Token: 0x06004815 RID: 18453 RVA: 0x0013D748 File Offset: 0x0013B948
	private void UnusedShuriken(GenericProjectile projectile)
	{
		this._projectilesUnused.Add(projectile);
		projectile.gameObject.SetActive(false);
	}

	// Token: 0x06004816 RID: 18454 RVA: 0x0013D764 File Offset: 0x0013B964
	private void ThrowShuriken()
	{
		GenericProjectile shuriken = this.GetShuriken();
		Vector3 position = base.transform.position;
		position.y = this._heightPlayer + 0.4f;
		shuriken.SetPosition(Quaternion.identity, position);
		shuriken.AliveTime = this._lifeTimeShuriken;
		shuriken.Speed = this._velocityShurikens;
		shuriken.SetCallbackFinish(new GenericProjectile.RemoveProjectile(this.UnusedShuriken));
		shuriken.EulerRotation = Vector3.up * 720f;
		shuriken.DelayToAppearShadow = 0.01f;
		if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
		{
			float angle = 360f * ((float)this._currentNumShurikenSpawned / (float)this._numberShuriken);
			shuriken.Direction = Quaternion.AngleAxis(angle, Vector3.up) * this._forwardDirection;
		}
		else
		{
			Vector3 a = (!this._player.GetDragon().IsGrounded || this._player.GetDragon().DragonMovementController.GetMovementVector().magnitude <= 0f) ? this._player.GetDragon().transform.position : (this._player.GetDragon().transform.position + this._player.GetDragon().transform.forward * 1.5f);
			Vector3 direction = a - base.transform.position;
			direction.y = 0f;
			direction = direction.normalized;
			shuriken.Direction = direction;
		}
	}

	// Token: 0x06004817 RID: 18455 RVA: 0x0013D8F0 File Offset: 0x0013BAF0
	private void ThrowAllShurikens()
	{
		MasterAudio.PlaySoundAndForget("GPEShuriknSpawn", 1f, null, 0f, null);
		for (int i = 0; i < this._numberShuriken; i++)
		{
			this.ThrowShuriken();
			this._currentNumShurikenSpawned++;
		}
	}

	// Token: 0x06004818 RID: 18456 RVA: 0x0013D948 File Offset: 0x0013BB48
	private void Rotation()
	{
		Quaternion rhs = Quaternion.Euler(Vector3.down * 720f * this._angularAccel * Time.deltaTime);
		this._rigidBody.MoveRotation(this._rigidBody.rotation * rhs);
	}

	// Token: 0x06004819 RID: 18457 RVA: 0x0013D99C File Offset: 0x0013BB9C
	private void RotationDelayBetweenShuriken()
	{
		this._deltaTime += Time.deltaTime;
		this.CheckAnimationTrigger(this._delayShurikens);
		if (this._deltaTime >= this._delayShurikens)
		{
			this._deltaTime = 0f;
			this._state = ((this._type != ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE) ? ShurikenSamuraiBossBehaviour.STATE.PRE_THROW_SHURIKEN : ShurikenSamuraiBossBehaviour.STATE.THROW_SHURIKEN);
			this.ResetAnimationTriggerPreShoot();
		}
		if (this._type == ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE)
		{
			this.Rotation();
		}
		else
		{
			this.LookAtPlayerWalking();
		}
	}

	// Token: 0x0600481A RID: 18458 RVA: 0x0013DA20 File Offset: 0x0013BC20
	private void RotationBrake()
	{
		this._deltaTime += Time.deltaTime;
		if (this._angularAccel > 0f)
		{
			this._angularAccel -= Time.deltaTime * 2f;
			this._angularAccel = Mathf.Max(this._angularAccel, 0f);
		}
		this.Rotation();
		if (this._angularAccel <= 0f)
		{
			this.TwisterAnimation(false);
			this.ConfigureLookAtPlayer();
		}
	}

	// Token: 0x0600481B RID: 18459 RVA: 0x0013DAA0 File Offset: 0x0013BCA0
	private void ConfigureLookAtPlayer()
	{
		this._state = ShurikenSamuraiBossBehaviour.STATE.NONE;
		this._deltaTime = 0f;
		if (this._callbackEndState != null)
		{
			this._callbackEndState();
		}
	}

	// Token: 0x040037F1 RID: 14321
	private const float kFactorTimeToThrowAnimationShoot = 0.8f;

	// Token: 0x040037F2 RID: 14322
	private const float kFactorTimeParticle = 4f;

	// Token: 0x040037F3 RID: 14323
	private const float kOffsetHeightParticle = 1.75f;

	// Token: 0x040037F4 RID: 14324
	private const float kSpeedWalking = 0.5f;

	// Token: 0x040037F5 RID: 14325
	private const float kDelayPrepareThrowShuriken = 0.5f;

	// Token: 0x040037F6 RID: 14326
	private const float kOffsetMovementLookAt = 2f;

	// Token: 0x040037F7 RID: 14327
	private const float kRotatingTime = 0.5f;

	// Token: 0x040037F8 RID: 14328
	private const float kHeight = 2f;

	// Token: 0x040037F9 RID: 14329
	private const float kDegrees = 360f;

	// Token: 0x040037FA RID: 14330
	private const float kMaxAngularVelocity = 720f;

	// Token: 0x040037FB RID: 14331
	private const float kMaxAngularVelocityShurikens = 720f;

	// Token: 0x040037FC RID: 14332
	private const float kTimeMaxAngularAccel = 0.5f;

	// Token: 0x040037FD RID: 14333
	private const float kMaxAngularAccel = 1f;

	// Token: 0x040037FE RID: 14334
	private const float kMinAngularAccel = 0f;

	// Token: 0x040037FF RID: 14335
	private const float kTimeFrame = 0.016f;

	// Token: 0x04003800 RID: 14336
	private const float kForwardOffsetPrediction = 1.5f;

	// Token: 0x04003801 RID: 14337
	private const float kOffsetHeight = 0.4f;

	// Token: 0x04003802 RID: 14338
	public ParticleSystem Particle;

	// Token: 0x04003803 RID: 14339
	private float _angularAccel;

	// Token: 0x04003804 RID: 14340
	private float _delayBeforeRotation;

	// Token: 0x04003805 RID: 14341
	private float _timeRotatingBeforeThrowShuriken;

	// Token: 0x04003806 RID: 14342
	private float _delayBetweenWaves;

	// Token: 0x04003807 RID: 14343
	private float _delayBetweenShurikens;

	// Token: 0x04003808 RID: 14344
	private float _delayBetweenShurikensFollowingPlayer;

	// Token: 0x04003809 RID: 14345
	private float _delayBetweenWavesFollowingPlayer;

	// Token: 0x0400380A RID: 14346
	private float _delayWaves;

	// Token: 0x0400380B RID: 14347
	private float _delayShurikens;

	// Token: 0x0400380C RID: 14348
	private float _velocityShurikens;

	// Token: 0x0400380D RID: 14349
	private float _lifeTimeShuriken;

	// Token: 0x0400380E RID: 14350
	private float _deltaTime;

	// Token: 0x0400380F RID: 14351
	private float _heightPlayer;

	// Token: 0x04003810 RID: 14352
	private int _waves;

	// Token: 0x04003811 RID: 14353
	private int _numberShuriken;

	// Token: 0x04003812 RID: 14354
	private int _wavesFollowingPlayer;

	// Token: 0x04003813 RID: 14355
	private int _numberShurikenFollowingPlayer;

	// Token: 0x04003814 RID: 14356
	private int _maxWaves;

	// Token: 0x04003815 RID: 14357
	private int _maxShurikens;

	// Token: 0x04003816 RID: 14358
	private int _currentWaves;

	// Token: 0x04003817 RID: 14359
	private int _currentNumShurikenSpawned;

	// Token: 0x04003818 RID: 14360
	private string _nameProjectile = string.Empty;

	// Token: 0x04003819 RID: 14361
	private bool _animationTriggered;

	// Token: 0x0400381A RID: 14362
	private Vector3 _forwardDirection = Vector3.zero;

	// Token: 0x0400381B RID: 14363
	private Vector3 _startPositionLookAt = Vector3.zero;

	// Token: 0x0400381C RID: 14364
	private Vector3 _endPositionLookAt = Vector3.zero;

	// Token: 0x0400381D RID: 14365
	private ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN _type;

	// Token: 0x0400381E RID: 14366
	private ShurikenSamuraiBossBehaviour.STATE _state;

	// Token: 0x0400381F RID: 14367
	private List<GenericProjectile> _projectilesInUse = new List<GenericProjectile>();

	// Token: 0x04003820 RID: 14368
	private List<GenericProjectile> _projectilesUnused = new List<GenericProjectile>();

	// Token: 0x04003821 RID: 14369
	private Rigidbody _rigidBody;

	// Token: 0x04003822 RID: 14370
	private Action _callbackEndState;

	// Token: 0x0200099A RID: 2458
	private enum STATE
	{
		// Token: 0x04003824 RID: 14372
		NONE,
		// Token: 0x04003825 RID: 14373
		DELAY_BEFORE_ROTATION,
		// Token: 0x04003826 RID: 14374
		LOOK_AT_PLAYER,
		// Token: 0x04003827 RID: 14375
		FREEZE_CONSTRAINS,
		// Token: 0x04003828 RID: 14376
		PRE_THROW_SHURIKEN,
		// Token: 0x04003829 RID: 14377
		ROTATION_UP,
		// Token: 0x0400382A RID: 14378
		ROTATION_DELAY,
		// Token: 0x0400382B RID: 14379
		THROW_SHURIKEN,
		// Token: 0x0400382C RID: 14380
		ROTATION_DELAY_BETWEEN_SHURIKEN,
		// Token: 0x0400382D RID: 14381
		ROTATION_DOWN,
		// Token: 0x0400382E RID: 14382
		ROTATION_DELAY_WAVES
	}

	// Token: 0x0200099B RID: 2459
	public enum TYPE_SHURIKEN
	{
		// Token: 0x04003830 RID: 14384
		CIRCLE,
		// Token: 0x04003831 RID: 14385
		CONSECUTIVE
	}
}
