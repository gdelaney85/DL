using System;
using UnityEngine;

// Token: 0x02000B74 RID: 2932
public class BoxParameters : MonoBehaviour
{
	// Token: 0x060058A4 RID: 22692 RVA: 0x001927C4 File Offset: 0x001909C4
	public void OnDrawGizmos()
	{
	}

	// Token: 0x040049E3 RID: 18915
	public BoxDestruction typeDestruction;

	// Token: 0x040049E4 RID: 18916
	public int numHitsMax = 1;

	// Token: 0x040049E5 RID: 18917
	public GameResourcesManager.ResourceType SpawnObject;

	// Token: 0x040049E6 RID: 18918
	public GameResourcesManager.ResourceType EndSpawnObject;

	// Token: 0x040049E7 RID: 18919
	public PowerUpType boosterType = PowerUpType.NONE;

	// Token: 0x040049E8 RID: 18920
	public PotionType potionType = PotionType.NONE;

	// Token: 0x040049E9 RID: 18921
	public int ItemId = -1;
}
