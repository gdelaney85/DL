using System;
using UnityEngine;

// Token: 0x020009B2 RID: 2482
public class CoreographySamurai : MonoBehaviour
{
	// Token: 0x170008A1 RID: 2209
	// (get) Token: 0x060048B3 RID: 18611 RVA: 0x001414D8 File Offset: 0x0013F6D8
	public bool StepsIsValid
	{
		get
		{
			return this.Steps != null;
		}
	}

	// Token: 0x060048B4 RID: 18612 RVA: 0x001414E8 File Offset: 0x0013F6E8
	private void Start()
	{
		BossPresentationDialogEffect component = base.GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(new Action(this.InitCoregraphy));
		this.SetMaxShurikens();
	}

	// Token: 0x060048B5 RID: 18613 RVA: 0x00141514 File Offset: 0x0013F714
	private void SetMaxShurikens()
	{
		if (!this.StepsIsValid)
		{
			return;
		}
		for (int i = 0; i < this.Steps.Length; i++)
		{
			this._maxShurikens = Mathf.Max(this._maxShurikens, this.Steps[i].NumberShurikensPerWave);
		}
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x00141564 File Offset: 0x0013F764
	public void InitCoregraphy()
	{
		if (!this.StepsIsValid)
		{
			return;
		}
		this.Walls.SetActive(true);
		this._endPosition = this.EndPositionTarget.transform.position;
		this._endPosition = PhysicsHelper.GetGroundCollision(this._endPosition, 10f, 0.25f);
		this.AddParameters();
		this.Samurai.Init();
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x001415CC File Offset: 0x0013F7CC
	private bool NeedSpawnShuriken(bool followPlayer)
	{
		return (followPlayer && this.Steps[this._step].NumberWavesFollowingPlayer > 0) || (!followPlayer && this.Steps[this._step].NumberWaves > 0);
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x00141618 File Offset: 0x0013F818
	private void IncrementStep()
	{
		if (!this.StepsIsValid)
		{
			return;
		}
		this._step++;
		this._step = Mathf.Min(this._step, this.Steps.Length - 1);
		this.AddParameters();
	}

	// Token: 0x060048B9 RID: 18617 RVA: 0x00141658 File Offset: 0x0013F858
	private void AddParameters()
	{
		CoreographySamurai.Step step = this.Steps[this._step];
		this.Samurai.InitParameters(step.NumberShurikensPerWave, step.NumberWaves, step.NumberShurikensPerWaveFollowingPlayer, step.NumberWavesFollowingPlayer, step.PrechargeTime, step.StaticRotationTime, step.JumpToCenterTime, step.ChargeSpeed, step.AccelTime, step.RotationInCharge, step.TimeChasePlayer, step.DelayBeforeTwister, step.FadeTwisterTime, step.DelayBetweenWaves, step.DelayBetweenShurikens, step.AimPlayer, step.DelayBetweenWavesFollowPlayer, step.DelayBetweenShurikensFollowPlayer, this.NamePrefabProjectile, step.VelocityShuriken, step.LifeTimeShuriken, step.TimeStunned, this._endPosition, new Action(this.IncrementStep), new CoreographySamurai.ChargingShuriken(this.NeedSpawnShuriken));
	}

	// Token: 0x060048BA RID: 18618 RVA: 0x00141720 File Offset: 0x0013F920
	private void Update()
	{
		if (this._spawnShurikens)
		{
			if (!this.StepsIsValid)
			{
				this._spawnShurikens = false;
				return;
			}
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime > 0.5f)
			{
				this._deltaTime = 0f;
				this._spawnShurikens = this.Samurai.SpawnShurikenInPool(this._maxShurikens, this.NamePrefabProjectile);
			}
		}
	}

	// Token: 0x040038EE RID: 14574
	private const float kTimeSpawnShuriken = 0.5f;

	// Token: 0x040038EF RID: 14575
	public SamuraiBoss Samurai;

	// Token: 0x040038F0 RID: 14576
	public string NamePrefabProjectile = "Shuriken";

	// Token: 0x040038F1 RID: 14577
	public GameObject Walls;

	// Token: 0x040038F2 RID: 14578
	[SerializeField]
	public CoreographySamurai.Step[] Steps;

	// Token: 0x040038F3 RID: 14579
	public GameObject EndPositionTarget;

	// Token: 0x040038F4 RID: 14580
	private int _step;

	// Token: 0x040038F5 RID: 14581
	private Vector3 _endPosition = Vector3.zero;

	// Token: 0x040038F6 RID: 14582
	private bool _spawnShurikens = true;

	// Token: 0x040038F7 RID: 14583
	private float _deltaTime;

	// Token: 0x040038F8 RID: 14584
	private int _maxShurikens;

	// Token: 0x020009B3 RID: 2483
	[Serializable]
	public class Step
	{
		// Token: 0x040038F9 RID: 14585
		[SerializeField]
		public float StaticRotationTime = 2f;

		// Token: 0x040038FA RID: 14586
		[SerializeField]
		public float JumpToCenterTime = 2f;

		// Token: 0x040038FB RID: 14587
		[SerializeField]
		public float PrechargeTime = 2f;

		// Token: 0x040038FC RID: 14588
		[SerializeField]
		public float AccelTime = 2f;

		// Token: 0x040038FD RID: 14589
		[SerializeField]
		public float ChargeSpeed = 10f;

		// Token: 0x040038FE RID: 14590
		[Tooltip("Degrees rotated by the enemy per frame")]
		[SerializeField]
		public float RotationInCharge = 5f;

		// Token: 0x040038FF RID: 14591
		[Tooltip("-1 is infinite, 0 straight line, 1 chases player 1 second")]
		[SerializeField]
		public float TimeChasePlayer;

		// Token: 0x04003900 RID: 14592
		[SerializeField]
		public float TimeStunned = 2f;

		// Token: 0x04003901 RID: 14593
		[SerializeField]
		public float DelayBeforeTwister = 2f;

		// Token: 0x04003902 RID: 14594
		[SerializeField]
		public float FadeTwisterTime = 2f;

		// Token: 0x04003903 RID: 14595
		[SerializeField]
		public int NumberShurikensPerWave = 8;

		// Token: 0x04003904 RID: 14596
		[SerializeField]
		public int NumberWaves = 1;

		// Token: 0x04003905 RID: 14597
		[SerializeField]
		public int NumberShurikensPerWaveFollowingPlayer = 4;

		// Token: 0x04003906 RID: 14598
		[SerializeField]
		public int NumberWavesFollowingPlayer = 2;

		// Token: 0x04003907 RID: 14599
		[SerializeField]
		[Tooltip("0, all at same time. 0,2 small delay between them")]
		public float DelayBetweenShurikens = 0.5f;

		// Token: 0x04003908 RID: 14600
		[SerializeField]
		public float DelayBetweenWaves = 2f;

		// Token: 0x04003909 RID: 14601
		[SerializeField]
		public float DelayBetweenShurikensFollowPlayer = 0.5f;

		// Token: 0x0400390A RID: 14602
		[SerializeField]
		public float DelayBetweenWavesFollowPlayer = 2f;

		// Token: 0x0400390B RID: 14603
		[SerializeField]
		public bool AimPlayer;

		// Token: 0x0400390C RID: 14604
		[SerializeField]
		public float VelocityShuriken = 7f;

		// Token: 0x0400390D RID: 14605
		[SerializeField]
		public float LifeTimeShuriken = 3f;
	}

	// Token: 0x02000E81 RID: 3713
	// (Invoke) Token: 0x06006FC2 RID: 28610
	public delegate bool ChargingShuriken(bool followPlayer);
}
