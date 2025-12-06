using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000962 RID: 2402
public class AngryPenguinBossBehaviour : EnemyBehavior
{
	// Token: 0x17000892 RID: 2194
	// (get) Token: 0x06004639 RID: 17977 RVA: 0x00132594 File Offset: 0x00130794
	private bool IsEnemyPaused
	{
		get
		{
			return IGameController.GameTimeScale == 0f;
		}
	}

	// Token: 0x17000893 RID: 2195
	// (get) Token: 0x0600463A RID: 17978 RVA: 0x001325A4 File Offset: 0x001307A4
	private AngryPenguinBossBehaviour.State GetStateByStep
	{
		get
		{
			return (this._stepEnemy != 0 || this._chaseSpeed != 0f) ? AngryPenguinBossBehaviour.State.FOLLOWING : AngryPenguinBossBehaviour.State.LOOK_AT;
		}
	}

	// Token: 0x17000894 RID: 2196
	// (get) Token: 0x0600463B RID: 17979 RVA: 0x001325D4 File Offset: 0x001307D4
	public bool CanDestroyEggs
	{
		get
		{
			return this._state == AngryPenguinBossBehaviour.State.FOLLOWING;
		}
	}

	// Token: 0x0600463C RID: 17980 RVA: 0x001325E0 File Offset: 0x001307E0
	private void Start()
	{
		this._rigidyBody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x17000895 RID: 2197
	// (get) Token: 0x0600463D RID: 17981 RVA: 0x001325F0 File Offset: 0x001307F0
	public AngryPenguinBossBehaviour.State StateBoss
	{
		get
		{
			return this._state;
		}
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x001325F8 File Offset: 0x001307F8
	public void SetParameters(float accelTime, float chaseSpeed, float maxRotation, float maxTimeStunned, int stepEnemy)
	{
		this._accelTime = accelTime;
		this._chaseSpeed = chaseSpeed;
		this._maxRotation = maxRotation;
		this._maxTimeStunned = maxTimeStunned;
		this._stepEnemy = stepEnemy;
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x00132620 File Offset: 0x00130820
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		this._animator = base.GetComponentInChildren<Animator>();
		if (this._baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-penguin");
		}
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x00132674 File Offset: 0x00130874
	public override float GetSpeed()
	{
		return this.CurrentSpeed();
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x0013267C File Offset: 0x0013087C
	protected float CurrentSpeed()
	{
		float num = 1f;
		if (this._timeCounter < this._accelTime)
		{
			num = Mathf.Lerp(0f, 1f, this._timeCounter / this._accelTime * (this._timeCounter / this._accelTime));
		}
		return this._chaseSpeed * num;
	}

	// Token: 0x06004642 RID: 17986 RVA: 0x001326D4 File Offset: 0x001308D4
	private void UpdateMovement()
	{
		if (this._player == null || this._player.GetDragon() == null)
		{
			return;
		}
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

	// Token: 0x06004643 RID: 17987 RVA: 0x0013279C File Offset: 0x0013099C
	public void ChangeAnimation(string animation)
	{
		this._animator.SetTrigger(animation);
	}

	// Token: 0x06004644 RID: 17988 RVA: 0x001327AC File Offset: 0x001309AC
	public void ChangeStateWaiting(AngryPenguinBossBehaviour.State newState, bool changeState)
	{
		this._nextState = newState;
		this._deltaTime = 0f;
		this._state = AngryPenguinBossBehaviour.State.WAITING;
	}

	// Token: 0x06004645 RID: 17989 RVA: 0x001327C8 File Offset: 0x001309C8
	private void Waiting()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 1f)
		{
			this._state = this._nextState;
			this._deltaTime = 0f;
			this._nextState = AngryPenguinBossBehaviour.State.NONE;
			if (this._state == AngryPenguinBossBehaviour.State.JUMPING_PREPARING)
			{
				this._animator.ResetTrigger("Search");
				this._animator.ResetTrigger("Alive");
				this._animator.SetTrigger("Jump");
			}
		}
	}

	// Token: 0x06004646 RID: 17990 RVA: 0x00132854 File Offset: 0x00130A54
	public void SetCallbackAfterJumping(Action callbackAfterJumping)
	{
		this._callbackAfterJumping = callbackAfterJumping;
	}

	// Token: 0x06004647 RID: 17991 RVA: 0x00132860 File Offset: 0x00130A60
	private void ForceRotation()
	{
		Vector3 eulerAngles = this._rigidyBody.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		this._rigidyBody.MoveRotation(Quaternion.Euler(eulerAngles));
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x001328B0 File Offset: 0x00130AB0
	private void FixedUpdate()
	{
		switch (this._state)
		{
		case AngryPenguinBossBehaviour.State.FOLLOWING:
			this.Following();
			this.UpdateAudioSteps();
			break;
		case AngryPenguinBossBehaviour.State.LOOK_AT:
			this.LookAt();
			this.UpdateAudioSteps();
			break;
		case AngryPenguinBossBehaviour.State.LOSE_FOCUS:
			this.LooseFocus();
			break;
		case AngryPenguinBossBehaviour.State.JUMPING_UP:
			this.UpdateJumping(true);
			break;
		case AngryPenguinBossBehaviour.State.JUMPING_DOWN:
			this.UpdateJumping(false);
			break;
		}
		this.ForceRotation();
	}

	// Token: 0x06004649 RID: 17993 RVA: 0x00132938 File Offset: 0x00130B38
	private void Update()
	{
		switch (this._state)
		{
		case AngryPenguinBossBehaviour.State.STUNNED:
			this.UpdateStunned();
			break;
		case AngryPenguinBossBehaviour.State.JUMPING_PREPARING:
			this.PreparingJump();
			break;
		case AngryPenguinBossBehaviour.State.IDLE:
			this.Idle();
			break;
		case AngryPenguinBossBehaviour.State.WAITING:
			this.Waiting();
			break;
		}
	}

	// Token: 0x0600464A RID: 17994 RVA: 0x001329A0 File Offset: 0x00130BA0
	private void Idle()
	{
		this._animator.SetFloat("speed", 0f);
		this._state = AngryPenguinBossBehaviour.State.NONE;
	}

	// Token: 0x0600464B RID: 17995 RVA: 0x001329C0 File Offset: 0x00130BC0
	private void LookAt()
	{
		Vector3 position = this._player.GetDragon().transform.position;
		Vector3 position2 = base.transform.position;
		position.y = position2.y;
		Vector3 forward = position - position2;
		Quaternion b = Quaternion.LookRotation(forward);
		this._rigidyBody.MoveRotation(Quaternion.Lerp(this._rigidyBody.rotation, b, Time.deltaTime * 6.2f));
	}

	// Token: 0x0600464C RID: 17996 RVA: 0x00132A34 File Offset: 0x00130C34
	private void UpdateAudioSteps()
	{
		this._deltaTimeStepsAudio += Time.deltaTime;
		if (this._deltaTimeStepsAudio >= 0.33f && this.GetSpeed() > 0.5f)
		{
			this._deltaTimeStepsAudio = 0f;
			MasterAudio.PlaySoundAndForget("BossWalk", 1f, null, 0f, null);
		}
	}

	// Token: 0x0600464D RID: 17997 RVA: 0x00132A9C File Offset: 0x00130C9C
	private void LooseFocus()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 0.5f)
		{
			this._deltaTime = 0f;
			this._state = AngryPenguinBossBehaviour.State.FOLLOWING;
		}
		else
		{
			vector += this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor();
		}
		this._baseEnemy.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		this._rigidyBody.MovePosition(this._rigidyBody.position + vector);
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x00132B54 File Offset: 0x00130D54
	private void Following()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		this._animator.SetFloat("speed", this._behaviorController.GetSpeed());
		if (!this.IsEnemyPaused)
		{
			this.UpdateMovement();
			vector += this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor();
			this._timeCounter += Time.deltaTime;
			if (PhysicsHelper.HaveTurnAroundBoss(base.transform, 0.5f))
			{
				base.transform.Rotate(Vector3.up * 180f);
				this._state = AngryPenguinBossBehaviour.State.LOSE_FOCUS;
				this._deltaTime = 0f;
				this._movement = -this._movement;
			}
		}
		this._baseEnemy.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), Time.deltaTime * 6.2f);
		this._rigidyBody.MovePosition(this._rigidyBody.position + vector);
	}

