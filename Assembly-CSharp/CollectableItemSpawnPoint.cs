using System;
using UnityEngine;

// Token: 0x02000C59 RID: 3161
public class CollectableItemSpawnPoint : MonoBehaviour
{
	// Token: 0x06005EB6 RID: 24246 RVA: 0x001B444C File Offset: 0x001B264C
	private void Start()
	{
		if (this.visualization)
		{
			this.visualization.SetActive(false);
		}
		CollectableItemsLevelData collectableItemPerSpawnPoint = GameData.Instance.GetCollectableItemPerSpawnPoint(UserState.Instance.CurrentLevel, this.spawnPoint);
		if (collectableItemPerSpawnPoint != null)
		{
			CollectableItemData collectableItemById = GameData.Instance.GetCollectableItemById(collectableItemPerSpawnPoint.CollectableItemId);
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(collectableItemById.Prefab), base.transform.position, Quaternion.identity);
			CollectableItem component = gameObject.GetComponent<CollectableItem>();
			component.Initialize(collectableItemById.Id, this.spawnPoint);
			if (base.transform.parent != null)
			{
				component.transform.parent = base.transform.parent;
			}
			Shadow shadow = gameObject.AddComponent<Shadow>();
			shadow.Scale = 0.45f;
			shadow.OnReload();
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04004F77 RID: 20343
	public int spawnPoint;

	// Token: 0x04004F78 RID: 20344
	public GameObject visualization;

	// Token: 0x04004F79 RID: 20345
	private int _collectableItemId;
}
