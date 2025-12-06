using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000986 RID: 2438
public class MoonBossPassive : EnemyBehavior
{
	// Token: 0x06004773 RID: 18291 RVA: 0x0013970C File Offset: 0x0013790C
	private void Start()
	{
		if (!this._rigidBody)
		{
			this._rigidBody = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x0013972C File Offset: 0x0013792C
	public void SetParameters(int numAsteroidByBurts, float waitTimeBetweenBurst, float timeMinBetweenAsteroid, float timeMaxBetweenAsteroid, float delayTime, float radiusToBreakGround, int numberAsteroids, int numberMaxAsteroids, float percentageAsteroid, float distancePredictionMovement, CoreographyMoonBoss.AddDestroyableGroundCallback callbackDestroyableGround, CoreographyMoonBoss.GetGroundCallback getGroundCallback, CoreographyMoonBoss.GetGroundCallback getGroundForRockCallback, CoreographyMoonBoss.GetSpawnAsteroid getSpawnAsteroidCallback, CoreographyMoonBoss.InstantiateProjectileCallback instantiateProjectileCallback, MoonBoss.CanThrowInvocationAnimation canThrowInvocation, MoonBoss.ActivateAngryStateCallback needActivateBossCallback)
	{
		this._callbackAddDestroyableGround = callbackDestroyableGround;
		this._callbackGetGroundForRock = getGroundForRockCallback;
		this._callbackInstantiateProjectile = instantiateProjectileCallback;
		this._callbackGetGround = getGroundCallback;
		this._callbackGetSpawnAsteroid = getSpawnAsteroidCallback;
		this._canThrowInvocation = canThrowInvocation;
		this._needActivateBossCallback = needActivateBossCallback;
		this._distancePredictionMovement = distancePredictionMovement;
		this._percentageAsteroid = percentageAsteroid;
		this._waitTimeBetweenBurts = waitTimeBetweenBurst;
		this._radiusToBreakGround = radiusToBreakGround;
		this._maxTimeMinBetweenAsteroid = timeMinBetweenAsteroid;
		this._maxTimeMaxBetweenAsteroid = timeMaxBetweenAsteroid;
		this._maxDelayTime = delayTime;
		this._numberAsteroids = numberAsteroids;
		this._numberMaxObjects = numberMaxAsteroids;
		this._numAsteroidByBurts = numAsteroidByBurts;
		this._maxTimeBetweenAsteroid = UnityEngine.Random.Range(this._maxTimeMinBetweenAsteroid, this._maxTimeMaxBetweenAsteroid);
		this.ResetState();
	}

	// Token: 0x06004775 RID: 18293 RVA: 0x001397DC File Offset: 0x001379DC
	public void ResetState()
	{
		if (this._baseEnemy != null && this._baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-borbor");
		}
		this._deltaTime = 0f;
		this._currentAsteroidsThrown = 0;
		this._state = MoonBossPassive.STATE.DELAY;
		this._currentAsteroidsByBurst = 0;
		this.SetSpeedAnimator(2f / this._maxDelayTime);
		this.InitAnimatorAsteroid();
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x0013985C File Offset: 0x00137A5C
	public void CleanAction()
	{
		if (this._state != MoonBossPassive.STATE.DELAY && this._state != MoonBossPassive.STATE.NONE)
		{
			this._state = MoonBossPassive.STATE.NONE;
			this._deltaTime = 0f;
		}
	}

	// Token: 0x06004777 RID: 18295 RVA: 0x00139888 File Offset: 0x00137A88
	private void SetSpeedAnimator(float speed)
	{
		this._behaviorController.SetSpeedAnimator(speed);
	}

	// Token: 0x06004778 RID: 18296 RVA: 0x00139898 File Offset: 0x00137A98
	private void SetAnimatorAsteroid()
	{
		if (this._canThrowInvocation != null && this._canThrowInvocation())
		{
			this.InitAnimatorAsteroid();
		}
	}

	// Token: 0x06004779 RID: 18297 RVA: 0x001398BC File Offset: 0x00137ABC
	private void InitAnimatorAsteroid()
	{
		MasterAudio.PlaySoundAndForget("BossEp10WarmUp", 1f, null, 0f, null);
		this._behaviorController.SetTriggerAnimator("ASTEROIDS");
	}

	// Token: 0x0600477A RID: 18298 RVA: 0x001398F8 File Offset: 0x00137AF8
	private void InitTuntAnimator()
	{
		this._behaviorController.SetTriggerAnimator("TAUNT");
	}

	// Token: 0x0600477B RID: 18299 RVA: 0x0013990C File Offset: 0x00137B0C
	private void Update()
	{
		switch (this._state)
		{
		case MoonBossPassive.STATE.DELAY:
			this.DelayState();
			break;
		case MoonBossPassive.STATE.THROW_ASTEROIDS:
			this.ThrowAsteroid();
			break;
		case MoonBossPassive.STATE.WAITING:
			this.DelayBetweenAsteroids();
			break;
		case MoonBossPassive.STATE.WAITING_BETWEEN_BURST:
			this.DelayBetweenBurst();
			break;
		}
		if (this._state != MoonBossPassive.STATE.NONE)
		{
			this.LookAtPlayer();
		}
	}

	// Token: 0x0600477C RID: 18300 RVA: 0x0013997C File Offset: 0x00137B7C
	private void LookAtPlayer()
	{
		Quaternion b = Quaternion.identity;
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		b = Quaternion.LookRotation(vector.normalized);
		this._rigidBody.MoveRotation(Quaternion.Slerp(this._rigidBody.transform.rotation, b, 0.1f));
	}

	// Token: 0x0600477D RID: 18301 RVA: 0x001399F8 File Offset: 0x00137BF8
	private bool IsDragonAlive()
	{
		return this._player.IsValidDragon() && !this._player.GetDragon().GetLifePlayer().Dead;
	}

	// Token: 0x0600477E RID: 18302 RVA: 0x00139A30 File Offset: 0x00137C30
	private void DelayState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxDelayTime)
		{
			this.SetSpeedAnimator(1f);
			this._deltaTime = 0f;
			this._state = MoonBossPassive.STATE.THROW_ASTEROIDS;
		}
	}

	// Token: 0x0600477F RID: 18303 RVA: 0x00139A80 File Offset: 0x00137C80
	private void DelayBetweenBurst()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._waitTimeBetweenBurts)
		{
			this._deltaTime = 0f;
			this.SetSpeedAnimator(1f);
			this._state = MoonBossPassive.STATE.THROW_ASTEROIDS;
			this._currentAsteroidsByBurst = 0;
			this._maxTimeBetweenAsteroid = UnityEngine.Random.Range(this._maxTimeMinBetweenAsteroid, this._maxTimeMaxBetweenAsteroid);
		}
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x00139AEC File Offset: 0x00137CEC
	private void DelayBetweenAsteroids()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTimeBetweenAsteroid)
		{
			this._deltaTime = 0f;
			this._state = MoonBossPassive.STATE.THROW_ASTEROIDS;
		}
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x00139B24 File Offset: 0x00137D24
	private void ThrowAsteroid()
	{
		MoonBossPassive.THROW_ASTEROID throw_ASTEROID;
		if (this._currentObjectsThrown >= this._numberMaxObjects)
		{
			throw_ASTEROID = ((this._currentAsteroidsThrown >= this._numberAsteroids) ? MoonBossPassive.THROW_ASTEROID.FORCE_ROCK : MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID);
		}
		else
		{
			throw_ASTEROID = ((this._currentAsteroidsThrown < this._numberAsteroids) ? MoonBossPassive.THROW_ASTEROID.RANDOM : MoonBossPassive.THROW_ASTEROID.FORCE_ROCK);
		}
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		GameObject gameObject = dragon.gameObject;
		GameObject gameObject2 = null;
		if (throw_ASTEROID == MoonBossPassive.THROW_ASTEROID.RANDOM)
		{
			UnityEngine.Random.seed = (int)Time.time;
			float num = UnityEngine.Random.Range(0f, 100f);
			if (num / 100f < this._percentageAsteroid)
			{
				throw_ASTEROID = MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID;
			}
			else
			{
				throw_ASTEROID = MoonBossPassive.THROW_ASTEROID.FORCE_ROCK;
			}
		}
		if (throw_ASTEROID == MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID)
		{
			gameObject2 = this._callbackGetGround(gameObject, this._radiusToBreakGround);
			if (gameObject2 != null && this._callbackAddDestroyableGround != null)
			{
				this._currentAsteroidsThrown++;
				this._callbackAddDestroyableGround(gameObject2);
			}
			else
			{
				throw_ASTEROID = this.ThrowRock(ref gameObject2, gameObject);
			}
		}
		else
		{
			throw_ASTEROID = this.ThrowRock(ref gameObject2, gameObject);
		}
		float d = (!dragon.IsGrounded || dragon.DragonMovementController.GetMovementVector().magnitude <= 0f) ? 0f : this._distancePredictionMovement;
		Vector3 vector = gameObject.transform.position + gameObject.transform.forward * d;
		if (!PhysicsHelper.IsGroundCollision(vector, 3f))
		{
			vector = gameObject.transform.position;
		}
		vector = PhysicsHelper.GetGroundCollision(vector, 20f, 10f);
		Vector3 positionEnd = (throw_ASTEROID != MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID && dragon.IsGrounded) ? vector : gameObject2.transform.position;
		if (this._callbackGetSpawnAsteroid != null)
		{
			bool needApplyHeight = throw_ASTEROID != MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID && dragon.IsGrounded;
			this.InstantiateProjectile(throw_ASTEROID == MoonBossPassive.THROW_ASTEROID.FORCE_ASTEROID, needApplyHeight, positionEnd, this._callbackGetSpawnAsteroid(gameObject), gameObject2);
		}
		this._currentObjectsThrown++;
		this._currentAsteroidsByBurst++;
		if (this._currentAsteroidsByBurst >= this._numAsteroidByBurts)
		{
			if (this._needActivateBossCallback == null || !this._needActivateBossCallback())
			{
				this._state = MoonBossPassive.STATE.WAITING_BETWEEN_BURST;
				MasterAudio.PlaySoundAndForget("BossEp10Laugh", 1f, null, 0f, null);
				this.SetSpeedAnimator(2f / this._waitTimeBetweenBurts);
				this.InitTuntAnimator();
			}
			else
			{
				this._state = MoonBossPassive.STATE.NONE;
			}
		}
		else
		{
			this._state = MoonBossPassive.STATE.WAITING;
		}
		this._deltaTime = 0f;
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x00139DD0 File Offset: 0x00137FD0
	private MoonBossPassive.THROW_ASTEROID ThrowRock(ref GameObject ground, GameObject dragon)
	{
		if (this._callbackGetGroundForRock != null)
		{
			ground = this._callbackGetGroundForRock(dragon, 0f);
		}
		return MoonBossPassive.THROW_ASTEROID.FORCE_ROCK;
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x00139DF4 File Offset: 0x00137FF4
	private void InstantiateProjectile(bool isAsteroid, bool needApplyHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy)
	{
		MasterAudio.PlaySoundAndForget("GPBombFall", 1f, null, 0f, null);
		if (this._callbackInstantiateProjectile != null)
		{
			this._callbackInstantiateProjectile(isAsteroid, needApplyHeight, positionEnd, positionStart, groundToDestroy);
		}
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x00139E3C File Offset: 0x0013803C
	public void UnregisterCallbacks()
	{
		this._callbackAddDestroyableGround = null;
		this._callbackGetGround = null;
		this._callbackGetGroundForRock = null;
		this._callbackGetSpawnAsteroid = null;
		this._canThrowInvocation = null;
		this._needActivateBossCallback = null;
	}

	// Token: 0x0400376A RID: 14186
	private const float kOffsetHeight = 10f;

	// Token: 0x0400376B RID: 14187
	private const float kMaxPercentage = 100f;

	// Token: 0x0400376C RID: 14188
	private const float kOffsetRaycast = 3f;

	// Token: 0x0400376D RID: 14189
	private const float kMaxTimeAnimationAsteroid = 2f;

	// Token: 0x0400376E RID: 14190
	private float _deltaTime = 3f;

	// Token: 0x0400376F RID: 14191
	private int _currentAsteroidsThrown;

	// Token: 0x04003770 RID: 14192
	private int _currentObjectsThrown;

	// Token: 0x04003771 RID: 14193
	private int _currentAsteroidsByBurst;

	// Token: 0x04003772 RID: 14194
	private MoonBossPassive.STATE _state;

	// Token: 0x04003773 RID: 14195
	private CoreographyMoonBoss.AddDestroyableGroundCallback _callbackAddDestroyableGround;

	// Token: 0x04003774 RID: 14196
	private CoreographyMoonBoss.InstantiateProjectileCallback _callbackInstantiateProjectile;

	// Token: 0x04003775 RID: 14197
	private CoreographyMoonBoss.GetGroundCallback _callbackGetGround;

	// Token: 0x04003776 RID: 14198
	private CoreographyMoonBoss.GetGroundCallback _callbackGetGroundForRock;

	// Token: 0x04003777 RID: 14199
	private CoreographyMoonBoss.GetSpawnAsteroid _callbackGetSpawnAsteroid;

	// Token: 0x04003778 RID: 14200
	private MoonBoss.CanThrowInvocationAnimation _canThrowInvocation;

	// Token: 0x04003779 RID: 14201
	private MoonBoss.ActivateAngryStateCallback _needActivateBossCallback;

	// Token: 0x0400377A RID: 14202
	private float _maxTimeMinBetweenAsteroid;

	// Token: 0x0400377B RID: 14203
	private float _maxTimeMaxBetweenAsteroid;

	// Token: 0x0400377C RID: 14204
	private float _maxTimeBetweenAsteroid;

	// Token: 0x0400377D RID: 14205
	private float _maxDelayTime;

	// Token: 0x0400377E RID: 14206
	private float _radiusToBreakGround;

	// Token: 0x0400377F RID: 14207
	private float _waitTimeBetweenBurts;

	// Token: 0x04003780 RID: 14208
	private int _numAsteroidByBurts;

	// Token: 0x04003781 RID: 14209
	private int _numberAsteroids = 5;

	// Token: 0x04003782 RID: 14210
	private int _numberMaxObjects = 10;

	// Token: 0x04003783 RID: 14211
	private float _distancePredictionMovement;

	// Token: 0x04003784 RID: 14212
	private float _percentageAsteroid;

	// Token: 0x04003785 RID: 14213
	private Rigidbody _rigidBody;

	// Token: 0x02000987 RID: 2439
	private enum STATE
	{
		// Token: 0x04003787 RID: 14215
		NONE,
		// Token: 0x04003788 RID: 14216
		DELAY,
		// Token: 0x04003789 RID: 14217
		THROW_ASTEROIDS,
		// Token: 0x0400378A RID: 14218
		WAITING,
		// Token: 0x0400378B RID: 14219
		WAITING_BETWEEN_BURST
	}

	// Token: 0x02000988 RID: 2440
	private enum THROW_ASTEROID
	{
		// Token: 0x0400378D RID: 14221
		FORCE_ASTEROID,
		// Token: 0x0400378E RID: 14222
		FORCE_ROCK,
		// Token: 0x0400378F RID: 14223
		RANDOM
	}
}
