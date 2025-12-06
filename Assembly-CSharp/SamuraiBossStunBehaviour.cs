using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000997 RID: 2455
public class SamuraiBossStunBehaviour : EnemyBehavior
{
	// Token: 0x060047DB RID: 18395 RVA: 0x0013C16C File Offset: 0x0013A36C
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._rigidBody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x0013C184 File Offset: 0x0013A384
	public void SetParameters(float timeStunned, float timeToJump, float timeRotationToPoint, Vector3 endPoint, SamuraiBossStunBehaviour.CallbackRecoverStun callbackEndStun, SamuraiBoss.SetInvulnerableCallback callbackInvulnerable, Action checkPlayerCallback)
	{
		this._timeStunned = timeStunned;
		this._endPoint = endPoint;
		this._callbackEndStun = callbackEndStun;
		this._timeToJump = timeToJump;
		this._timeRotationToPoint = timeRotationToPoint;
		this._callbackInvulnerable = callbackInvulnerable;
		this._callbackCheckPlayer = checkPlayerCallback;
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x0013C1BC File Offset: 0x0013A3BC
	public void ResetState()
	{
		this._deltaTime = 0f;
		this._startPoint = base.transform.position;
		this._state = SamuraiBossStunBehaviour.STATE.STUNNED;
		this.WakeUp(false);
		if (this._particles == null)
		{
			this._particles = (UnityEngine.Object.Instantiate(Resources.Load("PFX_Stunned"), base.transform.position + base.transform.up * 3.5f, Quaternion.LookRotation(Vector3.up)) as GameObject);
		}
		else
		{
			this._particles.gameObject.SetActive(true);
		}
		this._particles.transform.parent = base.transform;
		this._continueFollowPlayer = true;
		this._heightInPlane = base.transform.position.y;
	}

	// Token: 0x060047DE RID: 18398 RVA: 0x0013C29C File Offset: 0x0013A49C
	public void Hit(Vector3 targetPoint)
	{
		this._endPoint = targetPoint;
		this._continueFollowPlayer = false;
		this._startPoint = base.transform.position;
		this._deltaTime = 0f;
		this._state = SamuraiBossStunBehaviour.STATE.DELAY_BY_HIT;
		this.HitAnimation();
		if (this._particles != null)
		{
			this._particles.gameObject.SetActive(false);
		}
	}

	// Token: 0x060047DF RID: 18399 RVA: 0x0013C304 File Offset: 0x0013A504
	private void HitAnimation()
	{
		this._behaviorController.SetTriggerAnimator("Hit");
		this._behaviorController.ResetTriggerAnimator("Collide");
		this.WakeUp(false);
	}

	// Token: 0x060047E0 RID: 18400 RVA: 0x0013C330 File Offset: 0x0013A530
	private void RestoreHitAnimation()
	{
		this._behaviorController.SetBoolAnimator("Hit", false);
	}

	// Token: 0x060047E1 RID: 18401 RVA: 0x0013C344 File Offset: 0x0013A544
	private void WakeUp(bool enabled)
	{
		this._behaviorController.SetBoolAnimator("WakeUp", enabled);
	}

	// Token: 0x060047E2 RID: 18402 RVA: 0x0013C358 File Offset: 0x0013A558
	private void Update()
	{
		switch (this._state)
		{
		case SamuraiBossStunBehaviour.STATE.STUNNED:
			this.Stunned();
			break;
		case SamuraiBossStunBehaviour.STATE.DELAY_BY_HIT:
			this.DelayByHit();
			break;
		case SamuraiBossStunBehaviour.STATE.DELAY_ANIMATION:
			this.DelayJumping();
			break;
		case SamuraiBossStunBehaviour.STATE.FREEZE_CONSTRAINS:
			this.FreezeContrains();
			break;
		}
	}

	// Token: 0x060047E3 RID: 18403 RVA: 0x0013C3C0 File Offset: 0x0013A5C0
	private bool IsDragonAlive()
	{
		return this._player.IsValidDragon() && !this._player.GetDragon().GetLifePlayer().Dead;
	}

	// Token: 0x060047E4 RID: 18404 RVA: 0x0013C3F8 File Offset: 0x0013A5F8
	private void DelayByHit()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 2f)
		{
			this.RestoreHitAnimation();
			this._deltaTime = 0f;
			this.PrepareToRotate();
		}
	}

	// Token: 0x060047E5 RID: 18405 RVA: 0x0013C434 File Offset: 0x0013A634
	private void LookAtTarget(bool enabled)
	{
		this._behaviorController.SetBoolAnimator("LookAt", enabled);
	}

	// Token: 0x060047E6 RID: 18406 RVA: 0x0013C448 File Offset: 0x0013A648
	private void JumpAnimation(bool enabled)
	{
		this._behaviorController.SetBoolAnimator("JumpIn", enabled);
	}

	// Token: 0x060047E7 RID: 18407 RVA: 0x0013C45C File Offset: 0x0013A65C
	private void FixedUpdate()
	{
		switch (this._state)
		{
		case SamuraiBossStunBehaviour.STATE.ROTATING:
			this.Rotating();
			break;
		case SamuraiBossStunBehaviour.STATE.JUMPING:
			if (!this.IsDragonAlive())
			{
				return;
			}
			this.Jumping();
			break;
		}
	}

	// Token: 0x060047E8 RID: 18408 RVA: 0x0013C4B0 File Offset: 0x0013A6B0
	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		this._rigidBody.constraints = constrains;
	}

	// Token: 0x060047E9 RID: 18409 RVA: 0x0013C4C0 File Offset: 0x0013A6C0
	private void RecoverStunned()
	{
		if (this._particles != null)
		{
			this._particles.gameObject.SetActive(false);
		}
		this.PrepareToRotate();
	}

	// Token: 0x060047EA RID: 18410 RVA: 0x0013C4F8 File Offset: 0x0013A6F8
	private void Stunned()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeStunned)
		{
			if (this._callbackInvulnerable != null)
			{
				this._callbackInvulnerable(true);
			}
			this.WakeUp(true);
			this.RecoverStunned();
		}
	}

	// Token: 0x060047EB RID: 18411 RVA: 0x0013C54C File Offset: 0x0013A74C
	public void UnregisterCallbacks()
	{
		this._callbackInvulnerable = null;
		this._callbackCheckPlayer = null;
	}

	// Token: 0x060047EC RID: 18412 RVA: 0x0013C55C File Offset: 0x0013A75C
	private void PrepareToRotate()
	{
		if (this._callbackInvulnerable != null)
		{
			this._callbackInvulnerable(true);
		}
		this._state = SamuraiBossStunBehaviour.STATE.ROTATING;
		if (this._continueFollowPlayer)
		{
			this.Finish();
		}
		else
		{
			this.LookAtTarget(true);
			this._deltaTime = 0f;
			this._startRotation = base.transform.rotation;
			Vector3 vector = Vector3.zero;
			MasterAudio.PlaySoundAndForget("BossLookAtPlayer", 1f, null, 0f, null);
			this.FreezeContrains((RigidbodyConstraints)80);
			vector = this._endPoint - base.transform.position;
			this._startPositionLookAt = base.transform.position;
			vector.y = 0f;
			vector = vector.normalized;
			this._endPositionLookAt = this._startPositionLookAt + vector * 2f;
			this._endPositionLookAt.y = this._startPositionLookAt.y;
			this._endRotation = Quaternion.LookRotation(vector);
		}
	}

	// Token: 0x060047ED RID: 18413 RVA: 0x0013C668 File Offset: 0x0013A868
	private void DelayJumping()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 0.5f)
		{
			this._deltaTime = 0f;
			this._state = SamuraiBossStunBehaviour.STATE.JUMPING;
			this.FreezeContrains(RigidbodyConstraints.FreezeRotationZ);
			MasterAudio.PlaySoundAndForget("GPBossJump", 1f, null, 0f, null);
		}
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x0013C6D0 File Offset: 0x0013A8D0
	private void SpawnParticleSpash()
	{
		UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f, -1), 2f);
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x0013C714 File Offset: 0x0013A914
	private void Jumping()
	{
		this._deltaTime += Time.deltaTime;
		Vector3 vector = Vector3.zero;
		if (this._deltaTime >= this._timeToJump)
		{
			this.SpawnParticleSpash();
			vector = this._endPoint;
			CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
			MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
			this.JumpAnimation(false);
			if (this._callbackCheckPlayer != null)
			{
				this._callbackCheckPlayer();
			}
			UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f, -1), 2f);
			Vector3 eulerAngles = this._rigidBody.rotation.eulerAngles;
			eulerAngles.x = (eulerAngles.z = 0f);
			this._rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
			this.Finish();
		}
		else
		{
			this.RotationJump();
			vector = Vector3.Lerp(this._startPoint, this._endPoint, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, this._timeToJump));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpExponential(this._deltaTime, this._timeToJump)) * 5f * Vector3.up;
		}
		this._rigidBody.MovePosition(vector);
	}

	// Token: 0x060047F0 RID: 18416 RVA: 0x0013C898 File Offset: 0x0013AA98
	private void RotationJump()
	{
		Quaternion rhs = Quaternion.Euler(Vector3.right * 360f * Time.deltaTime / this._timeToJump);
		this._rigidBody.MoveRotation(this._rigidBody.rotation * rhs);
	}

	// Token: 0x060047F1 RID: 18417 RVA: 0x0013C8EC File Offset: 0x0013AAEC
	private void Rotating()
	{
		this._deltaTime += Time.deltaTime;
		Vector3 vector = Vector3.zero;
		if (this._deltaTime >= this._timeRotationToPoint)
		{
			vector = this._endPositionLookAt;
			this.LookAtTarget(false);
			if (this._continueFollowPlayer)
			{
				this.Finish();
			}
			else
			{
				this._state = SamuraiBossStunBehaviour.STATE.DELAY_ANIMATION;
				this.JumpAnimation(true);
			}
			this._deltaTime = 0f;
		}
		else
		{
			vector = Vector3.Lerp(this._startPositionLookAt, this._endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, this._timeRotationToPoint));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpExponential(this._deltaTime, this._timeRotationToPoint)) * 5f * Vector3.up;
			this._rigidBody.MoveRotation(Quaternion.Lerp(this._startRotation, this._endRotation, this._deltaTime / this._timeRotationToPoint));
		}
		this._rigidBody.MovePosition(vector);
	}

	// Token: 0x060047F2 RID: 18418 RVA: 0x0013C9F0 File Offset: 0x0013ABF0
	private void CheckCorrectHeight()
	{
		Vector3 position = base.transform.position;
		if (Mathf.Abs(position.y - this._heightInPlane) > 0.05f)
		{
			position.y = this._heightInPlane;
			base.transform.position = position;
		}
	}

	// Token: 0x060047F3 RID: 18419 RVA: 0x0013CA40 File Offset: 0x0013AC40
	private void FreezeContrains()
	{
		this.FreezeContrains((RigidbodyConstraints)84);
		this.CheckCorrectHeight();
		if (this._callbackEndStun != null)
		{
			this._callbackEndStun(this._continueFollowPlayer);
		}
	}

	// Token: 0x060047F4 RID: 18420 RVA: 0x0013CA78 File Offset: 0x0013AC78
	private void Finish()
	{
		this._state = SamuraiBossStunBehaviour.STATE.FREEZE_CONSTRAINS;
	}

	// Token: 0x040037CC RID: 14284
	private const float kMaxRotationJump = 360f;

	// Token: 0x040037CD RID: 14285
	private const float kTimeToDestroyParticle = 2f;

	// Token: 0x040037CE RID: 14286
	private const float kOffsetHeightParticle = 0.1f;

	// Token: 0x040037CF RID: 14287
	private const float kHeightParticle = 3.5f;

	// Token: 0x040037D0 RID: 14288
	private const float kTimeShake = 0.2f;

	// Token: 0x040037D1 RID: 14289
	private const float kScalarMovementCamera = 0.4f;

	// Token: 0x040037D2 RID: 14290
	private const float kOffsetMovementLookAt = 2f;

	// Token: 0x040037D3 RID: 14291
	private const float kRelativeErrorHeight = 0.05f;

	// Token: 0x040037D4 RID: 14292
	private const float kDelayByHit = 2f;

	// Token: 0x040037D5 RID: 14293
	private const float kHeight = 5f;

	// Token: 0x040037D6 RID: 14294
	private const float kDelayAnimation = 0.5f;

	// Token: 0x040037D7 RID: 14295
	private float _timeStunned = 3f;

	// Token: 0x040037D8 RID: 14296
	private float _deltaTime;

	// Token: 0x040037D9 RID: 14297
	private float _timeToJump = 3f;

	// Token: 0x040037DA RID: 14298
	private float _timeRotationToPoint = 3f;

	// Token: 0x040037DB RID: 14299
	private bool _continueFollowPlayer = true;

	// Token: 0x040037DC RID: 14300
	private float _heightInPlane;

	// Token: 0x040037DD RID: 14301
	private Vector3 _endPositionLookAt = Vector3.zero;

	// Token: 0x040037DE RID: 14302
	private Vector3 _startPositionLookAt = Vector3.zero;

	// Token: 0x040037DF RID: 14303
	private Vector3 _endPoint = Vector3.zero;

	// Token: 0x040037E0 RID: 14304
	private Vector3 _startPoint = Vector3.zero;

	// Token: 0x040037E1 RID: 14305
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x040037E2 RID: 14306
	private Quaternion _endRotation = Quaternion.identity;

	// Token: 0x040037E3 RID: 14307
	private SamuraiBossStunBehaviour.STATE _state;

	// Token: 0x040037E4 RID: 14308
	private Rigidbody _rigidBody;

	// Token: 0x040037E5 RID: 14309
	private GameObject _particles;

	// Token: 0x040037E6 RID: 14310
	private SamuraiBossStunBehaviour.CallbackRecoverStun _callbackEndStun;

	// Token: 0x040037E7 RID: 14311
	private SamuraiBoss.SetInvulnerableCallback _callbackInvulnerable;

	// Token: 0x040037E8 RID: 14312
	private Action _callbackCheckPlayer;

	// Token: 0x02000998 RID: 2456
	private enum STATE
	{
		// Token: 0x040037EA RID: 14314
		NONE,
		// Token: 0x040037EB RID: 14315
		STUNNED,
		// Token: 0x040037EC RID: 14316
		ROTATING,
		// Token: 0x040037ED RID: 14317
		DELAY_BY_HIT,
		// Token: 0x040037EE RID: 14318
		DELAY_ANIMATION,
		// Token: 0x040037EF RID: 14319
		JUMPING,
		// Token: 0x040037F0 RID: 14320
		FREEZE_CONSTRAINS
	}

	// Token: 0x02000E76 RID: 3702
	// (Invoke) Token: 0x06006F96 RID: 28566
	public delegate void CallbackRecoverStun(bool followPlayer);
}
