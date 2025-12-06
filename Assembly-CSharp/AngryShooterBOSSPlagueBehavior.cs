using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000966 RID: 2406
public class AngryShooterBOSSPlagueBehavior : EnemyBehavior
{
	// Token: 0x06004675 RID: 18037 RVA: 0x001339C8 File Offset: 0x00131BC8
	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x06004676 RID: 18038 RVA: 0x00133A10 File Offset: 0x00131C10
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._player = player;
		this._timeCounter = this.ShootInterval;
		this._armShot = (AngryShooterBOSSPlagueBehavior.ArmShot)UnityEngine.Random.Range(0, 2);
		this._aiming = false;
		this.Animator.ResetTrigger("Shoot");
		this.Animator.ResetTrigger("Idle");
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-plant");
		this.DisappearLogic();
	}

	// Token: 0x06004677 RID: 18039 RVA: 0x00133A88 File Offset: 0x00131C88
	private void SetEnemyVisible(bool visible)
	{
		this._baseEnemy.EnemyVisual.SetActive(visible);
		this._baseEnemy.HitPlayerCollider.gameObject.SetActive(visible);
		this._baseEnemy.HitByPlayerCollider.gameObject.SetActive(visible);
		if (this._baseEnemy.MagnetCollider)
		{
			this._baseEnemy.MagnetCollider.gameObject.SetActive(visible);
		}
	}

	// Token: 0x06004678 RID: 18040 RVA: 0x00133B00 File Offset: 0x00131D00
	public void SetPaused(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x06004679 RID: 18041 RVA: 0x00133B0C File Offset: 0x00131D0C
	public override void TakesDamage(int damage)
	{
		this.ClearAndDisappear();
	}

	// Token: 0x0600467A RID: 18042 RVA: 0x00133B14 File Offset: 0x00131D14
	private void ClearAndDisappear()
	{
		foreach (IEnemy enemy in this._fakeEnemies)
		{
			if (enemy != null)
			{
				enemy.TakesDamage(1);
			}
		}
		this._fakeEnemies.Clear();
		this.SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography.DISAPPEAR);
	}

	// Token: 0x0600467B RID: 18043 RVA: 0x00133B98 File Offset: 0x00131D98
	private void Update()
	{
		if (!this._paused)
		{
			this._timeCounter += Time.deltaTime;
			switch (this._coreo)
			{
			case AngryShooterBOSSPlagueBehavior.Coreography.DISAPPEAR:
				this.DisappearLogic();
				break;
			case AngryShooterBOSSPlagueBehavior.Coreography.WAIT_BEFORE_SPAWN:
				this.WaitBeforeSpawnLogic();
				break;
			case AngryShooterBOSSPlagueBehavior.Coreography.SPAWN:
				this.SpawnLogic();
				break;
			case AngryShooterBOSSPlagueBehavior.Coreography.ATTACKING:
				this.AttackLogic();
				break;
			case AngryShooterBOSSPlagueBehavior.Coreography.WAIT_AFTER_HIT:
				this.WaitAfterHit();
				break;
			}
		}
	}

	// Token: 0x0600467C RID: 18044 RVA: 0x00133C20 File Offset: 0x00131E20
	private void DisappearLogic()
	{
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
		this.SetEnemyVisible(false);
		this.SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography.WAIT_BEFORE_SPAWN);
	}

	// Token: 0x0600467D RID: 18045 RVA: 0x00133C80 File Offset: 0x00131E80
	private void WaitBeforeSpawnLogic()
	{
		if (this._timeCounter > this.TimeBeforeSplit || (this._firstTimeSplit && this._timeCounter >= 0.5f))
		{
			this.SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography.SPAWN);
			this._firstTimeSplit = false;
		}
	}

	// Token: 0x0600467E RID: 18046 RVA: 0x00133CC8 File Offset: 0x00131EC8
	private void SpawnLogic()
	{
		if (!this._spawning)
		{
			this._spawning = true;
			base.StartCoroutine(this.SpawnLogicYielding());
			this._spawnTime = Time.time;
		}
	}

	// Token: 0x0600467F RID: 18047 RVA: 0x00133D00 File Offset: 0x00131F00
	private IEnumerator SpawnLogicYielding()
	{
		yield return new WaitForSeconds(0f);
		int numEnemies = 2;
		float hpPerCent = this._baseEnemy.GetLifePercent();
		if (hpPerCent <= 0.33333334f)
		{
			numEnemies = 6;
		}
		else if (hpPerCent <= 0.6666667f)
		{
			numEnemies = 4;
		}
		int notPhantom = UnityEngine.Random.Range(0, numEnemies);
		for (int i = 0; i < numEnemies; i++)
		{
			if (i == notPhantom)
			{
				base.transform.position = this.SpawnPivots[i].transform.position;
				base.transform.rotation = this.SpawnPivots[i].transform.rotation;
				this.SetEnemyVisible(true);
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
				this.EffectAngry();
			}
			else
			{
				this.ShooterPlaguePrefab.GetComponent<AngryShooterBehavior>().ShootInterval = this.ShootInterval + UnityEngine.Random.Range(-0.5f, 0.5f);
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), this.SpawnPivots[i].transform.position + Vector3.up * 0.5f, this.SpawnPivots[i].transform.rotation), 3f);
				GameObject phantom = UnityEngine.Object.Instantiate(this.ShooterPlaguePrefab, this.SpawnPivots[i].transform.position, this.SpawnPivots[i].transform.rotation) as GameObject;
				phantom.SetActive(true);
				this._fakeEnemies.Add(phantom.GetComponent<IEnemy>());
			}
		}
		this._spawning = false;
		this.SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography.ATTACKING);
		this._timeCounter = this.ShootInterval;
		this._armShot = (AngryShooterBOSSPlagueBehavior.ArmShot)UnityEngine.Random.Range(0, 2);
		this._aiming = false;
		this.Animator.ResetTrigger("Shoot");
		this.Animator.ResetTrigger("Idle");
		yield break;
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x00133D1C File Offset: 0x00131F1C
	private void AttackLogic()
	{
		if (Time.time - this._spawnTime > this.MaxTimeSplitted)
		{
			this.ClearAndDisappear();
		}
		if (!this._aiming && this._timeCounter > this.ShootInterval && this.CanAttack())
		{
			this._aiming = true;
			this._armShot = (this._armShot + 1) % (AngryShooterBOSSPlagueBehavior.ArmShot)2;
			if (this._armShot == AngryShooterBOSSPlagueBehavior.ArmShot.Left)
			{
				this.Animator.SetTrigger("AimL");
			}
			else
			{
				this.Animator.SetTrigger("AimR");
			}
		}
		if (this._aiming && this._timeCounter > this.ShootInterval + this.AimTime && this.CanAttack())
		{
			this._aiming = false;
			this.Animator.SetTrigger("Shoot");
			this.ShootProjectile();
			this._timeCounter = 0f;
		}
	}

	// Token: 0x06004681 RID: 18049 RVA: 0x00133E0C File Offset: 0x0013200C
	private void WaitAfterHit()
	{
		if (this._timeCounter >= this._timeBeforeDisappearAfterHit)
		{
			this.SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography.DISAPPEAR);
		}
	}

	// Token: 0x06004682 RID: 18050 RVA: 0x00133E28 File Offset: 0x00132028
	private void SwitchCoreoState(AngryShooterBOSSPlagueBehavior.Coreography coreo)
	{
		this._coreo = coreo;
		this._timeCounter = 0f;
	}

	// Token: 0x06004683 RID: 18051 RVA: 0x00133E3C File Offset: 0x0013203C
	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x06004684 RID: 18052 RVA: 0x00133E68 File Offset: 0x00132068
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

	// Token: 0x06004685 RID: 18053 RVA: 0x00133F2C File Offset: 0x0013212C
	private Vector3 GetProjectileSpawnPos()
	{
		Vector3 position;
		if (this._armShot == AngryShooterBOSSPlagueBehavior.ArmShot.Left)
		{
			position = this.LeftArmSpawner.transform.position;
		}
		else
		{
			position = this.RightArmSpawner.transform.position;
		}
		return position;
	}

	// Token: 0x06004686 RID: 18054 RVA: 0x00133F6C File Offset: 0x0013216C
	private Vector3 GetProjectileOrientation()
	{
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	// Token: 0x06004687 RID: 18055 RVA: 0x00133FB4 File Offset: 0x001321B4
	private string GetPeaPrefabName()
	{
		return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
	}

	// Token: 0x06004688 RID: 18056 RVA: 0x00133FC8 File Offset: 0x001321C8
	private string GetPeaSmokePrefabName()
	{
		return "Particle smoke pea T1";
	}

	// Token: 0x06004689 RID: 18057 RVA: 0x00133FD0 File Offset: 0x001321D0
	private void OnDrawGizmos()
	{
		Vector3 from = base.transform.position + Vector3.up * 0.5f;
		Vector3 forward = base.transform.forward;
		Gizmos.color = new Color(1f, 0f, 0f);
		Gizmos.DrawRay(from, forward * this.TimeExmplosionPea * this.ProjectileSpeed);
	}

	// Token: 0x04003653 RID: 13907
	public Animator Animator;

	// Token: 0x04003654 RID: 13908
	public List<GameObject> SpawnPivots;

	// Token: 0x04003655 RID: 13909
	public GameObject ShooterPlaguePrefab;

	// Token: 0x04003656 RID: 13910
	public float TimeBeforeSplit;

	// Token: 0x04003657 RID: 13911
	public float MaxTimeSplitted = 15f;

	// Token: 0x04003658 RID: 13912
	private float _timeBeforeDisappearAfterHit = 0.5f;

	// Token: 0x04003659 RID: 13913
	private List<IEnemy> _fakeEnemies = new List<IEnemy>();

	// Token: 0x0400365A RID: 13914
	private float _timeCounter;

	// Token: 0x0400365B RID: 13915
	private AngryShooterBOSSPlagueBehavior.Coreography _coreo;

	// Token: 0x0400365C RID: 13916
	private bool _spawning;

	// Token: 0x0400365D RID: 13917
	private bool _paused;

	// Token: 0x0400365E RID: 13918
	private float _spawnTime;

	// Token: 0x0400365F RID: 13919
	public GameObject LeftArmSpawner;

	// Token: 0x04003660 RID: 13920
	public GameObject RightArmSpawner;

	// Token: 0x04003661 RID: 13921
	public float AimTime = 1.5f;

	// Token: 0x04003662 RID: 13922
	public float ShootInterval = 2f;

	// Token: 0x04003663 RID: 13923
	public float ProjectileSpeed = 5f;

	// Token: 0x04003664 RID: 13924
	public float TimeExmplosionPea = 3f;

	// Token: 0x04003665 RID: 13925
	private bool _aiming;

	// Token: 0x04003666 RID: 13926
	private AngryShooterBOSSPlagueBehavior.ArmShot _armShot;

	// Token: 0x04003667 RID: 13927
	private bool _firstTimeSplit = true;

	// Token: 0x02000967 RID: 2407
	private enum Coreography
	{
		// Token: 0x04003669 RID: 13929
		DISAPPEAR,
		// Token: 0x0400366A RID: 13930
		WAIT_BEFORE_SPAWN,
		// Token: 0x0400366B RID: 13931
		SPAWN,
		// Token: 0x0400366C RID: 13932
		ATTACKING,
		// Token: 0x0400366D RID: 13933
		WAIT_AFTER_HIT
	}

	// Token: 0x02000968 RID: 2408
	private enum ArmShot
	{
		// Token: 0x0400366F RID: 13935
		Left,
		// Token: 0x04003670 RID: 13936
		Right
	}
}