	// Token: 0x0600464F RID: 17999 RVA: 0x00132C64 File Offset: 0x00130E64
	private void UpdateStunned()
	{
		this._deltaTime += Time.deltaTime;
		if (this._resetAnimator && this._deltaTime >= this._maxTimeStunned * 0.25f)
		{
			this._resetAnimator = false;
			this.Shake();
		}
		else if (this._resetShake && this._deltaTime >= this._maxTimeStunned * 0.5f)
		{
			this._resetShake = false;
			this.Alive();
		}
		if (this._deltaTime >= this._maxTimeStunned)
		{
			this.ChangeState(AngryPenguinBossBehaviour.State.JUMPING_PREPARING);
			this._animator.SetFloat("speed", 0f);
			this._deltaTime = 0f;
		}
	}

	// Token: 0x06004650 RID: 18000 RVA: 0x00132D20 File Offset: 0x00130F20
	public void Stunned()
	{
		this._resetAnimator = true;
		this._resetShake = true;
		this._animator.SetFloat("speed", 0f);
		this._animator.SetTrigger("Death");
		this._deltaTime = 0f;
		this.ChangeState(AngryPenguinBossBehaviour.State.STUNNED);
	}

	// Token: 0x06004651 RID: 18001 RVA: 0x00132D74 File Offset: 0x00130F74
	private void Shake()
	{
		this._animator.SetTrigger("Shake");
	}

