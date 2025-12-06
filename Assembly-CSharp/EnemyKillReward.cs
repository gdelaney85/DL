using System;
using UnityEngine;

// Token: 0x020009F5 RID: 2549
public class EnemyKillReward : MonoBehaviour
{
	// Token: 0x06004B72 RID: 19314 RVA: 0x00151C90 File Offset: 0x0014FE90
	private void Awake()
	{
		if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
		{
			this.Coins = 0;
		}
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x00151CAC File Offset: 0x0014FEAC
	public void Start()
	{
		this._enemy = base.gameObject.GetComponent<IEnemy>();
	}

	// Token: 0x06004B74 RID: 19316 RVA: 0x00151CC0 File Offset: 0x0014FEC0
	public void ThrowRewards()
	{
		if (this._enemy != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("ItemSpawner", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position, Quaternion.identity) as GameObject;
			if (gameObject != null)
			{
				ItemSpawner component = gameObject.GetComponent<ItemSpawner>();
				if (component != null)
				{
					component.Coins = this.Coins;
					component.ItemId = this.ItemId;
					component.SpawnObject = this.SpawnObject;
					component.boosterType = this.boosterType;
					component.potionType = this.potionType;
					component.ThrowRewards(this._enemy.GetKiller(), 0.1f);
				}
			}
		}
	}

	// Token: 0x04003AF3 RID: 15091
	public int ItemId = -1;

	// Token: 0x04003AF4 RID: 15092
	public GameResourcesManager.ResourceType SpawnObject = GameResourcesManager.ResourceType.NONE;

	// Token: 0x04003AF5 RID: 15093
	public PowerUpType boosterType;

	// Token: 0x04003AF6 RID: 15094
	public PotionType potionType;

	// Token: 0x04003AF7 RID: 15095
	protected SpawnResourceData _resourceData;

	// Token: 0x04003AF8 RID: 15096
	public int Coins;

	// Token: 0x04003AF9 RID: 15097
	private IEnemy _enemy;
}
