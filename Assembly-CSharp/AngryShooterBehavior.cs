using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000969 RID: 2409
public class AngryShooterBehavior : EnemyBehavior
{
	// Token: 0x0600468B RID: 18059 RVA: 0x00134080 File Offset: 0x00132280
	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x0600468C RID: 18060 RVA: 0x001340C8 File Offset: 0x001322C8
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._animator = base.GetComponentInChildren<Animator>();
		this._player = player;
		this._timeCounter = this.ShootInterval;
		this._armShot = (AngryShooterBehavior.ArmShot)UnityEngine.Random.Range(0, 2);
		this._aiming = false;
		this._animator.ResetTrigger("Shoot");
		this._animator.ResetTrigger("Idle");
		this.EffectAngry();
	}

	// Token: 0x0600468D RID: 18061 RVA: 0x00134138 File Offset: 0x00132338
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		if (!this._aiming && this._timeCounter > this.ShootInterval && this.CanAttack())
		{
			this._aiming = true;
			this._armShot = (this._armShot + 1) % (AngryShooterBehavior.ArmShot)2;
			if (this._armShot == AngryShooterBehavior.ArmShot.Left)
			{
				this._animator.SetTrigger("AimL");
			}
			else
			{
				this._animator.SetTrigger("AimR");
			}
		}
		if (this._aiming && this._timeCounter > this.ShootInterval + this.AimTime && this.CanAttack())
		{
			this._aiming = false;
			this._animator.SetTrigger("Shoot");
			this.ShootProjectile();
			this._timeCounter = 0f;
		}
	}

	// Token: 0x0600468E RID: 18062 RVA: 0x0013421C File Offset: 0x0013241C
	private void FixedUpdate()
	{
		base.PerformBaseExternalMotion();
	}

	// Token: 0x0600468F RID: 18063 RVA: 0x00134224 File Offset: 0x00132424
	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x06004690 RID: 18064 RVA: 0x00134250 File Offset: 0x00132450
	private void ShootProjectile()
	{
		string peaPrefabName = this.GetPeaPrefabName();
		string peaSmokePrefabName = this.GetPeaSmokePrefabName();
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(peaSmokePrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(this.GetProjectileOrientation())) as GameObject, 2f);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(peaPrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(this.GetProjectileOrientation())) as GameObject;
		EnemyShooterProjectile component = gameObject.GetComponent<EnemyShooterProjectile>();
		UnityEngine.Object.Destroy(gameObject, this.TimeExmplosionPea);
		component.Owner = base.GetComponent<IEnemy>();
		component.ProjectileSpeed = this.ProjectileSpeed;
		component.AttackDamage = this._baseEnemy.AttackPower;
		MasterAudio.PlaySoundAndForget("GPEnemyShoot", 1f, null, 0f, null);
	}

	// Token: 0x06004691 RID: 18065 RVA: 0x00134314 File Offset: 0x00132514
	private Vector3 GetProjectileSpawnPos()
	{
		Vector3 result = Vector3.zero;
		if (this._armShot == AngryShooterBehavior.ArmShot.Left)
		{
			if (this.LeftArmSpawner != null)
			{
				result = this.LeftArmSpawner.transform.position;
			}
			else
			{
				result = base.transform.position;
			}
		}
		else if (this.RightArmSpawner != null)
		{
			result = this.RightArmSpawner.transform.position;
		}
		else
		{
			result = base.transform.position;
		}
		return result;
	}

	// Token: 0x06004692 RID: 18066 RVA: 0x001343A0 File Offset: 0x001325A0
	private Vector3 GetProjectileOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x06004693 RID: 18067 RVA: 0x001343E8 File Offset: 0x001325E8
	private string GetPeaPrefabName()
	{
		if (this.Tier == IEnemy.EnemyTier.T1)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
		}
		if (this.Tier == IEnemy.EnemyTier.T2)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotT2", ResourcesFolderPathHelper.PROJECTILES);
		}
		return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
	}

	// Token: 0x06004694 RID: 18068 RVA: 0x0013443C File Offset: 0x0013263C
	private string GetPeaSmokePrefabName()
	{
		if (this.Tier == IEnemy.EnemyTier.T1)
		{
			return "Particle smoke pea T1";
		}
		if (this.Tier == IEnemy.EnemyTier.T2)
		{
			return "Particle smoke pea T2";
		}
		return "Particle smoke pea T1";
	}

	// Token: 0x06004695 RID: 18069 RVA: 0x00134468 File Offset: 0x00132668
	private void OnDrawGizmos()
	{
		Vector3 from = base.transform.position + Vector3.up * 0.5f;
		Vector3 forward = base.transform.forward;
		Gizmos.color = new Color(1f, 0f, 0f);
		Gizmos.DrawRay(from, forward * this.TimeExmplosionPea * this.ProjectileSpeed);
	}

	// Token: 0x04003671 RID: 13937
	public IEnemy.EnemyTier Tier;

	// Token: 0x04003672 RID: 13938
	public GameObject LeftArmSpawner;

	// Token: 0x04003673 RID: 13939
	public GameObject RightArmSpawner;

	// Token: 0x04003674 RID: 13940
	public float AimTime = 1.5f;

	// Token: 0x04003675 RID: 13941
	public float ShootInterval = 2f;

	// Token: 0x04003676 RID: 13942
	public float ProjectileSpeed = 5f;

	// Token: 0x04003677 RID: 13943
	public float TimeExmplosionPea = 3f;

	// Token: 0x04003678 RID: 13944
	private float _timeCounter;

	// Token: 0x04003679 RID: 13945
	private bool _aiming;

	// Token: 0x0400367A RID: 13946
	private AngryShooterBehavior.ArmShot _armShot;

	// Token: 0x0400367B RID: 13947
	private Animator _animator;

	// Token: 0x0200096A RID: 2410
	private enum ArmShot
	{
		// Token: 0x0400367D RID: 13949
		Left,
		// Token: 0x0400367E RID: 13950
		Right
	}
}
