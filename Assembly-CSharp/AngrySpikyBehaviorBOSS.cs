using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200096F RID: 2415
public class AngrySpikyBehaviorBOSS : EnemyBehavior
{
	// Token: 0x060046B1 RID: 18097 RVA: 0x00135284 File Offset: 0x00133484
	private void Start()
	{
		this._startScale = base.transform.localScale;
	}

	// Token: 0x060046B2 RID: 18098 RVA: 0x00135298 File Offset: 0x00133498
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		this._animator = base.GetComponentInChildren<Animator>();
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
		base.StartCoroutine(this.PrepareToChase());
		this._currentHP = this._baseEnemy.HP;
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-spiky");
	}

	// Token: 0x060046B3 RID: 18099 RVA: 0x00135318 File Offset: 0x00133518
	public override bool CanBeHit()
	{
		return !this._spikesOn;
	}

	// Token: 0x060046B4 RID: 18100 RVA: 0x00135324 File Offset: 0x00133524
	private void Update()
	{
		if (!base.GetComponent<Rigidbody>().isKinematic)
		{
			base.GetComponent<Rigidbody>().isKinematic = true;
		}
		if (this._player.GetDragon().GetLifePlayer().Dead || Vector3.Distance(base.transform.position, this._player.GetDragon().transform.position) > 30f)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if (this._waiting && this._currentHP > this._baseEnemy.HP)
		{
			this._currentHP = this._baseEnemy.HP;
			base.StartCoroutine(this.PrepareToChase());
		}
	}

	// Token: 0x060046B5 RID: 18101 RVA: 0x001353E4 File Offset: 0x001335E4
	private void FixedUpdate()
	{
		if (!this._waiting)
		{
			this._timeCounter += Time.fixedDeltaTime;
			if (this._currentHP > this._baseEnemy.MaxHP / 2)
			{
				float d = 1f;
				if (this._timeCounter < this.AccelTime)
				{
					d = Mathf.InverseLerp(0f, this.AccelTime, this._timeCounter / this.AccelTime);
				}
				else if (this._timeCounter > this.ChaseTime - this.AccelTime)
				{
					d = Mathf.InverseLerp(this.AccelTime, 0f, (this._timeCounter - (this.ChaseTime - this.AccelTime)) / this.AccelTime);
				}
				this.UpdateDirection();
				base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + this._direction * Time.deltaTime * this.ChaseSpeed * d * this._baseEnemy.GetSpeedModifierFactor());
				if (this._timeCounter > this.ChaseTime || PhysicsHelper.HaveTurnAround(base.transform, false, 0.5f))
				{
					base.StartCoroutine(this.WaitAndChaseAgain(this.WaitTIme));
				}
			}
			else if (this._preparingJump)
			{
				Vector3 startScale = this._startScale;
				startScale.y = Mathf.Lerp(this._startScale.y, this._startScale.y / 2f, this._timeCounter / this.JumpPreparation);
				base.transform.localScale = startScale;
				if (this._timeCounter > this.JumpPreparation)
				{
					this._timeCounter = 0f;
					this._preparingJump = false;
					base.transform.localScale = this._startScale;
					MasterAudio.PlaySoundAndForget("GPBossJump", 1f, null, 0f, null);
				}
			}
			else
			{
				this._jumpEnd = Vector3.Lerp(this._jumpEnd, PhysicsHelper.GetGroundCollision(this._player.GetDragon().transform.position), 2f * Time.fixedDeltaTime);
				Vector3 position = Vector3.Lerp(this._jumpStart, this._jumpEnd, this._timeCounter / this.JumpDuration);
				float num;
				if (this._timeCounter < this.JumpDuration / 2f)
				{
					float f = this._timeCounter / (this.JumpDuration / 2f);
					num = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 0.33333334f));
				}
				else
				{
					float num2 = (this._timeCounter - this.JumpDuration / 2f) / (this.JumpDuration / 2f);
					num = Mathf.Lerp(1f, 0f, num2 * num2 * num2);
				}
				position.y += num * this.JumpHeight;
				base.GetComponent<Rigidbody>().MovePosition(position);
				if (this._timeCounter > this.JumpDuration)
				{
					MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
					UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
					base.StartCoroutine(this.WaitAndChaseAgain(this.WaitTIme));
				}
			}
		}
	}

	// Token: 0x060046B6 RID: 18102 RVA: 0x0013576C File Offset: 0x0013396C
	private void UpdateDirection()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(vector, this._direction);
		int num2 = (Vector3.Cross(vector, this._direction).y <= 0f) ? 1 : -1;
		this._direction = Quaternion.AngleAxis(num * (float)num2 * Time.fixedDeltaTime * 2f, Vector3.up) * this._direction;
		this._movement = this._direction;
	}

	// Token: 0x060046B7 RID: 18103 RVA: 0x0013581C File Offset: 0x00133A1C
	private IEnumerator PrepareToChase()
	{
		this._animator.SetTrigger("Spikes_OUT");
		this._animatorSpikes = true;
		this._direction = this._player.GetDragon().transform.position - base.transform.position;
		this._direction.y = 0f;
		this._direction.Normalize();
		this._movement = this._direction;
		yield return new WaitForSeconds(0.5f);
		this._spikesOn = true;
		this._timeCounter = 0f;
		this._preparingJump = true;
		this._waiting = false;
		this._jumpStart = base.transform.position;
		this._jumpEnd = PhysicsHelper.GetGroundCollision(this._player.GetDragon().transform.position);
		this._animator.speed = 2f;
		yield break;
	}

	// Token: 0x060046B8 RID: 18104 RVA: 0x00135838 File Offset: 0x00133A38
	private IEnumerator WaitAndChaseAgain(float seconds)
	{
		this._animator.speed = 1f;
		this._waiting = true;
		this._animator.SetTrigger("Spikes_IN");
		this._animatorSpikes = false;
		yield return new WaitForSeconds(0.5f);
		this._spikesOn = false;
		yield return new WaitForSeconds(seconds);
		if (!this._animatorSpikes)
		{
			this._animator.SetTrigger("Spikes_OUT");
			this._animatorSpikes = true;
			this._direction = this._player.GetDragon().transform.position - base.transform.position;
			this._direction.y = 0f;
			this._direction.Normalize();
			this._movement = this._direction;
			this._jumpStart = base.transform.position;
			this._jumpEnd = PhysicsHelper.GetGroundCollision(this._player.GetDragon().transform.position);
			yield return new WaitForSeconds(0.5f);
			this._animator.speed = 2f;
			this._spikesOn = true;
			this._timeCounter = 0f;
			this._preparingJump = true;
			this._waiting = false;
		}
		yield break;
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x00135864 File Offset: 0x00133A64
	private void SpawnAccelParticles()
	{
		this._dustParticles = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dustEnemy", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position - base.transform.forward * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject);
		this._dustParticles.transform.parent = base.transform;
		base.StartCoroutine(this.StopParticlesAfter(this._dustParticles.GetComponent<ParticleSystem>(), this.AccelTime + this.ChaseTime));
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x0013590C File Offset: 0x00133B0C
	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		emitter.Stop();
		yield break;
	}

	// Token: 0x040036A8 RID: 13992
	public float WaitTIme = 3f;

	// Token: 0x040036A9 RID: 13993
	public float ChaseSpeed = 8f;

	// Token: 0x040036AA RID: 13994
	public float ChaseTime = 10f;

	// Token: 0x040036AB RID: 13995
	public float AccelTime = 2f;

	// Token: 0x040036AC RID: 13996
	private Vector3 _direction;

	// Token: 0x040036AD RID: 13997
	public float JumpPreparation = 1f;

	// Token: 0x040036AE RID: 13998
	public float JumpDuration = 3f;

	// Token: 0x040036AF RID: 13999
	public float JumpHeight = 5f;

	// Token: 0x040036B0 RID: 14000
	private Vector3 _jumpStart;

	// Token: 0x040036B1 RID: 14001
	private Vector3 _jumpEnd;

	// Token: 0x040036B2 RID: 14002
	private bool _preparingJump = true;

	// Token: 0x040036B3 RID: 14003
	protected float _timeCounter;

	// Token: 0x040036B4 RID: 14004
	private int _currentHP;

	// Token: 0x040036B5 RID: 14005
	private bool _waiting = true;

	// Token: 0x040036B6 RID: 14006
	private bool _spikesOn;

	// Token: 0x040036B7 RID: 14007
	private bool _animatorSpikes;

	// Token: 0x040036B8 RID: 14008
	private Animator _animator;

	// Token: 0x040036B9 RID: 14009
	private Vector3 _startScale;

	// Token: 0x040036BA RID: 14010
	private GameObject _dustParticles;
}
