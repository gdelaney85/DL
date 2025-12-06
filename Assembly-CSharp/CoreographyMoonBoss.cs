using System;
using System.Collections.Generic;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x020009AF RID: 2479
public class CoreographyMoonBoss : MonoBehaviour
{
	// Token: 0x1700089F RID: 2207
	// (get) Token: 0x0600488C RID: 18572 RVA: 0x00140328 File Offset: 0x0013E528
	public bool StepsIsValid
	{
		get
		{
			return this.Steps != null;
		}
	}

	// Token: 0x0600488D RID: 18573 RVA: 0x00140338 File Offset: 0x0013E538
	private void Start()
	{
		if (this.Steps.Length > 0)
		{
			for (int i = 0; i < this.Steps.Length; i++)
			{
				for (int j = 0; j < this.Steps[i].GroundToBreak.Count; j++)
				{
					this._groundDestroyed.Add(new GroundDestroyed(this.Steps[i].GroundToBreak[j]));
				}
			}
		}
		this._asteroidPrefab = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.NameAsteroidPrefab, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this._asteroidPrefab.CreatePool(5);
		this._rockPrefab = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.NameRockPrefab, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this._rockPrefab.CreatePool(5);
		this._shadowPrefab = (Resources.Load(ResourcesFolderPathHelper.GetFullPath("EnemyShadow", ResourcesFolderPathHelper.ENEMY_PARTICLES)) as GameObject);
		this._shadowPrefab.CreatePool(5);
		BossPresentationDialogEffect component = base.GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(new Action(this.InitCoregraphy));
	}

