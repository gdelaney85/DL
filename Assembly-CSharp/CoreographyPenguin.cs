using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009B0 RID: 2480
public class CoreographyPenguin : MonoBehaviour
{
	// Token: 0x0600489B RID: 18587 RVA: 0x00140B10 File Offset: 0x0013ED10
	private void Start()
	{
		Transform transform = this.SpawnParent.transform;
		int childCount = transform.childCount;
		this._listSpawners = new Transform[childCount];
		for (int i = 0; i < childCount; i++)
		{
			this._listSpawners[i] = transform.GetChild(i);
		}
		BossPresentationDialogEffect component = base.GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(new Action(this.InitCoregraphy));
		component.RespawnPlayer.transform.position = this.Penguin.transform.position;
	}

	// Token: 0x0600489C RID: 18588 RVA: 0x00140B98 File Offset: 0x0013ED98
	public void InitCoregraphy()
	{
		CoreographyPenguin.Step step = this.Steps[this._step];
		this.Penguin.InitCallbacks(new Action(this.SpawnInNextStep), new CoreographyPenguin.BreakEggs(this.DecrementSpawn), new Action(this.IncrementStep), new Action(this.RemoveAllSpawnedEggs), new CoreographyPenguin.CallbackBombDestroy(this.DestroyBomb));
		this.Penguin.InitParameters(step.AccelTime, step.SpeedMovement, step.MaxRotation, step.MaxTimeStunned, step.TimeWaitingToSpawnEggs, this._step, this.DistanceDamage, this.HeightDistanceDamage, this.ForceImpactDamage);
		this.Penguin.NeedRespawn();
		BossPresentationDialogEffect component = base.GetComponent<BossPresentationDialogEffect>();
		GameController.instance.RestartController.SetForcePosition(component.RespawnPlayer.transform);
	}

	// Token: 0x0600489D RID: 18589 RVA: 0x00140C6C File Offset: 0x0013EE6C
	private void DestroyAllBombs()
	{
		for (int i = 0; i < this._bombsInUse.Count; i++)
		{
			if (this._bombsInUse[i] != null)
			{
				this._bombsInUse[i].Explosion();
			}
		}
	}

	// Token: 0x0600489E RID: 18590 RVA: 0x00140CC0 File Offset: 0x0013EEC0
	private void IncrementStep()
	{
		this.DestroyAllBombs();
		this.RemoveAllSpawnedEggs();
		this._numBombSpawned = (this._numSpawnedObjects = 0);
		this._step++;
		this._deltaTime = 0f;
		this._step = Mathf.Min(this._step, this.Steps.Count - 1);
		CoreographyPenguin.Step step = this.Steps[this._step];
		this.Penguin.InitParameters(step.AccelTime, step.SpeedMovement, step.MaxRotation, step.MaxTimeStunned, step.TimeWaitingToSpawnEggs, this._step, this.DistanceDamage, this.HeightDistanceDamage, this.ForceImpactDamage);
	}

	// Token: 0x0600489F RID: 18591 RVA: 0x00140D74 File Offset: 0x0013EF74
	private void CreateBomb(EnemyKickingBomb bomb)
	{
		this._activeBombs++;
		this._bombsInUse.Add(bomb);
	}

	// Token: 0x060048A0 RID: 18592 RVA: 0x00140D90 File Offset: 0x0013EF90
	private bool DestroyBomb(EnemyKickingBomb bomb)
	{
		this._activeBombs--;
		this._activeBombs = Mathf.Max(0, this._activeBombs);
		this._bombsInUse.Remove(bomb);
		return this._numSpawnedObjects == 0 && this._activeBombs == 0;
	}

	// Token: 0x060048A1 RID: 18593 RVA: 0x00140DE4 File Offset: 0x0013EFE4
	private void IncrementSpawn(EggPenguin.TypeEggEnum egg)
	{
		if (egg == EggPenguin.TypeEggEnum.BOMB)
		{
			this._numBombSpawned++;
		}
		this._numSpawnedObjects++;
	}

