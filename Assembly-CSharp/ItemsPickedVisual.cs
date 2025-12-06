using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AAA RID: 2730
public class ItemsPickedVisual : MonoBehaviour
{
	// Token: 0x060050C7 RID: 20679 RVA: 0x00172B24 File Offset: 0x00170D24
	public void Reset()
	{
		this._isShown = false;
		this._timer = 0f;
		this._spawnWidgets.Clear();
		this._items.Clear();
	}

	// Token: 0x060050C8 RID: 20680 RVA: 0x00172B5C File Offset: 0x00170D5C
	private void Update()
	{
		if (this._isShown)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				this._items[i].transform.localRotation = Quaternion.Euler(new Vector3(0f, this.kRotationSpeed * Time.time, 0f));
			}
			this._timer += Time.deltaTime;
			if (this._timer > this.KTimeShown)
			{
				if (this._timer > this.KTimeShown + this.kTimeFlaserAfter)
				{
					this._isShown = false;
				}
				else
				{
					iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
					{
						"position",
						Vector3.up * 400f,
						"time",
						0.5f,
						"easetype",
						"easeInQuad",
						"islocal",
						true
					}));
				}
			}
		}
	}

	// Token: 0x060050C9 RID: 20681 RVA: 0x00172C78 File Offset: 0x00170E78
	public void PlaceItem(int itemId, int spawnPoint)
	{
		this.ShowCollectableItemInWidget(new CollectableMapItemInfo(itemId, spawnPoint), this._spawnWidgets[spawnPoint], true);
		this.ShowFlareItemPicked(this._spawnWidgets[spawnPoint]);
	}

	// Token: 0x060050CA RID: 20682 RVA: 0x00172CB4 File Offset: 0x00170EB4
	private CollectableMapItemInfo GetCollectableItemInSpawnPosition(List<CollectableMapItemInfo> items, int spawnPosition)
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i].SpawnPoint == spawnPosition)
			{
				return items[i];
			}
		}
		return new CollectableMapItemInfo(-1, -1);
	}

	// Token: 0x060050CB RID: 20683 RVA: 0x00172CFC File Offset: 0x00170EFC
	private void ShowCollectableItemInWidget(CollectableMapItemInfo item, UIWidget widget, bool isNew)
	{
		this._spawnWidgets[item.SpawnPoint] = widget;
		bool flag = isNew;
		if (!isNew)
		{
			LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel);
			flag = levelUserStateById.ItemIsCollected(item.ItemId, item.SpawnPoint);
		}
		CollectableItemData collectableItemById = GameData.Instance.GetCollectableItemById(item.ItemId);
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(collectableItemById.Prefab), base.transform.position, Quaternion.identity);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		CollectableItem component = gameObject.GetComponent<CollectableItem>();
		component.InitializeUI(!flag);
		component.transform.parent = widget.transform;
		component.transform.localPosition = Vector3.zero;
		component.transform.localScale = Vector3.one * 70f;
		this._items.Add(component.gameObject);
	}

	// Token: 0x060050CC RID: 20684 RVA: 0x00172E00 File Offset: 0x00171000
	private void ShowFlareItemPicked(UIWidget widget)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Particle Item Disappear")) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.parent = widget.transform;
		gameObject.transform.localPosition = Vector3.zero;
		UnityEngine.Object.Destroy(gameObject, 3f);
	}

	// Token: 0x060050CD RID: 20685 RVA: 0x00172E64 File Offset: 0x00171064
	public void RemoveObjectAtSpawnPoint(int spawnPoint)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (object obj in this._spawnWidgets[spawnPoint].transform)
		{
			Transform transform = (Transform)obj;
			list.Add(transform.gameObject);
		}
		list.ForEach(delegate(GameObject child)
		{
			this._items.Remove(child);
		});
		list.ForEach(delegate(GameObject child)
		{
			UnityEngine.Object.Destroy(child);
		});
	}

	// Token: 0x060050CE RID: 20686 RVA: 0x00172F20 File Offset: 0x00171120
	public Vector3 GetViewportPositionForSpawnItem(int spawnPoint)
	{
		return this.MyCamera.WorldToViewportPoint(this._spawnWidgets[spawnPoint].transform.position);
	}

	// Token: 0x060050CF RID: 20687 RVA: 0x00172F50 File Offset: 0x00171150
	public Vector3 GetViewportPositionForSpawnItem(GameObject widget)
	{
		return this.MyCamera.WorldToViewportPoint(widget.transform.position);
	}

	// Token: 0x060050D0 RID: 20688 RVA: 0x00172F68 File Offset: 0x00171168
	public void ShowAndHide()
	{
		this._timer = 0f;
		this._isShown = true;
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			Vector3.up * 259f,
			"time",
			0.5f,
			"easetype",
			"easeOutQuad",
			"islocal",
			true
		}));
	}

	// Token: 0x040040F6 RID: 16630
	public Camera MyCamera;

	// Token: 0x040040F7 RID: 16631
	public UIWidget ContainerLeft;

	// Token: 0x040040F8 RID: 16632
	public UIWidget ContainerMiddleLeft;

	// Token: 0x040040F9 RID: 16633
	public UIWidget ContainerMiddle;

	// Token: 0x040040FA RID: 16634
	public UIWidget ContainerMiddleRight;

	// Token: 0x040040FB RID: 16635
	public UIWidget ContainerRight;

	// Token: 0x040040FC RID: 16636
	private Dictionary<int, UIWidget> _spawnWidgets = new Dictionary<int, UIWidget>();

	// Token: 0x040040FD RID: 16637
	private List<GameObject> _items = new List<GameObject>();

	// Token: 0x040040FE RID: 16638
	private float kRotationSpeed = 60f;

	// Token: 0x040040FF RID: 16639
	private float KTimeShown = 3f;

	// Token: 0x04004100 RID: 16640
	private float kTimeFlaserAfter = 0.6f;

	// Token: 0x04004101 RID: 16641
	private bool _isShown;

	// Token: 0x04004102 RID: 16642
	private float _timer;
}
