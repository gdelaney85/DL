using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009DE RID: 2526
public class EnemyChained : IEnemy
{
	// Token: 0x06004A90 RID: 19088 RVA: 0x0014C930 File Offset: 0x0014AB30
	protected override void Start()
	{
		base.Start();
		this._lastAngryTime = 0f;
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004A91 RID: 19089 RVA: 0x0014C950 File Offset: 0x0014AB50
	protected override void Update()
	{
		base.Update();
		if (!this._dead)
		{
			base.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), 0.1f);
			this._animator.SetFloat("speed", this._behaviorController.GetSpeed());
			if (this._player == null)
			{
				this._player = IGameController.IGCInstance.PlayerControllerProxyRef;
			}
			if (this._player != null && this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive && Time.time > this._lastAngryTime + this.AngryInterval)
			{
				Vector3 vector = this._player.GetDragon().transform.position - this.House.transform.position;
				if (Vector3.Angle(vector, base.transform.forward) < this.VisionAngle && Vector3.SqrMagnitude(vector) < this.VisionDistance * this.VisionDistance)
				{
					this._animator.SetTrigger("Alert");
					this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
					this._lastAngryTime = Time.time;
				}
			}
		}
	}

	// Token: 0x06004A92 RID: 19090 RVA: 0x0014CA74 File Offset: 0x0014AC74
	public override EnemyType GetEnemyType()
	{
		return EnemyType.CHAINED;
	}

	// Token: 0x06004A93 RID: 19091 RVA: 0x0014CA78 File Offset: 0x0014AC78
	public override string GetEnemyName()
	{
		return "EnemyChained" + base.GetTierString();
	}

	// Token: 0x06004A94 RID: 19092 RVA: 0x0014CA8C File Offset: 0x0014AC8C
	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		this._animator.SetTrigger("Attack");
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	// Token: 0x06004A95 RID: 19093 RVA: 0x0014CABC File Offset: 0x0014ACBC
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		if (this.CanDamageToDog(damager, hitType == IEnemy.Hit.PHYSIC))
		{
			base.TakesDamage(damager, hitType, damage);
			if (hitType == IEnemy.Hit.PHYSIC)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
				SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	// Token: 0x06004A96 RID: 19094 RVA: 0x0014CB38 File Offset: 0x0014AD38
	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath", 1f, null, 0f, null);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this.Chain.DestroyRecursive();
		this._animator.SetTrigger("Death");
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004A97 RID: 19095 RVA: 0x0014CBA4 File Offset: 0x0014ADA4
	private bool CanDamageToDog(ProxyPlayer damager, bool isPhysicHit)
	{
		return true;
	}

	// Token: 0x06004A98 RID: 19096 RVA: 0x0014CBA8 File Offset: 0x0014ADA8
	protected void OnDrawGizmos()
	{
		if (this.VisionDistance > 0f)
		{
			this.VisionAngle = Mathf.Min(this.VisionAngle, 360f);
			Vector3 vector = base.transform.position + Vector3.up * 0.5f;
			int num = (this.VisionAngle > 180f) ? 12 : 6;
			float num2 = this.VisionAngle / (float)num;
			Vector3 to = Vector3.zero;
			Vector3 from = Vector3.zero;
			for (int i = 0; i <= num; i++)
			{
				Quaternion rotation = Quaternion.AngleAxis(this.VisionAngle * 0.5f - num2 * (float)i, Vector3.up);
				Vector3 a = rotation * base.transform.forward;
				Vector3 vector2 = vector + a * this.VisionDistance;
				if (i == 0)
				{
					to = vector2;
					if (this.VisionAngle < 360f)
					{
						Gizmos.DrawLine(vector, vector2);
					}
				}
				else if (i == num)
				{
					if (this.VisionAngle < 360f)
					{
						Gizmos.DrawLine(vector, vector2);
						Gizmos.DrawLine(from, vector2);
					}
					else
					{
						Gizmos.DrawLine(from, to);
					}
				}
				else
				{
					Gizmos.DrawLine(from, vector2);
				}
				from = vector2;
			}
		}
	}

	// Token: 0x04003A4C RID: 14924
	public float VisionAngle = 90f;

	// Token: 0x04003A4D RID: 14925
	public float VisionDistance = 7f;

	// Token: 0x04003A4E RID: 14926
	public float AngryInterval = 6f;

	// Token: 0x04003A4F RID: 14927
	public GameObject House;

	// Token: 0x04003A50 RID: 14928
	public VisualChain Chain;

	// Token: 0x04003A51 RID: 14929
	public float MaxDistance;

	// Token: 0x04003A52 RID: 14930
	private float _lastAngryTime;

	// Token: 0x04003A53 RID: 14931
	private Animator _animator;
}
