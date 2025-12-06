using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B7B RID: 2939
public class DynamicBox : Box
{
	// Token: 0x060058BB RID: 22715 RVA: 0x00192C20 File Offset: 0x00190E20
	private void Start()
	{
		this.IdBox = Box.TypeBox.Dynamic;
		BoxParameters component = base.transform.parent.GetComponent<BoxParameters>();
		if (component)
		{
			this.typeDestruction = component.typeDestruction;
			this.numHitsMax = component.numHitsMax;
			this.SpawnObject = component.SpawnObject;
			this.EndSpawnObject = component.EndSpawnObject;
			this.boosterType = component.boosterType;
			this.ItemId = component.ItemId;
		}
		if (this.HasMagnet)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxMagnetZone", ResourcesFolderPathHelper.BOXES)), base.transform.parent.position, base.transform.parent.rotation) as GameObject;
			gameObject.transform.parent = base.transform.parent;
			gameObject.transform.position -= Vector3.up * 2f;
		}
		base.InitBox();
	}

	// Token: 0x060058BC RID: 22716 RVA: 0x00192D24 File Offset: 0x00190F24
	protected override void OnHit()
	{
		if (this._destroyed)
		{
			return;
		}
		base.OnHit();
		this._canInstantiateCollider = (this.numHitsMax > 1);
		base.Init();
		this._numHits++;
		if (this._isPhysicAttack)
		{
			this._targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.SetYSpeed(0f);
		}
		GameResourcesManager.ResourceType localTypeSpawn = this.SpawnObject;
		this._hit = true;
		if (this._numHits == this.numHitsMax)
		{
			if (this._callbackDestroyed != null)
			{
				if (base.transform.parent != null)
				{
					this._callbackDestroyed(base.transform.parent.gameObject);
				}
				else
				{
					this._callbackDestroyed(base.gameObject);
				}
			}
			this._destroyed = true;
			base.StartCoroutine(this.OnDestroyBox());
			localTypeSpawn = this.EndSpawnObject;
			this._lastHit = true;
		}
		base.StartCoroutine(this.OnSpawn(localTypeSpawn));
	}

	// Token: 0x060058BD RID: 22717 RVA: 0x00192E34 File Offset: 0x00191034
	private bool HavePickedResource(GameResourcesManager.ResourceType localTypeSpawn)
	{
		return UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).HasItemCollected(this._spawnResourceData.ResourceToSpawn.TypeResource, this.ItemId);
	}

	// Token: 0x060058BE RID: 22718 RVA: 0x00192E70 File Offset: 0x00191070
	private bool HaveIdToSpawn()
	{
		return this.ItemId != -1;
	}

	// Token: 0x060058BF RID: 22719 RVA: 0x00192E80 File Offset: 0x00191080
	private IEnumerator OnSpawn(GameResourcesManager.ResourceType localTypeSpawn)
	{
		yield return new WaitForSeconds(this.timeRebount / 2f);
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOX);
		if (this.HaveIdToSpawn() && this._lastHit)
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData == null || this.HavePickedResource(localTypeSpawn))
			{
				this.SpawnRandomOrMultipleGold();
			}
			else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.GOLD)
			{
				this.SpawnCoin();
			}
			else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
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
					GameObject instantiated = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), this.GetSpawnPosition(), Quaternion.identity);
					if (instantiated != null)
					{
						SpawnableResource spawn = instantiated.GetComponent<SpawnableResource>();
						spawn.Initialize(this._spawnResourceData.ResourceToSpawn, this.ItemId, null);
					}
				}
			}
		}
		else if (localTypeSpawn == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			this.SpawnRandomOrMultipleGold();
		}
		else
		{
			this.SpawnLocalResource(localTypeSpawn);
		}
		yield break;
	}

	// Token: 0x060058C0 RID: 22720 RVA: 0x00192EAC File Offset: 0x001910AC
	private void SpawnLocalResource(GameResourcesManager.ResourceType localTypeSpawn)
	{
		switch (localTypeSpawn + 1)
		{
		case GameResourcesManager.ResourceType.GOLD:
			return;
		case GameResourcesManager.ResourceType.GEMS:
			this.SpawnCoin();
			return;
		case GameResourcesManager.ResourceType.ENERGY:
			this.SpawnBoosterByType(PowerUpType.HEALTH);
			return;
		case GameResourcesManager.ResourceType.DRAGON:
			this.SpawnBooster();
			return;
		}
		this._resourceData = new ResourceData(localTypeSpawn, 1, 0, 0);
		string prefab = GameResourcesManager.GetPrefab(localTypeSpawn, 0);
		if (!string.IsNullOrEmpty(prefab))
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), this.GetSpawnPosition(), Quaternion.identity);
			if (gameObject != null)
			{
				SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
				component.Initialize(this._resourceData, this.ItemId, null);
			}
		}
	}

	// Token: 0x060058C1 RID: 22721 RVA: 0x00192F7C File Offset: 0x0019117C
	private void SpawnParticlesOnDestroy(bool isBlockedBox)
	{
		if (isBlockedBox)
		{
			if (this.IsGift)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_breaking"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
			else
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle Kindling"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
		}
		else if (this.IsGift)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_breaking"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		}
		else
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle box break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		}
	}

	// Token: 0x060058C2 RID: 22722 RVA: 0x00193080 File Offset: 0x00191280
	protected virtual IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(this.timeRebount);
		EventDelegate.Execute(this.OnBoxHit);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		if (this.typeDestruction == BoxDestruction.BlockedBox)
		{
			UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxBlocked", ResourcesFolderPathHelper.BOXES)), this._startPosition, base.transform.parent.rotation);
			this.SpawnParticlesOnDestroy(true);
		}
		else
		{
			this.SpawnParticlesOnDestroy(false);
		}
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
		yield break;
	}

	// Token: 0x060058C3 RID: 22723 RVA: 0x0019309C File Offset: 0x0019129C
	private void SpawnDynamicResource()
	{
		if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			this.SpawnBooster();
		}
		else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.POTION)
		{
			this.SpawnBoosterByType(PowerUpType.HEALTH);
		}
		else
		{
			string prefab = GameResourcesManager.GetPrefab(this._spawnResourceData.ResourceToSpawn.TypeResource, 0);
			if (!string.IsNullOrEmpty(prefab))
			{
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), this.GetSpawnPosition(), Quaternion.identity);
				if (gameObject != null)
				{
					SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
					component.Initialize(this._spawnResourceData.ResourceToSpawn, this.ItemId, null);
				}
			}
		}
	}

	// Token: 0x060058C4 RID: 22724 RVA: 0x00193158 File Offset: 0x00191358
	public override void InstantlyDestroy()
	{
		if (this._spawnedReward)
		{
			return;
		}
		this._spawnedReward = true;
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		GameResourcesManager.ResourceType endSpawnObject = this.EndSpawnObject;
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOX);
		if (this.ItemId != -1)
		{
			this._spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(this.ItemId);
			if (this._spawnResourceData == null || this.HavePickedResource(endSpawnObject))
			{
				this.SpawnRandomOrMultipleGold();
			}
			else if (this._spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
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
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), this.GetSpawnPosition(), Quaternion.identity);
					if (gameObject != null)
					{
						SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
						component.Initialize(this._spawnResourceData.ResourceToSpawn, this.ItemId, null);
					}
				}
			}
		}
		else
		{
			GameResourcesManager.ResourceType resourceType = endSpawnObject;
			switch (resourceType + 1)
			{
			case GameResourcesManager.ResourceType.GOLD:
				break;
			case GameResourcesManager.ResourceType.GEMS:
				this.SpawnCoin();
				break;
			default:
				if (resourceType != GameResourcesManager.ResourceType.MULTIPLE_GOLD)
				{
					this._resourceData = new ResourceData(endSpawnObject, 1, 0, 0);
					string prefab2 = GameResourcesManager.GetPrefab(endSpawnObject, 0);
					if (!string.IsNullOrEmpty(prefab2))
					{
						GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab2), this.GetSpawnPosition(), Quaternion.identity);
						if (gameObject2 != null)
						{
							SpawnableResource component2 = gameObject2.GetComponent<SpawnableResource>();
							component2.Initialize(this._resourceData, this.ItemId, null);
						}
					}
				}
				else
				{
					this.SpawnRandomOrMultipleGold();
				}
				break;
			case GameResourcesManager.ResourceType.ENERGY:
				this.SpawnBoosterByType(PowerUpType.HEALTH);
				break;
			case GameResourcesManager.ResourceType.DRAGON:
				this.SpawnBooster();
				break;
			}
		}
		if (this.typeDestruction == BoxDestruction.BlockedBox)
		{
			UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxBlocked", ResourcesFolderPathHelper.BOXES)), base.transform.position, base.transform.rotation);
			this.SpawnParticlesOnDestroy(true);
		}
		else
		{
			this.SpawnParticlesOnDestroy(false);
		}
		base.InstantlyDestroy();
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x060058C5 RID: 22725 RVA: 0x00193428 File Offset: 0x00191628
	private void FixedUpdate()
	{
		base.UpdatePhysicMovement();
	}

	// Token: 0x060058C6 RID: 22726 RVA: 0x00193430 File Offset: 0x00191630
	private Vector3 GetSpawnPosition()
	{
		if (this.IsGift)
		{
			return base.transform.parent.position;
		}
		return base.transform.parent.position + Vector3.up * 1.25f;
	}

	// Token: 0x060058C7 RID: 22727 RVA: 0x00193480 File Offset: 0x00191680
	private void SpawnBooster()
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
		if (powerUpItem == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), this.GetSpawnPosition(), base.transform.parent.rotation) as GameObject;
		if (gameObject != null && gameObject.GetComponent<Booster>() != null)
		{
			gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
			gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
		}
	}

	// Token: 0x060058C8 RID: 22728 RVA: 0x0019354C File Offset: 0x0019174C
	private void SpawnBoosterByType(PowerUpType type)
	{
		if (type != PowerUpType.NONE)
		{
			PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(type, PowerUpCategory.PREMIUM);
			if (powerUpItem == null)
			{
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), this.GetSpawnPosition(), base.transform.parent.rotation) as GameObject;
			if (gameObject != null && gameObject.GetComponent<Booster>() != null)
			{
				gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
				gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
			}
		}
	}

	// Token: 0x060058C9 RID: 22729 RVA: 0x001935E4 File Offset: 0x001917E4
	private void SpawnCoin()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnBox", ResourcesFolderPathHelper.COINS)), this.GetSpawnPosition(), Quaternion.identity) as GameObject;
		gameObject.GetComponent<CoinSpawn>().directionSpawn = base.transform.up;
		MasterAudio.PlaySoundAndForget("GPCoinSpawn", 1f, null, 0f, null);
	}

	// Token: 0x060058CA RID: 22730 RVA: 0x00193650 File Offset: 0x00191850
	private void SpawnRandomOrMultipleGold()
	{
		if (GameData.Instance.NeedToSpawnRandomBalancedItems())
		{
			this.SpawnRandomDynamicResource();
		}
		else
		{
			this.SpawnMultipleGoldCoin();
		}
	}

	// Token: 0x060058CB RID: 22731 RVA: 0x00193680 File Offset: 0x00191880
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
		this.SpawnLocalResource(dynamicBalancingData.Resource.TypeResource);
	}

	// Token: 0x060058CC RID: 22732 RVA: 0x001936F4 File Offset: 0x001918F4
	private void SpawnMultipleGoldCoin()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.MULTIPLE_GOLD, 1, 0, 0);
		string prefab = GameResourcesManager.GetPrefab(resourceData.TypeResource, 0);
		if (!string.IsNullOrEmpty(prefab))
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(prefab), this.GetSpawnPosition(), Quaternion.identity);
			if (gameObject != null)
			{
				SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
				component.Initialize(resourceData, -1, null);
			}
		}
	}

	// Token: 0x060058CD RID: 22733 RVA: 0x0019375C File Offset: 0x0019195C
	private void OnTriggerEnter(Collider other)
	{
		if (!this._hit && other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() > 0f)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				this._targetHit = proxyPlayer;
				this.OnHit();
			}
		}
	}

	// Token: 0x060058CE RID: 22734 RVA: 0x001937BC File Offset: 0x001919BC
	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		this._isPhysicAttack = isPhysicAttack;
		this._numHits = this.numHitsMax - 1;
		this._targetHit = IGameController.IGCInstance.PlayerControllerProxyRef;
		this.OnHit();
	}

	// Token: 0x060058CF RID: 22735 RVA: 0x001937EC File Offset: 0x001919EC
	protected override void OnFinishActionMovementBox()
	{
		this._targetHit = null;
	}

	// Token: 0x040049F3 RID: 18931
	private const float kOffsetSpawnObject = 1.25f;

	// Token: 0x040049F4 RID: 18932
	public int numHitsMax = 1;

	// Token: 0x040049F5 RID: 18933
	public int ItemId = -1;

	// Token: 0x040049F6 RID: 18934
	public bool HasMagnet = true;

	// Token: 0x040049F7 RID: 18935
	public bool IsGift;

	// Token: 0x040049F8 RID: 18936
	private int _numHits;

	// Token: 0x040049F9 RID: 18937
	private GameResourcesManager.ResourceType SpawnObject;

	// Token: 0x040049FA RID: 18938
	private GameResourcesManager.ResourceType EndSpawnObject;

	// Token: 0x040049FB RID: 18939
	private PowerUpType boosterType = PowerUpType.NONE;

	// Token: 0x040049FC RID: 18940
	private ProxyPlayer _targetHit;

	// Token: 0x040049FD RID: 18941
	private SpawnResourceData _spawnResourceData;

	// Token: 0x040049FE RID: 18942
	private ResourceData _resourceData;

	// Token: 0x040049FF RID: 18943
	private bool _lastHit;

	// Token: 0x04004A00 RID: 18944
	private bool _spawnedReward;
}
