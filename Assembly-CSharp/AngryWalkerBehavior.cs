using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000974 RID: 2420
public class AngryWalkerBehavior : EnemyBehavior
{
	// Token: 0x060046CA RID: 18122 RVA: 0x0013634C File Offset: 0x0013454C
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this.IsFollowing = true;
		this._timeCounter = 0f;
		this.EffectAngry();
		if (this._baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-walker");
		}
	}

	// Token: 0x060046CB RID: 18123 RVA: 0x001363A0 File Offset: 0x001345A0
	public override float GetSpeed()
	{
		if (this._timeCounter < this.AccelTime)
		{
			return 5f;
		}
		return this.CurrentSpeed();
	}

	// Token: 0x060046CC RID: 18124 RVA: 0x001363C0 File Offset: 0x001345C0
	protected float CurrentSpeed()
	{
		float num = 1f;
		if (this._timeCounter < this.AccelTime)
		{
			num = Mathf.Lerp(0f, 1f, this._timeCounter / this.AccelTime * (this._timeCounter / this.AccelTime));
		}
		if (this._baseEnemy.EnemyMob == null && (this.BehaviourDetectAction == DetectAction.ATTACK_BY_TIME || (this.BehaviourDetectAction == DetectAction.ATTACK_BY_DISTANCE && Vector3.Distance(this._player.GetDragon().transform.position, base.transform.position) > this.MaxRadiusFollow)) && this._timeCounter > this.ChaseTime)
		{
			num = Mathf.Lerp(1f, 0f, (this._timeCounter - this.ChaseTime) / this.BreakTime);
		}
		return this.ChaseSpeed * num;
	}

	// Token: 0x060046CD RID: 18125 RVA: 0x001364AC File Offset: 0x001346AC
	private void UpdateMovement()
	{
		if (IGameController.IGCInstance.Is2DLevel)
		{
			this.UpdateMovement2DLevel();
		}
		else
		{
			this.UpdateMovement3DLevel();
		}
	}

	// Token: 0x060046CE RID: 18126 RVA: 0x001364DC File Offset: 0x001346DC
	private void UpdateMovement2DLevel()
	{
		if (base.GetComponent<BouncingEffect>() == null)
		{
			Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
			vector.y = 0f;
			this._movement = vector.normalized * this.CurrentSpeed();
		}
	}

	// Token: 0x060046CF RID: 18127 RVA: 0x00136544 File Offset: 0x00134744
	private void UpdateMovement3DLevel()
	{
		if (this._player == null || this._player.GetDragon() == null || base.GetComponent<BouncingEffect>() != null)
		{
			return;
		}
		Vector3 movement = this._movement;
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(movement, vector);
		if (num > this.MaxRotation)
		{
			this._movement = Vector3.Lerp(movement.normalized, vector, this.MaxRotation / num).normalized * this.CurrentSpeed();
		}
		else
		{
			this._movement = vector * this.CurrentSpeed();
		}
	}

	// Token: 0x060046D0 RID: 18128 RVA: 0x00136620 File Offset: 0x00134820
	private bool PausedEnemy()
	{
		return TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || IGameController.GameTimeScale == 0f;
	}

	// Token: 0x060046D1 RID: 18129 RVA: 0x00136644 File Offset: 0x00134844
	private void FixedUpdate()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		if ((!this.CanFall || base.GetComponent<Rigidbody>().velocity.y > -0.5f) && !this.PausedEnemy())
		{
			this.UpdateMovement();
			if (!IGameController.IGCInstance.Is2DLevel || !PhysicsHelper.IsBlockedEnemy(base.transform))
			{
				vector += this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor();
			}
			this._timeCounter += Time.fixedDeltaTime;
			if (this.BehaviourDetectAction == DetectAction.ATTACK_BY_TIME)
			{
				if (this._timeCounter > this.ChaseTime + this.BreakTime + this.StopTime)
				{
					this.ChangeBehaviourToIdle();
				}
			}
			else if (Vector3.Distance(this._player.GetDragon().transform.position, base.transform.position) > this.MaxRadiusFollow)
			{
				this.ChangeBehaviourToIdle();
			}
			if (PhysicsHelper.HaveTurnAround(base.transform, this._behaviorController.CanFall, 0.5f) && base.GetComponent<BouncingEffect>() == null)
			{
				base.transform.Rotate(Vector3.up * 180f);
				this._movement = -this._movement;
			}
		}
		base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + vector);
	}

	// Token: 0x060046D2 RID: 18130 RVA: 0x001367D8 File Offset: 0x001349D8
	private void ChangeBehaviourToIdle()
	{
		if (this._baseEnemy.EnemyMob != null)
		{
			this.IsFollowing = false;
		}
		else
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	// Token: 0x060046D3 RID: 18131 RVA: 0x00136814 File Offset: 0x00134A14
	private void EffectAngry()
	{
		if (this._dustParticles)
		{
			UnityEngine.Object.Destroy(this._dustParticles);
		}
		this._dustParticles = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dustEnemy", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position - base.transform.forward * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject);
		this._dustParticles.transform.parent = base.transform;
		base.StartCoroutine(this.StopParticlesAfter(this._dustParticles.GetComponent<ParticleSystem>(), this.AccelTime + this.ChaseTime));
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x060046D4 RID: 18132 RVA: 0x001368F4 File Offset: 0x00134AF4
	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (emitter != null)
		{
			emitter.Stop();
		}
		yield break;
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x00136924 File Offset: 0x00134B24
	private void OnDisable()
	{
		if (this._dustParticles)
		{
			UnityEngine.Object.Destroy(this._dustParticles);
		}
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x00136944 File Offset: 0x00134B44
	private void OnDrawGizmosSelected()
	{
		DetectAction behaviourDetectAction = this.BehaviourDetectAction;
		if (behaviourDetectAction != DetectAction.ATTACK_BY_TIME)
		{
			if (behaviourDetectAction == DetectAction.ATTACK_BY_DISTANCE)
			{
				AngryWalkerBehavior component = base.GetComponent<AngryWalkerBehavior>();
				if (component != null)
				{
					Gizmos.color = new Color(0f, 0f, 1f, 0.25f);
					Gizmos.DrawSphere(base.transform.position, component.MaxRadiusFollow);
				}
			}
		}
		else
		{
			Gizmos.DrawIcon(base.transform.position + Vector3.up * 0.5f, "gizmoclock");
		}
	}

	// Token: 0x040036D8 RID: 14040
	[HideInInspector]
	public bool IsFollowing;

	// Token: 0x040036D9 RID: 14041
	public DetectAction BehaviourDetectAction;

	// Token: 0x040036DA RID: 14042
	public float ChaseSpeed = 5f;

	// Token: 0x040036DB RID: 14043
	public float AccelTime = 2f;

	// Token: 0x040036DC RID: 14044
	public float ChaseTime = 4f;

	// Token: 0x040036DD RID: 14045
	public float BreakTime = 2f;

	// Token: 0x040036DE RID: 14046
	public float StopTime = 1f;

	// Token: 0x040036DF RID: 14047
	public float MaxRadiusFollow = 5f;

	// Token: 0x040036E0 RID: 14048
	public float MaxRotation = 0.5f;

	// Token: 0x040036E1 RID: 14049
	protected float _timeCounter;

	// Token: 0x040036E2 RID: 14050
	private GameObject _dustParticles;
}
