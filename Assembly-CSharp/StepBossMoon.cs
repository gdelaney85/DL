using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009AD RID: 2477
[Serializable]
public class StepBossMoon
{
	// Token: 0x040038AA RID: 14506
	[SerializeField]
	public List<GameObject> GroundToBreak = new List<GameObject>();

	// Token: 0x040038AB RID: 14507
	[SerializeField]
	public float RadiusToBreakGround = 10f;

	// Token: 0x040038AC RID: 14508
	[SerializeField]
	public float TimeDelayStartAsteroids = 2f;

	// Token: 0x040038AD RID: 14509
	[SerializeField]
	public float TimeMinBetweenAsteroids = 2f;

	// Token: 0x040038AE RID: 14510
	[SerializeField]
	public float TimeMaxBetweenAsteroids = 3f;

	// Token: 0x040038AF RID: 14511
	[SerializeField]
	public float TimeDashAttack = 2f;

	// Token: 0x040038B0 RID: 14512
	[SerializeField]
	public int NumberDashAttack = 4;

	// Token: 0x040038B1 RID: 14513
	[SerializeField]
	public float TimeBetweenDashes = 3f;

	// Token: 0x040038B2 RID: 14514
	[SerializeField]
	public float DelayDash = 2f;

	// Token: 0x040038B3 RID: 14515
	[SerializeField]
	public float PercentageAsteroids = 0.5f;

	// Token: 0x040038B4 RID: 14516
	[SerializeField]
	public int NumMaxAsteroid = 5;

	// Token: 0x040038B5 RID: 14517
	[SerializeField]
	public int NumAsteroidsBetweenBurst = 10;

	// Token: 0x040038B6 RID: 14518
	[SerializeField]
	public float WaitBetweenBurts = 5f;

	// Token: 0x040038B7 RID: 14519
	[SerializeField]
	public float ProjectileLifeTimeMax = 2f;

	// Token: 0x040038B8 RID: 14520
	[SerializeField]
	public float ProjectileLifeTimeMin = 2f;

	// Token: 0x040038B9 RID: 14521
	[SerializeField]
	public float DistanceToPredictionMovement;
}
