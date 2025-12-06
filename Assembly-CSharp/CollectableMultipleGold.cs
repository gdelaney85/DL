using System;
using UnityEngine;

// Token: 0x02000C5B RID: 3163
public class CollectableMultipleGold : SpawnableResource
{
	// Token: 0x06005EBC RID: 24252 RVA: 0x001B457C File Offset: 0x001B277C
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.MULTIPLE_GOLD;
	}

	// Token: 0x06005EBD RID: 24253 RVA: 0x001B4580 File Offset: 0x001B2780
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.MULTIPLE_GOLD;
	}

	// Token: 0x06005EBE RID: 24254 RVA: 0x001B4584 File Offset: 0x001B2784
	protected override void Init()
	{
		this._maxSpawns = (int)GameData.Instance.GetGlobalSettingsByKey("multiple_gold_resource_reward", (float)this._maxSpawns);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COINS);
		base.Init();
	}

	// Token: 0x06005EBF RID: 24255 RVA: 0x001B45C0 File Offset: 0x001B27C0
	private void Update()
	{
		if (this._end)
		{
			return;
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (Vector3.SqrMagnitude(base.transform.position - proxyPlayer.GetDragon().transform.position) <= this.FollowDistanceSqrt)
			{
				this.StartSpawn(proxyPlayer);
			}
		}
	}

	// Token: 0x06005EC0 RID: 24256 RVA: 0x001B4644 File Offset: 0x001B2844
	private void StartSpawn(ProxyPlayer player)
	{
		this.PlayCatchSound();
		if (this.HaveIdToSpawn())
		{
			this.StoreInGameController();
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position, -1);
		}
		this.insideCoin.SetActive(false);
		this.outsideCoin.SetActive(false);
		this._end = true;
		GameObject gameObject = new GameObject("SpawnedCoins");
		ThowMultipleCoins thowMultipleCoins = gameObject.AddComponent<ThowMultipleCoins>();
		thowMultipleCoins.MaxCoinsToThrow = this._maxSpawns;
		thowMultipleCoins.Target = player;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04004F7A RID: 20346
	public GameObject insideCoin;

	// Token: 0x04004F7B RID: 20347
	public GameObject outsideCoin;

	// Token: 0x04004F7C RID: 20348
	private int _maxSpawns = 10;

	// Token: 0x04004F7D RID: 20349
	private float FollowDistanceSqrt = 5.0625f;

	// Token: 0x04004F7E RID: 20350
	private bool _end;
}