	// Token: 0x060048A2 RID: 18594 RVA: 0x00140E0C File Offset: 0x0013F00C
	private bool DecrementSpawn(EggPenguin egg)
	{
		if (egg.TypeEgg == EggPenguin.TypeEggEnum.BOMB)
		{
			this._numBombSpawned--;
		}
		egg.gameObject.SetActive(false);
		if (this._spawnsUsed.ContainsKey(egg))
		{
			this._spawnsUsed.Remove(egg);
		}
		this._eggsUnused.Add(egg);
		this._numSpawnedObjects--;
		return this._numSpawnedObjects == 0 && this._activeBombs == 0;
	}

	// Token: 0x060048A3 RID: 18595 RVA: 0x00140E90 File Offset: 0x0013F090
	private Transform GetSpawn()
	{
		int[] array = new int[this._listSpawners.Length];
		int num = 0;
		for (int i = 0; i < this._listSpawners.Length; i++)
		{
			if (!this._spawnsUsed.ContainsValue(this._listSpawners[i]))
			{
				array[num] = i;
				num++;
			}
		}
		UnityEngine.Random.seed = (int)Time.time;
		int num2 = array[UnityEngine.Random.Range(0, num)];
		return this._listSpawners[num2];
	}

	// Token: 0x060048A4 RID: 18596 RVA: 0x00140F04 File Offset: 0x0013F104
	public bool NeedOverrideCurrentEgg()
	{
		CoreographyPenguin.Step step = this.Steps[this._step];
		return step.ForceEgg.Length > 0;
	}

	// Token: 0x060048A5 RID: 18597 RVA: 0x00140F30 File Offset: 0x0013F130
	public EggPenguin.TypeEggEnum OverrideCurrentEgg()
	{
		CoreographyPenguin.Step step = this.Steps[this._step];
		EggPenguin.TypeEggEnum result = (EggPenguin.TypeEggEnum)step.ForceEgg[step.currentPointer % step.ForceEgg.Length];
		step.currentPointer++;
		return result;
	}

	// Token: 0x060048A6 RID: 18598 RVA: 0x00140F78 File Offset: 0x0013F178
	private void RemoveKickingBomb(EnemyKickingBomb bomb)
	{
		this._bombsUnused.Add(bomb);
		bomb.gameObject.SetActive(false);
	}

	// Token: 0x060048A7 RID: 18599 RVA: 0x00140F94 File Offset: 0x0013F194
	private EnemyKickingBomb AddKickingBomb()
	{
		EnemyKickingBomb enemyKickingBomb;
		if (this._bombsUnused.Count == 0)
		{
			enemyKickingBomb = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Kicking_Bomb", ResourcesFolderPathHelper.ENEMY))) as GameObject).GetComponent<EnemyKickingBomb>();
		}
		else
		{
			enemyKickingBomb = this._bombsUnused[0];
			enemyKickingBomb.gameObject.SetActive(true);
			this._bombsUnused.Remove(enemyKickingBomb);
		}
		return enemyKickingBomb;
	}

