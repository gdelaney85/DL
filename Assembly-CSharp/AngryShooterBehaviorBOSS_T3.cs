using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200096D RID: 2413
public class AngryShooterBehaviorBOSS_T3 : EnemyBehavior
{
	// Token: 0x060046A4 RID: 18084 RVA: 0x00134AFC File Offset: 0x00132CFC
	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x060046A5 RID: 18085 RVA: 0x00134B44 File Offset: 0x00132D44
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._animator = base.GetComponentInChildren<Animator>();
		this._player = player;
		this._timeCounter = this.ShootInterval;
		this._armShot = (AngryShooterBehaviorBOSS_T3.ArmShot)UnityEngine.Random.Range(0, 2);
		this._aiming = false;
		this._animator.ResetTrigger("Shoot");
		this._animator.ResetTrigger("Idle");
		this._animator.speed = 2f;
		this._currentLife = this._baseEnemy.HP;
		this.EffectAngry();
		GUIMain.Instance.LifeBoss.gameObject.SetActive(true);
		GUIMain.Instance.ContainerCoins.gameObject.SetActive(false);
		GUIMain.Instance.LifeBoss.SetBossEnemy(this._baseEnemy);
		GUIMain.Instance.LifeBoss.Reload();
	}

	// Token: 0x060046A6 RID: 18086 RVA: 0x00134C24 File Offset: 0x00132E24
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		if (!this._aiming && this._timeCounter > this.ShootInterval && this.CanAttack())
		{
			this._aiming = true;
			this._armShot = (this._armShot + 1) % (AngryShooterBehaviorBOSS_T3.ArmShot)2;
			if (this._armShot == AngryShooterBehaviorBOSS_T3.ArmShot.Left)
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
		if (this._currentLife != this._baseEnemy.HP && !this._baseEnemy.IsDead())
		{
			this._currentLife = this._baseEnemy.HP;
			this.SpawnShooters();
		}
	}

	// Token: 0x060046A7 RID: 18087 RVA: 0x00134D44 File Offset: 0x00132F44
	private void SpawnShooters()
	{
		if (!this._shooterLeft)
		{
			string text = "Enemy_Shooter_Tier1";
			text = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(text), this.AnchorShooterLeft.transform.position, this.AnchorShooterLeft.transform.rotation) as GameObject;
			this._shooterLeft = gameObject.GetComponent<EnemyShooter>();
			this._shooterLeft.VisionDistance = 30f;
			this._shooterLeft.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterLeft.transform.position + Vector3.up * 0.5f, -1);
			return;
		}
		if (!this._shooterRight)
		{
			string text2 = "Enemy_Shooter_Tier1";
			text2 = ResourcesFolderPathHelper.GetFullPath(text2, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(text2), this.AnchorShooterRight.transform.position, this.AnchorShooterRight.transform.rotation) as GameObject;
			this._shooterRight = gameObject2.GetComponent<EnemyShooter>();
			this._shooterRight.VisionDistance = 30f;
			this._shooterRight.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterRight.transform.position + Vector3.up * 0.5f, -1);
			return;
		}
		if (!this._shooterCenter)
		{
			string text3 = "Enemy_Shooter_Tier1";
			text3 = ResourcesFolderPathHelper.GetFullPath(text3, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject3 = UnityEngine.Object.Instantiate(Resources.Load(text3), this.AnchorShooterCenter.transform.position, this.AnchorShooterCenter.transform.rotation) as GameObject;
			this._shooterCenter = gameObject3.GetComponent<EnemyShooter>();
			this._shooterCenter.VisionDistance = 30f;
			this._shooterCenter.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterCenter.transform.position + Vector3.up * 0.5f, -1);
			return;
		}
	}

	// Token: 0x060046A8 RID: 18088 RVA: 0x00134F70 File Offset: 0x00133170
	public override bool CanAttack()
	{
		bool flag = Vector3.Angle(base.transform.forward, this.GetProjectileOrientation()) < 60f;
		return flag && base.CanAttack();
	}

	// Token: 0x060046A9 RID: 18089 RVA: 0x00134FAC File Offset: 0x001331AC
	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x060046AA RID: 18090 RVA: 0x00134FD8 File Offset: 0x001331D8
	private void ShootProjectile()
	{
		string peaPrefabName = this.GetPeaPrefabName();
		string peaSmokePrefabName = this.GetPeaSmokePrefabName();
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(peaSmokePrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(this.GetProjectileOrientation())) as GameObject, 2f);
		Vector3 projectileOrientation = this.GetProjectileOrientation();
		projectileOrientation.y = 0f;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(peaPrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(projectileOrientation)) as GameObject;
		IEnemy component = gameObject.GetComponent<IEnemy>();
		MasterAudio.PlaySoundAndForget("GPEnemyShoot", 1f, null, 0f, null);
		BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
		bouncingEffect.Init(this.GetProjectileOrientation() * Vector3.Distance(base.transform.position, this._player.GetDragon().transform.position) * 1f, -20f, 0.3f, 0.6f);
	}

	// Token: 0x060046AB RID: 18091 RVA: 0x001350D4 File Offset: 0x001332D4
	private Vector3 GetProjectileSpawnPos()
	{
		Vector3 position;
		if (this._armShot == AngryShooterBehaviorBOSS_T3.ArmShot.Left)
		{
			position = this.LeftArmSpawner.transform.position;
		}
		else
		{
			position = this.RightArmSpawner.transform.position;
		}
		return position;
	}

	// Token: 0x060046AC RID: 18092 RVA: 0x00135114 File Offset: 0x00133314
	private Vector3 GetProjectileOrientation()
	{
		Vector3 position;
		if (this._armShot == AngryShooterBehaviorBOSS_T3.ArmShot.Left)
		{
			position = this.LeftArmSpawner.transform.position;
		}
		else
		{
			position = this.RightArmSpawner.transform.position;
		}
		Vector3 vector = this._player.GetDragon().transform.position + Vector3.up * 0.75f - position;
		vector.y = 4f;
		return vector.normalized;
	}

	// Token: 0x060046AD RID: 18093 RVA: 0x00135198 File Offset: 0x00133398
	private string GetPeaPrefabName()
	{
		return ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Bomb_Tier1_BOSS", ResourcesFolderPathHelper.PROJECTILES);
	}

	// Token: 0x060046AE RID: 18094 RVA: 0x001351AC File Offset: 0x001333AC
	private string GetPeaSmokePrefabName()
	{
		return "Particle smoke pea T2";
	}

	// Token: 0x060046AF RID: 18095 RVA: 0x001351B4 File Offset: 0x001333B4
	private void OnDestroy()
	{
		if (this._shooterLeft)
		{
			this._shooterLeft.InstantDeath();
		}
		if (this._shooterRight)
		{
			this._shooterRight.InstantDeath();
		}
		if (this._shooterCenter)
		{
			this._shooterCenter.InstantDeath();
		}
	}

	// Token: 0x04003694 RID: 13972
	public GameObject LeftArmSpawner;

	// Token: 0x04003695 RID: 13973
	public GameObject RightArmSpawner;

	// Token: 0x04003696 RID: 13974
	public float AimTime = 1.5f;

	// Token: 0x04003697 RID: 13975
	public float ShootInterval = 2f;

	// Token: 0x04003698 RID: 13976
	public float ProjectileSpeed = 5f;

	// Token: 0x04003699 RID: 13977
	public float TimeExmplosionPea = 3f;

	// Token: 0x0400369A RID: 13978
	private float _timeCounter;

	// Token: 0x0400369B RID: 13979
	private bool _aiming;

	// Token: 0x0400369C RID: 13980
	private AngryShooterBehaviorBOSS_T3.ArmShot _armShot;

	// Token: 0x0400369D RID: 13981
	private Animator _animator;

	// Token: 0x0400369E RID: 13982
	public GameObject AnchorShooterLeft;

	// Token: 0x0400369F RID: 13983
	public GameObject AnchorShooterRight;

	// Token: 0x040036A0 RID: 13984
	public GameObject AnchorShooterCenter;

	// Token: 0x040036A1 RID: 13985
	private EnemyShooter _shooterLeft;

	// Token: 0x040036A2 RID: 13986
	private EnemyShooter _shooterRight;

	// Token: 0x040036A3 RID: 13987
	private EnemyShooter _shooterCenter;

	// Token: 0x040036A4 RID: 13988
	private int _currentLife;

	// Token: 0x0200096E RID: 2414
	private enum ArmShot
	{
		// Token: 0x040036A6 RID: 13990
		Left,
		// Token: 0x040036A7 RID: 13991
		Right
	}
}
