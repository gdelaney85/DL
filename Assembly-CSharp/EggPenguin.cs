using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C65 RID: 3173
public class EggPenguin : Egg
{
	// Token: 0x06005EE4 RID: 24292 RVA: 0x001B51DC File Offset: 0x001B33DC
	public void Init(EggPenguin.TypeEggEnum typeEgg, CoreographyPenguin.NeedOverrideEgg needOverrideEgg, CoreographyPenguin.OverrideEgg callbackOverrideNeeg, CoreographyPenguin.BreakEggs callbackBreakEgg, CoreographyPenguin.CallbackBombCreate callbackCreateBomb, CoreographyPenguin.CallbackBombDestroy callbackDestroyBomb, PenguinBoss.BossCanDestroyEgg canDestroyEggs, EnemyKickingBomb.RemoveKickingBall callbackRemoveKickingBomb, EnemyKickingBomb.AddKickingBall callbackAddKickingBomb)
	{
		this.TypeEgg = typeEgg;
		this._needOverrideEgg = needOverrideEgg;
		this._callbackOverrideEgg = callbackOverrideNeeg;
		this._breakEgg = callbackBreakEgg;
		this._callbackCreateBomb = callbackCreateBomb;
		this._callbackDestroyBomb = callbackDestroyBomb;
		this._canDestroyEggs = canDestroyEggs;
		this._callbackRemoveKickingBomb = callbackRemoveKickingBomb;
		this._callbackAddKickingBomb = callbackAddKickingBomb;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f, -1);
	}

	// Token: 0x06005EE5 RID: 24293 RVA: 0x001B525C File Offset: 0x001B345C
	public void Init(EggPenguin.TypeEggEnum typeEgg)
	{
		this.TypeEgg = typeEgg;
	}

	// Token: 0x06005EE6 RID: 24294 RVA: 0x001B5268 File Offset: 0x001B3468
	private void Start()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	// Token: 0x06005EE7 RID: 24295 RVA: 0x001B5284 File Offset: 0x001B3484
	private void OnEnable()
	{
		this._spawned = false;
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	// Token: 0x06005EE8 RID: 24296 RVA: 0x001B52A8 File Offset: 0x001B34A8
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEgg(this);
		}
	}

	// Token: 0x06005EE9 RID: 24297 RVA: 0x001B52C4 File Offset: 0x001B34C4
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() <= 0f)
			{
				MasterAudio.PlaySoundAndForget("LVLEggBreak", 1f, null, 0f, null);
				this.BreakEgg(other.gameObject);
				component.DragonMovementController.ResetJumpCounterAir();
				component.DragonMovementController.JumpOverride(1f);
				component.DragonComboController.EggDestroyed();
			}
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>().Tier == IEnemy.EnemyTier.TBOSS && (this._canDestroyEggs == null || this._canDestroyEggs()))
		{
			this.DestroyEgg();
		}
	}

	// Token: 0x06005EEA RID: 24298 RVA: 0x001B5398 File Offset: 0x001B3598
	public void OverrideEgg()
	{
		if (this._needOverrideEgg != null && this._needOverrideEgg())
		{
			EggPenguin.TypeEggEnum typeEggEnum = this._callbackOverrideEgg();
			if (typeEggEnum != EggPenguin.TypeEggEnum.NONE)
			{
				this.TypeEgg = typeEggEnum;
			}
		}
	}

	// Token: 0x06005EEB RID: 24299 RVA: 0x001B53DC File Offset: 0x001B35DC
	public override void OnHit(GameObject player)
	{
		this.BreakEgg(player);
	}

	// Token: 0x06005EEC RID: 24300 RVA: 0x001B53E8 File Offset: 0x001B35E8
	public void DestroyEgg()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f, -1);
		if (this._breakEgg != null)
		{
			this._breakEgg(this);
		}
	}

	// Token: 0x06005EED RID: 24301 RVA: 0x001B543C File Offset: 0x001B363C
	public void BreakEgg(GameObject other)
	{
		if (this._spawned)
		{
			return;
		}
		this._spawned = true;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f, -1);
		this.OverrideEgg();
		if (this.TypeEgg == EggPenguin.TypeEggEnum.BOMB)
		{
			EnemyKickingBomb enemyKickingBomb;
			if (this._callbackAddKickingBomb != null)
			{
				enemyKickingBomb = this._callbackAddKickingBomb();
				enemyKickingBomb.transform.position = base.transform.position;
				enemyKickingBomb.transform.rotation = Quaternion.identity;
			}
			else
			{
				enemyKickingBomb = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Kicking_Bomb", ResourcesFolderPathHelper.ENEMY)), base.transform.position, Quaternion.identity) as GameObject).GetComponent<EnemyKickingBomb>();
			}
			Vector3 targetPoint = (!(this.TargetBomb != null)) ? (other.transform.position + other.transform.forward * 20f) : this.TargetBomb.transform.position;
			enemyKickingBomb.Init(1.5f, 6f, 15f, 8f, targetPoint, base.transform.position, 75f, null, this._callbackRemoveKickingBomb, this._callbackRemoveKickingBomb == null);
			enemyKickingBomb.SetAffectPlayer(false);
			if (this._callbackDestroyBomb != null)
			{
				enemyKickingBomb.SetCallbackKickingBomb(this._callbackDestroyBomb);
			}
			if (this._callbackCreateBomb != null)
			{
				this._callbackCreateBomb(enemyKickingBomb);
			}
		}
		else if (this.TypeEgg == EggPenguin.TypeEggEnum.PENGUIN)
		{
			RoamBehavior component = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Penguin_Tier1", ResourcesFolderPathHelper.ENEMY)), base.transform.position, Quaternion.identity) as GameObject).GetComponent<RoamBehavior>();
			component.CanFall = false;
			component.RandomPath = true;
			component.RoamRadius = 5f;
		}
		if (this._breakEgg != null)
		{
			this._breakEgg(this);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04004F91 RID: 20369
	private CoreographyPenguin.NeedOverrideEgg _needOverrideEgg;

	// Token: 0x04004F92 RID: 20370
	private CoreographyPenguin.OverrideEgg _callbackOverrideEgg;

	// Token: 0x04004F93 RID: 20371
	private CoreographyPenguin.BreakEggs _breakEgg;

	// Token: 0x04004F94 RID: 20372
	private CoreographyPenguin.CallbackBombCreate _callbackCreateBomb;

	// Token: 0x04004F95 RID: 20373
	private CoreographyPenguin.CallbackBombDestroy _callbackDestroyBomb;

	// Token: 0x04004F96 RID: 20374
	private PenguinBoss.BossCanDestroyEgg _canDestroyEggs;

	// Token: 0x04004F97 RID: 20375
	private EnemyKickingBomb.RemoveKickingBall _callbackRemoveKickingBomb;

	// Token: 0x04004F98 RID: 20376
	private EnemyKickingBomb.AddKickingBall _callbackAddKickingBomb;

	// Token: 0x04004F99 RID: 20377
	private bool _spawned;

	// Token: 0x04004F9A RID: 20378
	public EggPenguin.TypeEggEnum TypeEgg = EggPenguin.TypeEggEnum.PENGUIN;

	// Token: 0x04004F9B RID: 20379
	public GameObject TargetBomb;

	// Token: 0x02000C66 RID: 3174
	public enum TypeEggEnum
	{
		// Token: 0x04004F9D RID: 20381
		NONE,
		// Token: 0x04004F9E RID: 20382
		PENGUIN,
		// Token: 0x04004F9F RID: 20383
		BOMB
	}
}
