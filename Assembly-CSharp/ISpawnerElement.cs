using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C74 RID: 3188
public class ISpawnerElement : StackableElement
{
	// Token: 0x06005F30 RID: 24368 RVA: 0x001B7398 File Offset: 0x001B5598
	private void SpawnRandomOrMultipleGold()
	{
		if (GameData.Instance.NeedToSpawnRandomBalancedItems())
		{
			this.SpawnRandomDynamicResource();
		}
		else
		{
			this.SpawnMultipleGold();
		}
	}

	// Token: 0x06005F31 RID: 24369 RVA: 0x001B73C8 File Offset: 0x001B55C8
	private void SpawnRandomDynamicResource()
	{
		CampaignDynamicBalancingData dynamicBalancingData = GameData.Instance.GetDynamicBalancingData();
		this.ItemId = -1;
		this.SpawnObject = dynamicBalancingData.Resource.TypeResource;
		if (dynamicBalancingData.Resource.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(dynamicBalancingData.Resource.Type);
			this.boosterType = itemById.ItemType;
		}
		this.SpawnLocalResource();
	}

	// Token: 0x06005F32 RID: 24370 RVA: 0x001B7434 File Offset: 0x001B5634
	protected virtual bool DestroyParent()
	{
		return false;
	}

	// Token: 0x06005F33 RID: 24371 RVA: 0x001B7438 File Offset: 0x001B5638
	protected virtual bool HaveIdToSpawn()
	{
		return this.ItemId != -1;
	}