	// Token: 0x0600488E RID: 18574 RVA: 0x00140450 File Offset: 0x0013E650
	private bool ExistInStep(GameObject ground)
	{
		List<GameObject> groundToBreak = this.Steps[this._step].GroundToBreak;
		for (int i = 0; i < groundToBreak.Count; i++)
		{
			if (groundToBreak[i] == ground)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600488F RID: 18575 RVA: 0x0014049C File Offset: 0x0013E69C
	private void AddGroundDestroyed(GameObject ground)
	{
		if (!this.ExistInStep(ground))
		{
			return;
		}
		for (int i = 0; i < this._groundDestroyed.Count; i++)
		{
			if (this._groundDestroyed[i].IsSameGameObject(ground))
			{
				this._groundDestroyed[i].IsDestroyed = true;
			}
		}
		this.RemoveFromList(ground);
	}

	// Token: 0x06004890 RID: 18576 RVA: 0x00140504 File Offset: 0x0013E704
	private bool IsDestroyedGround(GameObject ground)
	{
		for (int i = 0; i < this._groundDestroyed.Count; i++)
		{
			if (this._groundDestroyed[i].IsSameGameObject(ground))
			{
				return this._groundDestroyed[i].IsDestroyed;
			}
		}
		return false;
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x00140558 File Offset: 0x0013E758
	public void InitCoregraphy()
	{
		if (!this.StepsIsValid)
		{
			return;
		}
		this.AddParameters();
		this.Boss.ResetBlockShoot();
		this.Boss.Init();
	}

	// Token: 0x06004892 RID: 18578 RVA: 0x00140590 File Offset: 0x0013E790
	private void IncrementStep()
	{
		if (!this.StepsIsValid)
		{
			return;
		}
		if (this._step + 1 < this.Steps.Length)
		{
			for (int i = 0; i < this.Steps[this._step].GroundToBreak.Count; i++)
			{
				this.Steps[this._step + 1].GroundToBreak.Add(this.Steps[this._step].GroundToBreak[i]);
			}
		}
		this._step++;
		this._step = Mathf.Min(this._step, this.Steps.Length - 1);
		this.AddParameters();
	}

	// Token: 0x06004893 RID: 18579 RVA: 0x00140648 File Offset: 0x0013E848
	private GameObject GetGround(GameObject player, float distanceMax)
	{
		GameObject gameObject = null;
		float num = 1E+09f;
		List<GameObject> groundToBreak = this.Steps[this._step].GroundToBreak;
		for (int i = 0; i < groundToBreak.Count; i++)
		{
			float num2 = Vector3.SqrMagnitude(groundToBreak[i].transform.position - player.transform.position);
			if (groundToBreak[i].activeSelf && num2 < distanceMax * distanceMax && num2 < num && !this.IsDestroyedGround(groundToBreak[i]) && !this._groundBlockedToChosen.Contains(groundToBreak[i]))
			{
				gameObject = groundToBreak[i];
				num = num2;
			}
		}
		this._groundBlockedToChosen.Add(gameObject);
		return gameObject;
	}

	// Token: 0x06004894 RID: 18580 RVA: 0x00140714 File Offset: 0x0013E914
	private void ReleaseGround(GameObject ground)
	{
		if (this._groundBlockedToChosen.Contains(ground))
		{
			this._groundBlockedToChosen.Remove(ground);
		}
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x00140734 File Offset: 0x0013E934
	private GameObject GetGroundRock(GameObject player, float distanceMax)
	{
		GameObject gameObject = null;
		float num = 1E+09f;
		for (int i = 0; i < this.NonDestroyableGround.childCount; i++)
		{
			GameObject gameObject2 = this.NonDestroyableGround.GetChild(i).gameObject;
			float num2 = Vector3.SqrMagnitude(gameObject2.transform.position - player.transform.position);
			if (num2 < num && !this._groundBlockedToChosen.Contains(gameObject2))
			{
				gameObject = gameObject2;
				num = num2;
			}
		}
		this._groundBlockedToChosen.Add(gameObject);
		return gameObject;
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x001407C4 File Offset: 0x0013E9C4
	private Vector3 GetStartPoint(GameObject dragon)
	{
		if (this.SpawnProjectilesPoints == null || this.SpawnProjectilesPoints.childCount == 0)
		{
			return Vector3.zero;
		}
		float num = 1E+10f;
		Vector3 result = Vector3.zero;
		for (int i = 0; i < this.SpawnProjectilesPoints.childCount; i++)
		{
			Transform child = this.SpawnProjectilesPoints.GetChild(i);
			float num2 = Vector3.SqrMagnitude(dragon.transform.position - child.position);
			if (num2 < num)
			{
				num = num2;
				result = child.position;
			}
		}
		return result;
	}

	// Token: 0x06004897 RID: 18583 RVA: 0x00140860 File Offset: 0x0013EA60
	private void RemoveFromList(GameObject ground)
	{
		this.Steps[this._step].GroundToBreak.Remove(ground);
	}

	// Token: 0x06004898 RID: 18584 RVA: 0x0014087C File Offset: 0x0013EA7C
	private void InstantiateProjectile(bool isAsteroid, bool applyOffsetHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy)
	{
		GameObject gameObject;
		if (isAsteroid)
		{
			gameObject = this._asteroidPrefab.Spawn(positionStart);
		}
		else
		{
			gameObject = this._rockPrefab.Spawn(positionStart);
		}
		gameObject.SetActive(true);
		Asteroid component = gameObject.GetComponent<Asteroid>();
		positionEnd = PhysicsHelper.GetGroundCollision(positionEnd, 20f, 10f);
		Vector3 a = (!applyOffsetHeight) ? positionEnd : (positionEnd + Vector3.up);
		float num = UnityEngine.Random.Range(this.Steps[this._step].ProjectileLifeTimeMin, this.Steps[this._step].ProjectileLifeTimeMax);
		float speed = Vector3.Distance(a, positionStart) / num;
		Vector3 normalized = (a - positionStart).normalized;
		if (component)
		{
			GameObject gameObject2 = this._shadowPrefab.Spawn(positionEnd + Vector3.up * 0.01f);
			if (!PhysicsHelper.IsGroundCollision(positionEnd + Vector3.up * 0.01f, 2f))
			{
				gameObject2.gameObject.SetActive(false);
			}
			gameObject2.transform.localScale = Vector3.one * 1.6f;
			component.Init(positionStart, normalized, speed, isAsteroid, false, gameObject2, new CoreographyMoonBoss.ReleaseGroundCallback(this.ReleaseGround), groundToDestroy);
			gameObject.transform.rotation = Quaternion.LookRotation(normalized);
		}
	}

	// Token: 0x06004899 RID: 18585 RVA: 0x001409DC File Offset: 0x0013EBDC
	private void AddParameters()
	{
		StepBossMoon stepBossMoon = this.Steps[this._step];
		this.Boss.InitParameters(stepBossMoon.TimeDashAttack, stepBossMoon.NumberDashAttack, stepBossMoon.TimeBetweenDashes, stepBossMoon.DelayDash, stepBossMoon.NumAsteroidsBetweenBurst, stepBossMoon.WaitBetweenBurts, stepBossMoon.TimeMinBetweenAsteroids, stepBossMoon.TimeMaxBetweenAsteroids, stepBossMoon.TimeDelayStartAsteroids, stepBossMoon.RadiusToBreakGround, stepBossMoon.GroundToBreak.Count, stepBossMoon.NumMaxAsteroid, stepBossMoon.PercentageAsteroids, stepBossMoon.DistanceToPredictionMovement, new CoreographyMoonBoss.AddDestroyableGroundCallback(this.RemoveFromList), new CoreographyMoonBoss.GetGroundCallback(this.GetGround), new CoreographyMoonBoss.GetGroundCallback(this.GetGroundRock), new CoreographyMoonBoss.GetSpawnAsteroid(this.GetStartPoint), new CoreographyMoonBoss.InstantiateProjectileCallback(this.InstantiateProjectile), new Action(this.IncrementStep));
	}

	// Token: 0x040038BC RID: 14524
	private const float kOffsetHeightShadowInGround = 2f;

	// Token: 0x040038BD RID: 14525
	private const float kSizeShadow = 1.6f;

	// Token: 0x040038BE RID: 14526
	private const int kNumberStartRocks = 5;

	// Token: 0x040038BF RID: 14527
	private const float kOffsetHeight = 10f;

	// Token: 0x040038C0 RID: 14528
	private const float kTimeSpawnShuriken = 0.5f;

	// Token: 0x040038C1 RID: 14529
	private const float kOffsetShadow = 0.01f;

	// Token: 0x040038C2 RID: 14530
	private const string kShadowName = "EnemyShadow";

	// Token: 0x040038C3 RID: 14531
	public MoonBoss Boss;

	// Token: 0x040038C4 RID: 14532
	public string NameRockPrefab = "Rock";

	// Token: 0x040038C5 RID: 14533
	public string NameAsteroidPrefab = "Asteroid";

	// Token: 0x040038C6 RID: 14534
	[SerializeField]
	public StepBossMoon[] Steps;

	// Token: 0x040038C7 RID: 14535
	public Transform NonDestroyableGround;

	// Token: 0x040038C8 RID: 14536
	public Transform SpawnProjectilesPoints;

	// Token: 0x040038C9 RID: 14537
	private List<GroundDestroyed> _groundDestroyed = new List<GroundDestroyed>();

	// Token: 0x040038CA RID: 14538
	private List<GameObject> _groundBlockedToChosen = new List<GameObject>();

	// Token: 0x040038CB RID: 14539
	private int _step;

	// Token: 0x040038CC RID: 14540
	private GameObject _asteroidPrefab;

	// Token: 0x040038CD RID: 14541
	private GameObject _rockPrefab;

	// Token: 0x040038CE RID: 14542
	private GameObject _shadowPrefab;

	// Token: 0x02000E77 RID: 3703
	// (Invoke) Token: 0x06006F9A RID: 28570
	public delegate void AddDestroyableGroundCallback(GameObject ground);

	// Token: 0x02000E78 RID: 3704
	// (Invoke) Token: 0x06006F9E RID: 28574
	public delegate GameObject GetGroundCallback(GameObject player, float distance);

	// Token: 0x02000E79 RID: 3705
	// (Invoke) Token: 0x06006FA2 RID: 28578
	public delegate Vector3 GetSpawnAsteroid(GameObject player);

	// Token: 0x02000E7A RID: 3706
	// (Invoke) Token: 0x06006FA6 RID: 28582
	public delegate void ReleaseGroundCallback(GameObject ground);

	// Token: 0x02000E7B RID: 3707
	// (Invoke) Token: 0x06006FAA RID: 28586
	public delegate void InstantiateProjectileCallback(bool isAsteroid, bool needApplyHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy);
}
