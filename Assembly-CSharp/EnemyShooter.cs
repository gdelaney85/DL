using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009E6 RID: 2534
public class EnemyShooter : IEnemy
{
	// Token: 0x06004AD0 RID: 19152 RVA: 0x0014E418 File Offset: 0x0014C618
	protected override void Start()
	{
		base.Start();
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06004AD1 RID: 19153 RVA: 0x0014E42C File Offset: 0x0014C62C
	public override EnemyType GetEnemyType()
	{
		return EnemyType.SHOOTER;
	}

	// Token: 0x06004AD2 RID: 19154 RVA: 0x0014E430 File Offset: 0x0014C630
	protected override void Update()
	{
		base.Update();
		if (!this._dead)
		{
			base.LookAtDirectionLerp(this._behaviorController.GetFrameOrientation(), 0.075f);
			if (this._player == null)
			{
				this._player = IGameController.IGCInstance.PlayerControllerProxyRef;
			}
			if (this._player != null)
			{
				Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
				if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
				{
					bool flag = Vector3.Angle(vector, base.transform.forward) < this.VisionAngle && Vector3.SqrMagnitude(vector) < this.VisionDistance * this.VisionDistance && IGameController.IGCInstance.LevelStarted;
					if (flag)
					{
						this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
					}
				}
				else if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && (Vector3.Angle(vector, base.transform.forward) >= this.VisionAngle || Vector3.SqrMagnitude(vector) >= this.VisionBlind * this.VisionBlind || !IGameController.IGCInstance.LevelStarted))
				{
					this._animator.SetTrigger("Idle");
					this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
				}
			}
		}
	}

	// Token: 0x06004AD3 RID: 19155 RVA: 0x0014E590 File Offset: 0x0014C790
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == IEnemy.Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
		}
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	// Token: 0x06004AD4 RID: 19156 RVA: 0x0014E5FC File Offset: 0x0014C7FC
	public override void TakesDamage(int damage)
	{
		base.TakesDamage(damage);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	// Token: 0x06004AD5 RID: 19157 RVA: 0x0014E660 File Offset: 0x0014C860
	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyShooterDeath", 1f, null, 0f, null);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this._animator.SetTrigger("Death");
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004AD6 RID: 19158 RVA: 0x0014E6C0 File Offset: 0x0014C8C0
	public override string GetEnemyName()
	{
		return "EnemyShooter" + base.GetTierString();
	}

	// Token: 0x06004AD7 RID: 19159 RVA: 0x0014E6D4 File Offset: 0x0014C8D4
	protected void OnDrawGizmosSelected()
	{
	}

	// Token: 0x06004AD8 RID: 19160 RVA: 0x0014E6D8 File Offset: 0x0014C8D8
	private void DrawGizmoCone(float distance, Color color)
	{
		this.VisionAngle = Mathf.Min(this.VisionAngle, 360f);
		Vector3 vector = base.transform.position + Vector3.up * 0.5f;
		int num = (this.VisionAngle > 180f) ? 12 : 6;
		float num2 = this.VisionAngle / (float)num;
		Vector3 to = Vector3.zero;
		Vector3 from = Vector3.zero;
		Gizmos.color = color;
		for (int i = 0; i <= num; i++)
		{
			Quaternion rotation = Quaternion.AngleAxis(this.VisionAngle * 0.5f - num2 * (float)i, Vector3.up);
			Vector3 a = rotation * base.transform.forward;
			Vector3 vector2 = vector + a * distance;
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

	// Token: 0x04003A92 RID: 14994
	private Animator _animator;

	// Token: 0x04003A93 RID: 14995
	public float VisionAngle = 135f;

	// Token: 0x04003A94 RID: 14996
	public float VisionDistance = 10f;

	// Token: 0x04003A95 RID: 14997
	public float VisionBlind = 15f;
}
