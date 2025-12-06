using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200096B RID: 2411
public class AngryShooterBehaviorBOSS_T1 : EnemyBehavior
{
	// Token: 0x06004697 RID: 18071 RVA: 0x00134518 File Offset: 0x00132718
	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x06004698 RID: 18072 RVA: 0x00134560 File Offset: 0x00132760
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._animator = base.GetComponentInChildren<Animator>();
		this._player = player;
		this._timeCounter = this.ShootInterval;
		this._armShot = AngryShooterBehaviorBOSS_T1.ArmShot.Right;
		this._aiming = false;
		this._animator.ResetTrigger("Shoot");
		this._animator.ResetTrigger("Idle");
		this._animator.speed = 2f;
		this._currentLife = this._baseEnemy.HP;
		this.EffectAngry();
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-plant");
	}

	// Token: 0x06004699 RID: 18073 RVA: 0x00134600 File Offset: 0x00132800
	private void Update()
	{
		this._timeCounter += Time.deltaTime;
		if (this._baseEnemy.GetLifePercent() == 1f)
		{
			this.ShootInterval = 5f;
		}
		else
		{
			this.ShootInterval = 3f;
		}
		if (this._currentLife != this._baseEnemy.HP && !this._baseEnemy.IsDead())
		{
			this._shootsCounter = 0;
			this._timeCounter = 0f;
			this._currentLife = this._baseEnemy.HP;
			base.StartCoroutine(this.SpawnShooters());
		}
		if (!this._aiming && this._timeCounter > this.ShootInterval && this.CanAttack())
		{
			this._aiming = true;
			if (this._shootsCounter % 3 == 2 || this._baseEnemy.GetLifePercent() == 1f)
			{
				this._armShot = AngryShooterBehaviorBOSS_T1.ArmShot.Right;
			}
			else
			{
				this._armShot = AngryShooterBehaviorBOSS_T1.ArmShot.Left;
			}
			if (this._armShot == AngryShooterBehaviorBOSS_T1.ArmShot.Left)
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
			this._shootsCounter++;
			this._timeCounter = 0f;
		}
	}

	// Token: 0x0600469A RID: 18074 RVA: 0x001347A0 File Offset: 0x001329A0
	private IEnumerator SpawnShooters()
	{
		yield return new WaitForSeconds(1f);
		bool spawned = false;
		if (!this._shooterLeft && !spawned)
		{
			string prefabName = "Enemy_Shooter_Tier1";
			prefabName = ResourcesFolderPathHelper.GetFullPath(prefabName, ResourcesFolderPathHelper.ENEMY);
			GameObject gosl = UnityEngine.Object.Instantiate(Resources.Load(prefabName), this.AnchorShooterLeft.transform.position, this.AnchorShooterLeft.transform.rotation) as GameObject;
			this._shooterLeft = gosl.GetComponent<EnemyShooter>();
			this._shooterLeft.VisionDistance = 30f;
			this._shooterLeft.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterLeft.transform.position + Vector3.up * 0.5f, -1);
			spawned = true;
		}
		if (!this._shooterRight && !spawned)
		{
			string prefabName2 = "Enemy_Shooter_Tier1";
			prefabName2 = ResourcesFolderPathHelper.GetFullPath(prefabName2, ResourcesFolderPathHelper.ENEMY);
			GameObject gosr = UnityEngine.Object.Instantiate(Resources.Load(prefabName2), this.AnchorShooterRight.transform.position, this.AnchorShooterRight.transform.rotation) as GameObject;
			this._shooterRight = gosr.GetComponent<EnemyShooter>();
			this._shooterRight.VisionDistance = 30f;
			this._shooterRight.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterRight.transform.position + Vector3.up * 0.5f, -1);
			spawned = true;
		}
		if (!this._shooterCenter && !spawned)
		{
			string prefabName3 = "Enemy_Shooter_Tier2";
			prefabName3 = ResourcesFolderPathHelper.GetFullPath(prefabName3, ResourcesFolderPathHelper.ENEMY);
			GameObject gosr2 = UnityEngine.Object.Instantiate(Resources.Load(prefabName3), this.AnchorShooterCenter.transform.position, this.AnchorShooterCenter.transform.rotation) as GameObject;
			this._shooterCenter = gosr2.GetComponent<EnemyShooter>();
			this._shooterCenter.VisionDistance = 30f;
			this._shooterCenter.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this.AnchorShooterCenter.transform.position + Vector3.up * 0.5f, -1);
			spawned = true;
		}
		yield break;
	}

	// Token: 0x0600469B RID: 18075 RVA: 0x001347BC File Offset: 0x001329BC
	public override bool CanAttack()
	{
		bool flag = Vector3.Angle(base.transform.forward, this.GetProjectileOrientation()) < 60f;
		return flag && base.CanAttack();
	}

	// Token: 0x0600469C RID: 18076 RVA: 0x001347F8 File Offset: 0x001329F8
	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x0600469D RID: 18077 RVA: 0x00134824 File Offset: 0x00132A24
	private void ShootProjectile()
	{
		string peaPrefabName = this.GetPeaPrefabName();
		string peaSmokePrefabName = this.GetPeaSmokePrefabName();
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(peaSmokePrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(this.GetProjectileOrientation())) as GameObject, 2f);
		Vector3 projectileOrientation = this.GetProjectileOrientation();
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(peaPrefabName), this.GetProjectileSpawnPos(), Quaternion.LookRotation(projectileOrientation)) as GameObject;
		if (this._armShot == AngryShooterBehaviorBOSS_T1.ArmShot.Left)
		{
			EnemyShooterProjectile component = gameObject.GetComponent<EnemyShooterProjectile>();
			component.Owner = this._baseEnemy;
			component.SoundOnExplode = "EFExplosion";
			component.AttackDamage = this._baseEnemy.AttackPower;
		}
		else
		{
			projectileOrientation.y = 4f;
			projectileOrientation.Normalize();
			EnemyWalkerBomb component2 = gameObject.GetComponent<EnemyWalkerBomb>();
			component2.TimeExplosion = 5f;
			component2.StartActive = true;
			component2.CanBeKicked = true;
			BouncingEffect bouncingEffect = component2.gameObject.AddComponent<BouncingEffect>();
			Vector3 direction = projectileOrientation * 10f;
			bouncingEffect.Init(direction, -20f, 0.5f, 0.6f);
		}
		MasterAudio.PlaySoundAndForget("GPEnemyShoot", 1f, null, 0f, null);
	}

	// Token: 0x0600469E RID: 18078 RVA: 0x0013495C File Offset: 0x00132B5C
	private Vector3 GetProjectileSpawnPos()
	{
		Vector3 position;
		if (this._armShot == AngryShooterBehaviorBOSS_T1.ArmShot.Left)
		{
			position = this.LeftArmSpawner.transform.position;
		}
		else
		{
			position = this.RightArmSpawner.transform.position;
		}
		return position;
	}

	// Token: 0x0600469F RID: 18079 RVA: 0x0013499C File Offset: 0x00132B9C
	private Vector3 GetProjectileOrientation()
	{
		Vector3 position;
		if (this._armShot == AngryShooterBehaviorBOSS_T1.ArmShot.Left)
		{
			position = this.LeftArmSpawner.transform.position;
		}
		else
		{
			position = this.RightArmSpawner.transform.position;
		}
		return this._player.GetDragon().transform.position + Vector3.up * 0.75f - position;
	}

	// Token: 0x060046A0 RID: 18080 RVA: 0x00134A0C File Offset: 0x00132C0C
	private string GetPeaPrefabName()
	{
		if (this._armShot == AngryShooterBehaviorBOSS_T1.ArmShot.Left)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotBOSS", ResourcesFolderPathHelper.PROJECTILES);
		}
		return ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Bomb_Tier1", ResourcesFolderPathHelper.PROJECTILES);
	}

	// Token: 0x060046A1 RID: 18081 RVA: 0x00134A44 File Offset: 0x00132C44
	private string GetPeaSmokePrefabName()
	{
		return "Particle smoke pea T2";
	}

	// Token: 0x060046A2 RID: 18082 RVA: 0x00134A4C File Offset: 0x00132C4C
	private void OnDestroy()
	{
		if (GameController.instance)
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
	}

	// Token: 0x0400367F RID: 13951
	public GameObject LeftArmSpawner;

	// Token: 0x04003680 RID: 13952
	public GameObject RightArmSpawner;

	// Token: 0x04003681 RID: 13953
	public float AimTime = 1.5f;

	// Token: 0x04003682 RID: 13954
	public float ShootInterval = 2f;

	// Token: 0x04003683 RID: 13955
	public float ProjectileSpeed = 5f;

	// Token: 0x04003684 RID: 13956
	public float TimeExmplosionPea = 3f;

	// Token: 0x04003685 RID: 13957
	private float _timeCounter;

	// Token: 0x04003686 RID: 13958
	private bool _aiming;

	// Token: 0x04003687 RID: 13959
	private AngryShooterBehaviorBOSS_T1.ArmShot _armShot;

	// Token: 0x04003688 RID: 13960
	private Animator _animator;

	// Token: 0x04003689 RID: 13961
	public GameObject AnchorShooterLeft;

	// Token: 0x0400368A RID: 13962
	public GameObject AnchorShooterRight;

	// Token: 0x0400368B RID: 13963
	public GameObject AnchorShooterCenter;

	// Token: 0x0400368C RID: 13964
	private EnemyShooter _shooterLeft;

	// Token: 0x0400368D RID: 13965
	private EnemyShooter _shooterRight;

	// Token: 0x0400368E RID: 13966
	private EnemyShooter _shooterCenter;

	// Token: 0x0400368F RID: 13967
	private int _currentLife;

	// Token: 0x04003690 RID: 13968
	private int _shootsCounter;

	// Token: 0x0200096C RID: 2412
	private enum ArmShot
	{
		// Token: 0x04003692 RID: 13970
		Left,
		// Token: 0x04003693 RID: 13971
		Right
	}
}
