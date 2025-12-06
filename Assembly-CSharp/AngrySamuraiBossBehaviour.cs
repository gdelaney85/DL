using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000964 RID: 2404
public class AngrySamuraiBossBehaviour : EnemyBehavior
{
	// Token: 0x17000896 RID: 2198
	// (get) Token: 0x06004658 RID: 18008 RVA: 0x0013305C File Offset: 0x0013125C
	private bool IsEnemyPaused
	{
		get
		{
			return IGameController.GameTimeScale == 0f;
		}
	}

	// Token: 0x06004659 RID: 18009 RVA: 0x0013306C File Offset: 0x0013126C
	private void Start()
	{
		if (!this._rigidBody)
		{
			this._rigidBody = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x0600465A RID: 18010 RVA: 0x0013308C File Offset: 0x0013128C
	public void SetParameters(float accelTime, float chaseSpeed, float maxRotation, float timeFollowPlayer, float prechargeTime, float timeToLookAtPlayer, Action callbackHitWall)
	{
		this._accelTime = accelTime;
		this._chaseSpeed = chaseSpeed;
		this._maxRotation = maxRotation;
		this._timeFollowPlayer = timeFollowPlayer;
		this._callbackHitWall = callbackHitWall;
		this._timeToLookAtPlayer = timeToLookAtPlayer;
		this._prechargeTime = prechargeTime;
	}

	// Token: 0x0600465B RID: 18011 RVA: 0x001330C4 File Offset: 0x001312C4
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		if (this._baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-ninja");
		}
		this.Idle();
	}

	// Token: 0x0600465C RID: 18012 RVA: 0x00133114 File Offset: 0x00131314
	public void SetParameters(float accelTime, float chaseSpeed)
	{
		this._accelTime = accelTime;
		this._chaseSpeed = chaseSpeed;
	}

	// Token: 0x0600465D RID: 18013 RVA: 0x00133124 File Offset: 0x00131324
	public void ResetState()
	{
		if (!this._rigidBody)
		{
			this._rigidBody = base.GetComponent<Rigidbody>();
		}
		this._timeCounter = 0f;
		this._deltaTimeFollowingPlayer = 0f;
		Vector3 a = this._player.GetDragon().transform.position - base.transform.position;
		a.y = 0f;
		a = a.normalized;
		this._movement = a * this.CurrentSpeed();
		this._state = AngrySamuraiBossBehaviour.STATE.LOOK_AT_PLAYER;
		this.LookAtTarget(true);
		MasterAudio.PlaySoundAndForget("BossLookAtPlayer", 1f, null, 0f, null);
		Vector3 a2 = this._player.GetDragon().transform.position - base.transform.position;
		a2.y = 0f;
		a2 = a2.normalized;
		this._startPositionLookAt = base.transform.position;
		this._endPositionLookAt = this._startPositionLookAt + a2 * 0f;
		this._endPositionLookAt.y = this._startPositionLookAt.y;
		this.FreezeContrains((RigidbodyConstraints)80);
	}

	// Token: 0x0600465E RID: 18014 RVA: 0x00133260 File Offset: 0x00131460
	public override float GetSpeed()
	{
		return this.CurrentSpeed();
	}

	// Token: 0x0600465F RID: 18015 RVA: 0x00133268 File Offset: 0x00131468
	protected float CurrentSpeed()
	{
		float num = 1f;
		if (this._timeCounter < this._accelTime)
		{
			num = Mathf.Lerp(0f, 1f, this._timeCounter / this._accelTime * (this._timeCounter / this._accelTime));
		}
		return this._chaseSpeed * num;
	}

	// Token: 0x06004660 RID: 18016 RVA: 0x001332C0 File Offset: 0x001314C0
	private void UpdateMovement()
	{
		if (this._player == null || this._player.GetDragon() == null)
		{
			return;
		}
		this._deltaTimeFollowingPlayer += Time.deltaTime;
		if (this._deltaTimeFollowingPlayer >= this._timeFollowPlayer)
		{
			this.UpdateRotationForward();
		}
		else
		{
			this.UpdateRotationFollowPlayer();
		}
	}

	// Token: 0x06004661 RID: 18017 RVA: 0x00133324 File Offset: 0x00131524
	private bool IsDragonAlive()
	{
		return this._player.IsValidDragon() && !this._player.GetDragon().GetLifePlayer().Dead;
	}

	// Token: 0x06004662 RID: 18018 RVA: 0x0013335C File Offset: 0x0013155C
	private void UpdateRotationForward()
	{
		Vector3 forward = base.transform.forward;
		this._movement = forward * this.CurrentSpeed();
	}

	// Token: 0x06004663 RID: 18019 RVA: 0x00133388 File Offset: 0x00131588
	private void UpdateRotationFollowPlayer()
	{
		Vector3 movement = this._movement;
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(movement, vector);
		if (num > this._maxRotation)
		{
			this._movement = Vector3.Lerp(movement.normalized, vector, this._maxRotation / num).normalized * this.CurrentSpeed();
		}
		else
		{
			this._movement = vector * this.CurrentSpeed();
		}
	}

	// Token: 0x06004664 RID: 18020 RVA: 0x00133430 File Offset: 0x00131630
	private void ForceRotation()
	{
		Vector3 eulerAngles = this._rigidBody.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		this._rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	// Token: 0x06004665 RID: 18021 RVA: 0x00133480 File Offset: 0x00131680
	private void Rotating(float maxTime)
	{
		Vector3 forward = this._player.GetDragon().transform.position - base.transform.position;
		forward.y = 0f;
		forward = forward.normalized;
		Vector3 eulerAngles = Quaternion.Lerp(this._rigidBody.rotation, Quaternion.LookRotation(forward), this._deltaTime / maxTime).eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		this._rigidBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	// Token: 0x06004666 RID: 18022 RVA: 0x00133518 File Offset: 0x00131718
	private void FixedUpdate()
	{
		switch (this._state)
		{
		case AngrySamuraiBossBehaviour.STATE.LOOK_AT_PLAYER:
			this.LookAtPlayer();
			break;
		case AngrySamuraiBossBehaviour.STATE.FREEZE_CONSTRAINS:
			this.FreezeConstrainsFrame();
			break;
		case AngrySamuraiBossBehaviour.STATE.CHARGING:
			this.Charging();
			break;
		case AngrySamuraiBossBehaviour.STATE.CHARGE:
			this.Following();
			this.ForceRotation();
			break;
		}
	}

	// Token: 0x06004667 RID: 18023 RVA: 0x0013357C File Offset: 0x0013177C
	private void Idle()
	{
		this._behaviorController.SetFloatAnimator("speed", 0f);
	}

	// Token: 0x06004668 RID: 18024 RVA: 0x00133594 File Offset: 0x00131794
	private void Charge()
	{
		this._behaviorController.SetFloatAnimator("speed", this._behaviorController.GetSpeed());
	}

	// Token: 0x06004669 RID: 18025 RVA: 0x001335B4 File Offset: 0x001317B4
	private void ChargingAnimation()
	{
		this._behaviorController.SetTriggerAnimator("PreCharge");
	}

	// Token: 0x0600466A RID: 18026 RVA: 0x001335C8 File Offset: 0x001317C8
	private void LookAtTarget(bool enabled)
	{
		this._behaviorController.SetBoolAnimator("LookAt", enabled);
	}

	// Token: 0x0600466B RID: 18027 RVA: 0x001335DC File Offset: 0x001317DC
	private void CollideWall()
	{
		this._behaviorController.SetTriggerAnimator("Collide");
	}

	// Token: 0x0600466C RID: 18028 RVA: 0x001335F0 File Offset: 0x001317F0
	private void Update()
	{
		AngrySamuraiBossBehaviour.STATE state = this._state;
		if (state == AngrySamuraiBossBehaviour.STATE.CHARGE)
		{
			this.UpdateAudioSteps();
		}
	}

	// Token: 0x0600466D RID: 18029 RVA: 0x0013361C File Offset: 0x0013181C
	private void UpdateAudioSteps()
	{
		this._deltaTimeStepsAudio += Time.deltaTime;
		if (this._deltaTimeStepsAudio >= 0.33f && this.GetSpeed() > 0.5f)
		{
			this._deltaTimeStepsAudio = 0f;
			MasterAudio.PlaySoundAndForget("BossWalk", 1f, null, 0f, null);
		}
	}

	// Token: 0x0600466E RID: 18030 RVA: 0x00133684 File Offset: 0x00131884
	private void LookAtPlayer()
	{
		this._deltaTime += Time.deltaTime;
		this.Rotating(this._timeToLookAtPlayer);
		if (this._deltaTime >= this._timeToLookAtPlayer)
		{
			this._rigidBody.MovePosition(this._endPositionLookAt);
			this._deltaTime = 0f;
			this._state = AngrySamuraiBossBehaviour.STATE.FREEZE_CONSTRAINS;
		}
		else
		{
			Vector3 vector = Vector3.Lerp(this._startPositionLookAt, this._endPositionLookAt, HelperEaseCurves.GetLerpEaseIn(this._deltaTime, this._timeToLookAtPlayer));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpExponential(this._deltaTime, this._timeToLookAtPlayer)) * 2f * Vector3.up;
			this._rigidBody.MovePosition(vector);
		}
	}

	// Token: 0x0600466F RID: 18031 RVA: 0x0013374C File Offset: 0x0013194C
	private void FreezeConstrainsFrame()
	{
		this.FreezeContrains((RigidbodyConstraints)84);
		this._state = AngrySamuraiBossBehaviour.STATE.CHARGING;
		this.LookAtTarget(false);
		this.ChargingAnimation();
	}

	// Token: 0x06004670 RID: 18032 RVA: 0x0013376C File Offset: 0x0013196C
	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		this._rigidBody.constraints = constrains;
	}

	// Token: 0x06004671 RID: 18033 RVA: 0x0013377C File Offset: 0x0013197C
	private void Charging()
	{
		this._deltaTime += Time.deltaTime;
		this.Rotating(this._prechargeTime);
		if (this._deltaTime >= this._prechargeTime)
		{
			this._deltaTime = 0f;
			this._state = AngrySamuraiBossBehaviour.STATE.CHARGE;
		}
	}

	// Token: 0x06004672 RID: 18034 RVA: 0x001337CC File Offset: 0x001319CC
	private void SpawnParticleSpash()
	{
		UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f, -1), 2f);
	}

	// Token: 0x06004673 RID: 18035 RVA: 0x00133810 File Offset: 0x00131A10
	private void Following()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		this.Charge();
		if (!this.IsEnemyPaused)
		{
			this.UpdateMovement();
			vector += this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor();
			this._timeCounter += Time.deltaTime;
			if (PhysicsHelper.HaveTurnAroundByWall(base.transform, 2f))
			{
				this.SpawnParticleSpash();
				MasterAudio.PlaySoundAndForget("BossDizzy", 1f, null, 0f, null);
				MasterAudio.PlaySoundAndForget("BossEp9Stampede", 1f, null, 0f, null);
				this.CollideWall();
				if (CameraController.Instance)
				{
					CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
				}
				this.Idle();
				if (this._callbackHitWall != null)
				{
					this._callbackHitWall();
				}
			}
		}
		this._baseEnemy.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		this._rigidBody.MovePosition(this._rigidBody.position + vector);
	}

	// Token: 0x04003634 RID: 13876
	private const float kTimeToDestroyParticle = 2f;

	// Token: 0x04003635 RID: 13877
	private const float kOffsetHeightParticle = 0.1f;

	// Token: 0x04003636 RID: 13878
	private const float kHeight = 2f;

	// Token: 0x04003637 RID: 13879
	private const float kOffsetRaycastFloor = 2f;

	// Token: 0x04003638 RID: 13880
	private const float kElasticityLookAt = 6.2f;

	// Token: 0x04003639 RID: 13881
	private const float kTimeShake = 0.2f;

	// Token: 0x0400363A RID: 13882
	private const float kScalarMovementCamera = 0.4f;

	// Token: 0x0400363B RID: 13883
	private const float kOffsetMovementLookAt = 0f;

	// Token: 0x0400363C RID: 13884
	private const float kMaxTimeAudioSteps = 0.33f;

	// Token: 0x0400363D RID: 13885
	private const float kMinSpeedToMakeSound = 0.5f;

	// Token: 0x0400363E RID: 13886
	private float _accelTime;

	// Token: 0x0400363F RID: 13887
	private float _chaseSpeed = 2f;

	// Token: 0x04003640 RID: 13888
	private float _prechargeTime = 2f;

	// Token: 0x04003641 RID: 13889
	private float _timeToLookAtPlayer = 2f;

	// Token: 0x04003642 RID: 13890
	private float _maxRotation = 5f;

	// Token: 0x04003643 RID: 13891
	private float _timeFollowPlayer = 3f;

	// Token: 0x04003644 RID: 13892
	private float _deltaTimeFollowingPlayer;

	// Token: 0x04003645 RID: 13893
	private float _deltaTime;

	// Token: 0x04003646 RID: 13894
	private float _deltaTimeStepsAudio;

	// Token: 0x04003647 RID: 13895
	private Vector3 _startPositionLookAt = Vector3.zero;

	// Token: 0x04003648 RID: 13896
	private Vector3 _endPositionLookAt = Vector3.zero;

	// Token: 0x04003649 RID: 13897
	protected float _timeCounter;

	// Token: 0x0400364A RID: 13898
	private Rigidbody _rigidBody;

	// Token: 0x0400364B RID: 13899
	private Action _callbackHitWall;

	// Token: 0x0400364C RID: 13900
	private AngrySamuraiBossBehaviour.STATE _state;

	// Token: 0x02000965 RID: 2405
	private enum STATE
	{
		// Token: 0x0400364E RID: 13902
		NONE,
		// Token: 0x0400364F RID: 13903
		LOOK_AT_PLAYER,
		// Token: 0x04003650 RID: 13904
		FREEZE_CONSTRAINS,
		// Token: 0x04003651 RID: 13905
		CHARGING,
		// Token: 0x04003652 RID: 13906
		CHARGE
	}
}