	// Token: 0x06004652 RID: 18002 RVA: 0x00132D88 File Offset: 0x00130F88
	public void Alive()
	{
		this._animator.ResetTrigger("Search");
		this._animator.SetTrigger("Alive");
	}

	// Token: 0x06004653 RID: 18003 RVA: 0x00132DB8 File Offset: 0x00130FB8
	public void ChangeState(AngryPenguinBossBehaviour.State state)
	{
		this._deltaTime = 0f;
		this._state = state;
		this._startPoint = this._rigidyBody.position;
		this._endPoint = this._rigidyBody.position + Vector3.up * 3f;
		if (state == AngryPenguinBossBehaviour.State.JUMPING_PREPARING)
		{
			this._animator.SetTrigger("Jump");
		}
	}

	// Token: 0x06004654 RID: 18004 RVA: 0x00132E24 File Offset: 0x00131024
	private void PreparingJump()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 1f)
		{
			this._deltaTime = 0f;
			this._state = AngryPenguinBossBehaviour.State.JUMPING_UP;
			this.FreezeContrains((RigidbodyConstraints)80);
		}
	}

	// Token: 0x06004655 RID: 18005 RVA: 0x00132E70 File Offset: 0x00131070
	private void FreezeContrains(RigidbodyConstraints constrains)
	{
		this._rigidyBody.constraints = constrains;
	}

	// Token: 0x06004656 RID: 18006 RVA: 0x00132E80 File Offset: 0x00131080
	private void UpdateJumping(bool isJumping)
	{
		this._deltaTime += Time.deltaTime;
		float num = (!isJumping) ? 0.1875f : 0.5625f;
		if (this._deltaTime >= num)
		{
			if (isJumping)
			{
				this._state = AngryPenguinBossBehaviour.State.JUMPING_DOWN;
				this._rigidyBody.MovePosition(this._endPoint);
			}
			else
			{
				this._rigidyBody.MovePosition(this._startPoint);
				this.ChangeStateWaiting(this.GetStateByStep, false);
				this._animator.SetTrigger("Jump_down");
				CameraController.Instance.Shake(0.2f, Vector3.one * 0.4f, false);
				MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
				UnityEngine.Object.Destroy(ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PARTICLE_SMASH, base.transform.position + Vector3.up * 0.1f, -1), 2f);
				this.FreezeContrains((RigidbodyConstraints)84);
				if (this._callbackAfterJumping != null)
				{
					this._callbackAfterJumping();
				}
			}
			this._deltaTime = 0f;
		}
		else
		{
			float t = (!isJumping) ? HelperEaseCurves.GetLerpExponential(1f - this._deltaTime / num) : HelperEaseCurves.GetLerpEaseOut(this._deltaTime / num);
			this._rigidyBody.MovePosition(Vector3.Lerp(this._startPoint, this._endPoint, t));
		}
	}

	// Token: 0x04003608 RID: 13832
	private const int kFirstStepBoss = 0;

	// Token: 0x04003609 RID: 13833
	private const float kPercentageUsingJump = 0.75f;

	// Token: 0x0400360A RID: 13834
	private const float kTimeWaitingBeforeSpawnEggs = 1f;

	// Token: 0x0400360B RID: 13835
	private const float kLooseFocus = 0.5f;

	// Token: 0x0400360C RID: 13836
	private const float kOffsetRaycastFloor = 0.5f;

	// Token: 0x0400360D RID: 13837
	private const float kAngleTurnAround = 180f;

	// Token: 0x0400360E RID: 13838
	private const float kAccelSpeedDefault = 5f;

	// Token: 0x0400360F RID: 13839
	private const float kMaxTimePreparingJump = 1f;

	// Token: 0x04003610 RID: 13840
	private const float kMaxTimeJumping = 0.75f;

	// Token: 0x04003611 RID: 13841
	private const float kMaxHeightJumping = 3f;

	// Token: 0x04003612 RID: 13842
	private const float kTimeShake = 0.2f;

	// Token: 0x04003613 RID: 13843
	private const float kScalarMovementCamera = 0.4f;

	// Token: 0x04003614 RID: 13844
	private const float kElasticityLookAt = 6.2f;

	// Token: 0x04003615 RID: 13845
	private const float kMaxTimeAudioSteps = 0.33f;

	// Token: 0x04003616 RID: 13846
	private const float kMinSpeedToMakeSound = 0.5f;

	// Token: 0x04003617 RID: 13847
	private const float kMaxTimeIdle = 0.5f;

	// Token: 0x04003618 RID: 13848
	private Action _callbackAfterJumping;

	// Token: 0x04003619 RID: 13849
	private float _accelTime;

	// Token: 0x0400361A RID: 13850
	private float _chaseSpeed = 2f;

	// Token: 0x0400361B RID: 13851
	private float _maxRotation = 5f;

	// Token: 0x0400361C RID: 13852
	private float _maxTimeStunned = 2f;

	// Token: 0x0400361D RID: 13853
	protected float _timeCounter;

	// Token: 0x0400361E RID: 13854
	private bool _resetAnimator;

	// Token: 0x0400361F RID: 13855
	private bool _resetShake;

	// Token: 0x04003620 RID: 13856
	private Vector3 _startPoint = Vector3.zero;

	// Token: 0x04003621 RID: 13857
	private Vector3 _endPoint = Vector3.zero;

	// Token: 0x04003622 RID: 13858
	private Animator _animator;

	// Token: 0x04003623 RID: 13859
	private float _deltaTimeStepsAudio;

	// Token: 0x04003624 RID: 13860
	private float _deltaTime;

	// Token: 0x04003625 RID: 13861
	private Rigidbody _rigidyBody;

	// Token: 0x04003626 RID: 13862
	private int _stepEnemy;

	// Token: 0x04003627 RID: 13863
	private AngryPenguinBossBehaviour.State _state;

	// Token: 0x04003628 RID: 13864
	private AngryPenguinBossBehaviour.State _nextState;

	// Token: 0x02000963 RID: 2403
	public enum State
	{
		// Token: 0x0400362A RID: 13866
		NONE,
		// Token: 0x0400362B RID: 13867
		FOLLOWING,
		// Token: 0x0400362C RID: 13868
		LOOK_AT,
		// Token: 0x0400362D RID: 13869
		LOSE_FOCUS,
		// Token: 0x0400362E RID: 13870
		STUNNED,
		// Token: 0x0400362F RID: 13871
		JUMPING_PREPARING,
		// Token: 0x04003630 RID: 13872
		JUMPING_UP,
		// Token: 0x04003631 RID: 13873
		JUMPING_DOWN,
		// Token: 0x04003632 RID: 13874
		IDLE,
		// Token: 0x04003633 RID: 13875
		WAITING
	}
}