	// Token: 0x06005F34 RID: 24372 RVA: 0x001B7448 File Offset: 0x001B5648
	protected virtual void Spawn()
	{
		if (this.HaveIdToSpawn())
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData != null && !this.HavePickedResource())
			{
				this.SpawnResourceWithId();
			}
		}
		else
		{
			this.SpawnResourceWithoutId();
		}
	}

	// Token: 0x06005F35 RID: 24373 RVA: 0x001B74A0 File Offset: 0x001B56A0
	protected virtual void SpawnCoinIfPicked()
	{
		if (this.HaveIdToSpawn())
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData == null || this.HavePickedResource())
			{
				this.SpawnRandomOrMultipleGold();
			}
			else
			{
				this.SpawnResourceWithId();
			}
		}
		else if (this.SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			this.SpawnRandomOrMultipleGold();
		}
		else
		{
			this.SpawnResourceWithoutId();
		}
	}

	// Token: 0x06005F36 RID: 24374 RVA: 0x001B7518 File Offset: 0x001B5718
	protected virtual void SpawnDestroyIfPicked()
	{
		if (this.HaveIdToSpawn())
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData == null || this.HavePickedResource())
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				this.SpawnResourceWithId();
			}
		}
		else if (this.SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			this.SpawnResourceWithoutId();
		}
	}

	// Token: 0x06005F37 RID: 24375 RVA: 0x001B759C File Offset: 0x001B579C
	protected virtual void SpawnWithCoin(GameObject player)
	{
		if (this.HaveIdToSpawn())
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData == null || this.HavePickedResource())
			{
				this.SpawnCoin(base.gameObject);
			}
			else
			{
				this.SpawnResourceWithId();
			}
		}
		else if (this.SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			this.SpawnCoin(base.gameObject);
		}
		else
		{
			this.SpawnResourceWithoutId();
		}
	}

	// Token: 0x06005F38 RID: 24376 RVA: 0x001B7620 File Offset: 0x001B5820
	protected virtual bool HasSpecialUse()
	{
		return this.Use == SpawnerUse.USE_DYNAMIC_SPAWN;
	}

	// Token: 0x06005F39 RID: 24377 RVA: 0x001B762C File Offset: 0x001B582C
	protected virtual void SpawnResourceWithId()
	{
		if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			this.SpawnBooster();
		}
		else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.POTION)
		{
			this.SpawnBoosterByType(PowerUpType.HEALTH);
		}
		else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			this.SpawnRandomOrMultipleGold();
		}
		else
		{
			string prefab = GameResourcesManager.GetPrefab(this._spawnResourceData.ResourceToSpawn.TypeResource, 0);
			if (!string.IsNullOrEmpty(prefab))
			{
				this._instantiatedGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
				if (this._instantiatedGO != null)
				{
					if (this.HasSpecialUse())
					{
						this._instantiatedGO.transform.parent = base.gameObject.transform;
					}
					SpawnableResource component = this._instantiatedGO.GetComponent<SpawnableResource>();
					component.Initialize(this._spawnResourceData.ResourceToSpawn, this.ItemId, (!this.DestroyParent()) ? null : base.gameObject);
				}
			}
		}
	}

	// Token: 0x06005F3A RID: 24378 RVA: 0x001B7758 File Offset: 0x001B5958
	protected virtual void SpawnResourceWithoutId()
	{
		if (this.SpawnObject == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			this.SpawnRandomOrMultipleGold();
		}
		else
		{
			this.SpawnLocalResource();
		}
	}

	// Token: 0x06005F3B RID: 24379 RVA: 0x001B7778 File Offset: 0x001B5978
	private void SpawnLocalResource()
	{
		GameResourcesManager.ResourceType spawnObject = this.SpawnObject;
		switch (spawnObject)
		{
		case GameResourcesManager.ResourceType.POTION:
			this.SpawnBoosterByType(PowerUpType.HEALTH);
			break;
		default:
			if (spawnObject != GameResourcesManager.ResourceType.NONE)
			{
				this._resourceData = new ResourceData(this.SpawnObject, 1, 0, 0);
				string prefab = GameResourcesManager.GetPrefab(this.SpawnObject, 0);
				if (!string.IsNullOrEmpty(prefab))
				{
					this._instantiatedGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
					if (this._instantiatedGO != null)
					{
						if (this.HasSpecialUse())
						{
							this._instantiatedGO.transform.parent = base.gameObject.transform;
						}
						SpawnableResource component = this._instantiatedGO.GetComponent<SpawnableResource>();
						component.Initialize(this._resourceData, this.ItemId, (!this.DestroyParent()) ? null : base.gameObject);
					}
				}
			}
			break;
		case GameResourcesManager.ResourceType.BOOSTER:
			this.SpawnBooster();
			break;
		}
	}

	// Token: 0x06005F3C RID: 24380 RVA: 0x001B788C File Offset: 0x001B5A8C
	protected virtual bool HavePickedResource()
	{
		return UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).HasItemCollected(this._spawnResourceData.ResourceToSpawn.TypeResource, this.ItemId);
	}

	// Token: 0x06005F3D RID: 24381 RVA: 0x001B78C8 File Offset: 0x001B5AC8
	protected virtual void SpawnBooster()
	{
		PowerUpItem powerUpItem;
		if (this.ItemId == -1)
		{
			powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(this.boosterType, PowerUpCategory.PREMIUM);
		}
		else
		{
			powerUpItem = GameData.Instance.ItemManager.FindPowerUpById(this._spawnResourceData.ResourceToSpawn.Type);
		}
		this._instantiatedGO = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), base.transform.position, base.transform.rotation) as GameObject);
		if (this.HasSpecialUse())
		{
			this._instantiatedGO.transform.parent = base.gameObject.transform;
		}
		if (this._instantiatedGO != null && this._instantiatedGO.GetComponent<Booster>() != null)
		{
			this._instantiatedGO.GetComponent<Booster>().IsAffectedByGravity = false;
			this._instantiatedGO.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
		}
	}

	// Token: 0x06005F3E RID: 24382 RVA: 0x001B79CC File Offset: 0x001B5BCC
	private void SpawnBoosterByType(PowerUpType type)
	{
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(type, PowerUpCategory.PREMIUM);
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), base.transform.parent.position + Vector3.up * 1.5f, base.transform.parent.rotation) as GameObject;
		if (this.HasSpecialUse())
		{
			gameObject.transform.parent = base.gameObject.transform;
		}
		if (gameObject != null && gameObject.GetComponent<Booster>() != null)
		{
			gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
			gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
		}
	}

	// Token: 0x06005F3F RID: 24383 RVA: 0x001B7A98 File Offset: 0x001B5C98
	protected virtual void SpawnCoin(GameObject player)
	{
		DragonCharacterController component = player.GetComponent<DragonCharacterController>();
		GameObject gameObject;
		if (component != null)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up / 2f, true, null, proxyPlayer);
		}
		else
		{
			gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up / 2f, true, player, null);
		}
		ChestItemThrowPhysics chestItemThrowPhysics = gameObject.AddComponent<ChestItemThrowPhysics>();
		chestItemThrowPhysics.RewardRadius = 1f;
		MasterAudio.PlaySoundAndForget("GPCoinSpawn", 1f, null, 0f, null);
	}

	// Token: 0x06005F40 RID: 24384 RVA: 0x001B7B4C File Offset: 0x001B5D4C
	protected virtual void SpawnMultipleGold()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.MULTIPLE_GOLD, 1, 0, 0);
		string prefab = GameResourcesManager.GetPrefab(resourceData.TypeResource, 0);
		if (!string.IsNullOrEmpty(prefab))
		{
			this._instantiatedGO = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
			if (this._instantiatedGO != null)
			{
				if (this.HasSpecialUse())
				{
					this._instantiatedGO.transform.parent = base.gameObject.transform;
				}
				SpawnableResource component = this._instantiatedGO.GetComponent<SpawnableResource>();
				component.Initialize(resourceData, -1, (!this.DestroyParent()) ? null : base.gameObject);
			}
		}
	}

	// Token: 0x06005F41 RID: 24385 RVA: 0x001B7C04 File Offset: 0x001B5E04
	public void OnDrawGizmos()
	{
	}

	// Token: 0x04004FE9 RID: 20457
	public int ItemId = -1;

	// Token: 0x04004FEA RID: 20458
	public GameResourcesManager.ResourceType SpawnObject = GameResourcesManager.ResourceType.NONE;

	// Token: 0x04004FEB RID: 20459
	public PowerUpType boosterType = PowerUpType.NONE;

	// Token: 0x04004FEC RID: 20460
	public PotionType potionType = PotionType.NONE;

	// Token: 0x04004FED RID: 20461
	protected SpawnResourceData _spawnResourceData;

	// Token: 0x04004FEE RID: 20462
	protected ResourceData _resourceData;

	// Token: 0x04004FEF RID: 20463
	public SpawnerUse Use = SpawnerUse.USE_DYNAMIC_SPAWN;

	// Token: 0x04004FF0 RID: 20464
	protected GameObject _instantiatedGO;
}
