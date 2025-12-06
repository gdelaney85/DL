using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BDA RID: 3034
public class ItemSpawner : ISpawnerElement
{
	// Token: 0x17000B01 RID: 2817
	// (get) Token: 0x06005B37 RID: 23351 RVA: 0x0019F078 File Offset: 0x0019D278
	// (set) Token: 0x06005B38 RID: 23352 RVA: 0x0019F080 File Offset: 0x0019D280
	public int Coins { get; set; }

	// Token: 0x17000B02 RID: 2818
	// (get) Token: 0x06005B39 RID: 23353 RVA: 0x0019F08C File Offset: 0x0019D28C
	// (set) Token: 0x06005B3A RID: 23354 RVA: 0x0019F094 File Offset: 0x0019D294
	public List<GameObject> Drops { get; set; }

	// Token: 0x06005B3B RID: 23355 RVA: 0x0019F0A0 File Offset: 0x0019D2A0
	public void ThrowRewards(ProxyPlayer owner, float gap)
	{
		this._owner = owner;
		this.Use = SpawnerUse.USE_STATIC_SPAWN;
		base.StartCoroutine(this.ThrowRewardsGap(gap));
	}

	// Token: 0x06005B3C RID: 23356 RVA: 0x0019F0C0 File Offset: 0x0019D2C0
	private IEnumerator ThrowRewardsGap(float gapTime)
	{
		if (this._owner != null)
		{
			for (int i = 0; i < this.Coins; i++)
			{
				this.SpawnCoin(this._owner.GetDragon().gameObject);
				yield return new WaitForSeconds(gapTime);
			}
		}
		if (this.SpawnObject != GameResourcesManager.ResourceType.GOLD)
		{
			this.Spawn();
			yield return new WaitForSeconds(gapTime);
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04004BD8 RID: 19416
	private ProxyPlayer _owner;
}
