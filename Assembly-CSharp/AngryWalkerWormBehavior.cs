using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000977 RID: 2423
public class AngryWalkerWormBehavior : EnemyBehavior
{
	// Token: 0x060046E8 RID: 18152 RVA: 0x00137300 File Offset: 0x00135500
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this.IsFollowing = true;
		this._timeCounter = 0f;
		this._direction = AngryWalkerWormBehavior.Direction.VERTICAL;
		this._lastDirectionChange = Time.time;
		this.EffectAngry();
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-walker");
		this._forward = this._player.GetDragon().transform.position - base.transform.position;
		this._forward.x = 0f;
		this._forward.y = 0f;
		this._forward.Normalize();
		for (int i = 0; i < this._minions.Count; i++)
		{
			this._minions[i].WormHead = this;
			IEnemy component = this._minions[i].GetComponent<IEnemy>();
			if (i == 0)
			{
				this._minions[i].FollowEnemy(this._baseEnemy);
			}
			else
			{
				this._minions[i].FollowEnemy(this._minions[i - 1].GetComponent<IEnemy>());
			}
			this._minions[i].GetComponent<Rigidbody>().isKinematic = true;
			component.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		}
	}

	// Token: 0x060046E9 RID: 18153 RVA: 0x00137458 File Offset: 0x00135658
	public override float GetSpeed()
	{
		return this.CurrentSpeed();
	}

	// Token: 0x060046EA RID: 18154 RVA: 0x00137460 File Offset: 0x00135660
	public override void TakesDamage(int damage)
	{
		if (this._baseEnemy.HP > 0 && this._minions.Count < 9)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(this.MinionPrefab, this._minions[this._minions.Count - 1].transform.position, this._minions[this._minions.Count - 1].transform.rotation) as GameObject;
			SpikyWormBossMinionBehavior component = gameObject.GetComponent<SpikyWormBossMinionBehavior>();
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<IEnemy>().SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			component.WormHead = this;
			component.FollowEnemy(this._minions[this._minions.Count - 1].GetComponent<IEnemy>());
			component.SetRoamPositions(this._minions[this._minions.Count - 1].GetRoamPositions());
			this._minions.Add(component);
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), gameObject.transform.position + Vector3.up * 0.5f, gameObject.transform.rotation), 3f);
		}
		this.ChaseSpeed = Mathf.Min(this.ChaseSpeed + this.AccelPerHit, this.MaxChaseSpeed);
	}

	// Token: 0x060046EB RID: 18155 RVA: 0x001375C8 File Offset: 0x001357C8
	public override void Death()
	{
		for (int i = 0; i < this._minions.Count; i++)
		{
			this._minions[i].GetComponent<IEnemy>().Invulnerable = false;
			this._minions[i].GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x060046EC RID: 18156 RVA: 0x00137620 File Offset: 0x00135820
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

	// Token: 0x060046ED RID: 18157 RVA: 0x0013770C File Offset: 0x0013590C
	private void UpdateMovement()
	{
		if (this._player == null || this._player.GetDragon() == null)
		{
			return;
		}
		if (Time.time - this._lastDirectionChange >= this.MinTimeDirectionChange && base.transform.InverseTransformPoint(this._player.GetDragon().transform.position).z < 0f)
		{
			this.SwitchDirection();
		}
		this._movement = this._forward * this.CurrentSpeed();
	}

	// Token: 0x060046EE RID: 18158 RVA: 0x001377A4 File Offset: 0x001359A4
	private bool PausedEnemy()
	{
		return TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || IGameController.GameTimeScale == 0f;
	}

	// Token: 0x060046EF RID: 18159 RVA: 0x001377C8 File Offset: 0x001359C8
	private void FixedUpdate()
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (!component.isKinematic)
		{
			component.isKinematic = true;
		}
		if (!this.PausedEnemy())
		{
			this.UpdateMovement();
			if (!IGameController.IGCInstance.Is2DLevel || !PhysicsHelper.IsBlockedEnemy(base.transform))
			{
				base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor());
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
			if (PhysicsHelper.HaveTurnAround(base.transform, this._behaviorController.CanFall, 0.5f))
			{
				this.SwitchDirection();
			}
		}
	}

	// Token: 0x060046F0 RID: 18160 RVA: 0x00137904 File Offset: 0x00135B04
	private void SwitchDirection()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		if (this._direction == AngryWalkerWormBehavior.Direction.VERTICAL)
		{
			this._direction = AngryWalkerWormBehavior.Direction.HORIZONTAL;
		}
		else
		{
			this._direction = AngryWalkerWormBehavior.Direction.VERTICAL;
		}
		this._lastDirectionChange = Time.time;
		if (this._direction == AngryWalkerWormBehavior.Direction.VERTICAL)
		{
			vector.x = 0f;
			vector.Normalize();
		}
		else
		{
			vector.z = 0f;
			vector.Normalize();
		}
		this._forward = vector.normalized;
		foreach (SpikyWormBossMinionBehavior spikyWormBossMinionBehavior in this._minions)
		{
			spikyWormBossMinionBehavior.AddRoamPoint(base.transform.position);
		}
	}

	// Token: 0x060046F1 RID: 18161 RVA: 0x00137A14 File Offset: 0x00135C14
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

	// Token: 0x060046F2 RID: 18162 RVA: 0x00137A50 File Offset: 0x00135C50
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

	// Token: 0x060046F3 RID: 18163 RVA: 0x00137B30 File Offset: 0x00135D30
	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (emitter != null)
		{
			emitter.Stop();
		}
		yield break;
	}

	// Token: 0x060046F4 RID: 18164 RVA: 0x00137B60 File Offset: 0x00135D60
	private void OnDisable()
	{
		if (this._dustParticles)
		{
			UnityEngine.Object.Destroy(this._dustParticles);
		}
	}

	// Token: 0x040036FA RID: 14074
	[HideInInspector]
	public bool IsFollowing;

	// Token: 0x040036FB RID: 14075
	public DetectAction BehaviourDetectAction;

	// Token: 0x040036FC RID: 14076
	public float ChaseSpeed = 5f;

	// Token: 0x040036FD RID: 14077
	public float AccelTime = 2f;

	// Token: 0x040036FE RID: 14078
	public float ChaseTime = 4f;

	// Token: 0x040036FF RID: 14079
	public float BreakTime = 2f;

	// Token: 0x04003700 RID: 14080
	public float StopTime = 1f;

	// Token: 0x04003701 RID: 14081
	public float MaxRadiusFollow = 5f;

	// Token: 0x04003702 RID: 14082
	public float MinTimeDirectionChange = 1f;

	// Token: 0x04003703 RID: 14083
	public float AccelPerHit = 0.5f;

	// Token: 0x04003704 RID: 14084
	public float MaxChaseSpeed = 7f;

	// Token: 0x04003705 RID: 14085
	private float _timeCounter;

	// Token: 0x04003706 RID: 14086
	private float _lastDirectionChange;

	// Token: 0x04003707 RID: 14087
	private GameObject _dustParticles;

	// Token: 0x04003708 RID: 14088
	private AngryWalkerWormBehavior.Direction _direction = AngryWalkerWormBehavior.Direction.VERTICAL;

	// Token: 0x04003709 RID: 14089
	private Vector3 _forward;

	// Token: 0x0400370A RID: 14090
	public GameObject MinionPrefab;

	// Token: 0x0400370B RID: 14091
	public List<SpikyWormBossMinionBehavior> _minions;

	// Token: 0x02000978 RID: 2424
	public enum Direction
	{
		// Token: 0x0400370D RID: 14093
		HORIZONTAL,
		// Token: 0x0400370E RID: 14094
		VERTICAL
	}
}