	// Token: 0x060048A8 RID: 18600 RVA: 0x00141004 File Offset: 0x0013F204
	private void SpawnEgg()
	{
		this._deltaTime = 0f;
		CoreographyPenguin.Step step = this.Steps[this._step];
		EggPenguin.TypeEggEnum typeEggEnum;
		if (this._numBombSpawned < step.NumBombs)
		{
			typeEggEnum = EggPenguin.TypeEggEnum.BOMB;
		}
		else
		{
			typeEggEnum = EggPenguin.TypeEggEnum.PENGUIN;
		}
		this.IncrementSpawn(typeEggEnum);
		Transform spawn = this.GetSpawn();
		EggPenguin eggPenguin;
		if (this._eggsUnused.Count == 0)
		{
			eggPenguin = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("PenguinEgg", ResourcesFolderPathHelper.SPAWNERS)), spawn.position, spawn.transform.rotation) as GameObject).GetComponent<EggPenguin>();
		}
		else
		{
			eggPenguin = this._eggsUnused[0];
			eggPenguin.transform.position = spawn.position;
			eggPenguin.transform.rotation = spawn.transform.rotation;
			eggPenguin.gameObject.SetActive(true);
			this._eggsUnused.Remove(eggPenguin);
		}
		eggPenguin.Init(typeEggEnum, new CoreographyPenguin.NeedOverrideEgg(this.NeedOverrideCurrentEgg), new CoreographyPenguin.OverrideEgg(this.OverrideCurrentEgg), new CoreographyPenguin.BreakEggs(this.Penguin.BreakEgg), new CoreographyPenguin.CallbackBombCreate(this.CreateBomb), new CoreographyPenguin.CallbackBombDestroy(this.Penguin.DecrementBomb), new PenguinBoss.BossCanDestroyEgg(this.Penguin.CanDestroyEgg), new EnemyKickingBomb.RemoveKickingBall(this.RemoveKickingBomb), new EnemyKickingBomb.AddKickingBall(this.AddKickingBomb));
		eggPenguin.TargetBomb = this.Penguin.gameObject;
		this._spawnsUsed[eggPenguin] = spawn;
		if (this._numSpawnedObjects == step.NumberEggs)
		{
			step.currentPointer = 0;
			this._spawning = false;
		}
	}

	// Token: 0x060048A9 RID: 18601 RVA: 0x001411A4 File Offset: 0x0013F3A4
	private void SpawnInNextStep()
	{
		this._spawning = true;
	}

	// Token: 0x060048AA RID: 18602 RVA: 0x001411B0 File Offset: 0x0013F3B0
	private void DestroyAllEnemies()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			if (enemies[i] != null && enemies[i].Tier != IEnemy.EnemyTier.TBOSS)
			{
				enemies[i].InstantDeath();
			}
		}
	}

	// Token: 0x060048AB RID: 18603 RVA: 0x00141210 File Offset: 0x0013F410
	private void DestroyEnemy()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		if (enemies.Count == 0)
		{
			this._destroyAllEnemies = false;
			return;
		}
		IEnemy enemy = enemies[0];
		if (enemy != null && enemy.Tier != IEnemy.EnemyTier.TBOSS)
		{
			enemy.InstantDeath();
		}
		enemies.Remove(enemy);
		IGameController.IGCInstance.RemoveEnemy(enemy);
		if (enemies.Count == 0)
		{
			this._destroyAllEnemies = false;
		}
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x00141288 File Offset: 0x0013F488
	private void RemoveAllSpawnedEggs()
	{
		if (this.Penguin.IsDead())
		{
			this._destroyAllEnemies = true;
			this.DestroyAllBombs();
		}
		foreach (KeyValuePair<EggPenguin, Transform> keyValuePair in this._spawnsUsed)
		{
			EggPenguin key = keyValuePair.Key;
			if (key != null)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, key.transform.position + Vector3.up * 0.5f, -1);
				if (this.Penguin.IsDead())
				{
					UnityEngine.Object.Destroy(key.gameObject);
				}
				else
				{
					this._eggsUnused.Add(key);
					key.gameObject.SetActive(false);
				}
			}
		}
		this._spawnsUsed.Clear();
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x00141388 File Offset: 0x0013F588
	private void Update()
	{
		if (this._spawning)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this.Steps[this._step].DelayAppearEgg)
			{
				this.SpawnEgg();
			}
		}
		if (this._destroyAllEnemies)
		{
			this._framesToDestroyEnemies++;
			if (this._framesToDestroyEnemies % 1 == 0)
			{
				this.DestroyEnemy();
			}
		}
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x00141408 File Offset: 0x0013F608
	private void OnDrawGizmos()
	{
		if (this.Penguin)
		{
			Gizmos.DrawWireSphere(this.Penguin.transform.position, this.DistanceDamage);
		}
	}

	// Token: 0x040038CF RID: 14543
	private const int kFramesDelayDestroyEnemies = 1;

	// Token: 0x040038D0 RID: 14544
	private const int kAttemptsRandomSpawn = 5;

	// Token: 0x040038D1 RID: 14545
	public GameObject SpawnParent;

	// Token: 0x040038D2 RID: 14546
	public PenguinBoss Penguin;

	// Token: 0x040038D3 RID: 14547
	public float ForceImpactDamage = 5f;

	// Token: 0x040038D4 RID: 14548
	public float HeightDistanceDamage = 2f;

	// Token: 0x040038D5 RID: 14549
	public float DistanceDamage = 2f;

	// Token: 0x040038D6 RID: 14550
	[SerializeField]
	public List<CoreographyPenguin.Step> Steps = new List<CoreographyPenguin.Step>();

	// Token: 0x040038D7 RID: 14551
	private Dictionary<EggPenguin, Transform> _spawnsUsed = new Dictionary<EggPenguin, Transform>();

	// Token: 0x040038D8 RID: 14552
	private List<EnemyKickingBomb> _bombsInUse = new List<EnemyKickingBomb>();

	// Token: 0x040038D9 RID: 14553
	private List<EggPenguin> _eggsUnused = new List<EggPenguin>();

	// Token: 0x040038DA RID: 14554
	private List<EnemyKickingBomb> _bombsUnused = new List<EnemyKickingBomb>();

	// Token: 0x040038DB RID: 14555
	private Transform[] _listSpawners;

	// Token: 0x040038DC RID: 14556
	private int _step;

	// Token: 0x040038DD RID: 14557
	private int _numBombSpawned;

	// Token: 0x040038DE RID: 14558
	private int _numSpawnedObjects;

	// Token: 0x040038DF RID: 14559
	private int _activeBombs;

	// Token: 0x040038E0 RID: 14560
	private bool _spawning;

	// Token: 0x040038E1 RID: 14561
	private float _deltaTime;

	// Token: 0x040038E2 RID: 14562
	private int _framesToDestroyEnemies;

	// Token: 0x040038E3 RID: 14563
	private bool _destroyAllEnemies;

	// Token: 0x020009B1 RID: 2481
	[Serializable]
	public class Step
	{
		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060048B1 RID: 18609 RVA: 0x001414A8 File Offset: 0x0013F6A8
		// (set) Token: 0x060048B0 RID: 18608 RVA: 0x0014149C File Offset: 0x0013F69C
		public int currentPointer { get; set; }

		// Token: 0x040038E4 RID: 14564
		[SerializeField]
		public int NumberEggs = 4;

		// Token: 0x040038E5 RID: 14565
		[SerializeField]
		public int NumBombs = 2;

		// Token: 0x040038E6 RID: 14566
		[SerializeField]
		[Tooltip("0 is NONE,1 is PENGUIN, 2 is BOMB")]
		public int[] ForceEgg;

		// Token: 0x040038E7 RID: 14567
		[SerializeField]
		public float SpeedMovement = 10f;

		// Token: 0x040038E8 RID: 14568
		[SerializeField]
		public float AccelTime = 2f;

		// Token: 0x040038E9 RID: 14569
		[SerializeField]
		public float MaxRotation = 5f;

		// Token: 0x040038EA RID: 14570
		[SerializeField]
		public float MaxTimeStunned = 2f;

		// Token: 0x040038EB RID: 14571
		[SerializeField]
		public float DelayAppearEgg = 0.3f;

		// Token: 0x040038EC RID: 14572
		[SerializeField]
		public float TimeWaitingToSpawnEggs = 2f;
	}

	// Token: 0x02000E7C RID: 3708
	// (Invoke) Token: 0x06006FAE RID: 28590
	public delegate bool BreakEggs(EggPenguin egg);

	// Token: 0x02000E7D RID: 3709
	// (Invoke) Token: 0x06006FB2 RID: 28594
	public delegate bool NeedOverrideEgg();

	// Token: 0x02000E7E RID: 3710
	// (Invoke) Token: 0x06006FB6 RID: 28598
	public delegate EggPenguin.TypeEggEnum OverrideEgg();

	// Token: 0x02000E7F RID: 3711
	// (Invoke) Token: 0x06006FBA RID: 28602
	public delegate bool CallbackBombDestroy(EnemyKickingBomb bomb);

	// Token: 0x02000E80 RID: 3712
	// (Invoke) Token: 0x06006FBE RID: 28606
	public delegate void CallbackBombCreate(EnemyKickingBomb bomb);
}
