using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AEC RID: 2796
public class SPScrollView : MonoBehaviour
{
	// Token: 0x060052B4 RID: 21172 RVA: 0x0017D83C File Offset: 0x0017BA3C
	public void SetExtraBuffer(int val)
	{
		this.extraBuffer = val;
	}

	// Token: 0x060052B5 RID: 21173 RVA: 0x0017D848 File Offset: 0x0017BA48
	public void ClearTable()
	{
		foreach (Transform transform in this.itemsPool)
		{
			transform.parent = null;
			transform.localPosition = -10000f * Vector3.up;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		this.itemsPool.Clear();
		this.scrollView.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x060052B6 RID: 21174 RVA: 0x0017D8EC File Offset: 0x0017BAEC
	public void InitTableView(ArrayList inDataList, bool fixedSize = true)
	{
		this.RefreshPool();
		this.infoList = inDataList;
		this.dataTracker.Clear();
		for (int i = 0; i < this.infoList.Count; i++)
		{
			Transform itemFromPool = this.GetItemFromPool(i);
			if (!(itemFromPool != null))
			{
				break;
			}
			this.InitListItemWithIndex(itemFromPool, i, i);
		}
		this.panel.RebuildAllDrawCalls();
	}

	// Token: 0x060052B7 RID: 21175 RVA: 0x0017D960 File Offset: 0x0017BB60
	private Transform GetItemFromPool(int i)
	{
		if (i >= 0 && i < this.poolSize)
		{
			this.itemsPool[i].gameObject.SetActive(true);
			return this.itemsPool[i];
		}
		return null;
	}

	// Token: 0x060052B8 RID: 21176 RVA: 0x0017D9A8 File Offset: 0x0017BBA8
	private IEnumerator RepositionList()
	{
		yield return new WaitForSeconds(0.05f);
		yield break;
	}

	// Token: 0x060052B9 RID: 21177 RVA: 0x0017D9BC File Offset: 0x0017BBBC
	public void RefreshPool()
	{
		this.poolSize = (int)(this.scrollView.GetComponent<UIPanel>().baseClipRegion.w / (float)this.sizeCell) + this.extraBuffer;
		for (int i = 0; i < this.poolSize; i++)
		{
			GameObject gameObject;
			if (i < this.itemsPool.Count)
			{
				gameObject = this.itemsPool[i].gameObject;
			}
			else
			{
				gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemPrefab);
				this.itemsPool.Add(gameObject.transform);
			}
			Transform transform = gameObject.transform;
			transform.gameObject.SetActive(false);
			SPScrollItemView component = transform.GetComponent<SPScrollItemView>();
			component.itemNumber = i;
			component.sizeCell = this.sizeCell;
			transform.name = "item" + i;
			if (this.gridView != null)
			{
				transform.parent = this.gridView.transform;
			}
			else
			{
				transform.parent = this.scrollView.transform;
			}
			transform.localScale = Vector3.one;
			transform.localPosition = new Vector3(0f, (float)(-(float)this.GetSumSizes(i)), 0f);
		}
	}

	// Token: 0x060052BA RID: 21178 RVA: 0x0017DAFC File Offset: 0x0017BCFC
	public void AddElement(object anObject)
	{
		this.infoList.Add(anObject);
	}

	// Token: 0x060052BB RID: 21179 RVA: 0x0017DB0C File Offset: 0x0017BD0C
	private void InitListItemWithIndex(Transform item, int dataIndex, int poolIndex)
	{
		item.GetComponent<SPScrollItemView>().itemDataIndex = dataIndex;
		item.GetComponent<SPScrollItemView>().listPopulator = this;
		item.GetComponent<SPScrollItemView>().panel = this.panel;
		UIWidget component = item.gameObject.GetComponent<UIWidget>();
		component.updateAnchors = UIRect.AnchorUpdate.OnStart;
		if (!component.isAnchored)
		{
			int num = (int)this.scrollView.gameObject.GetComponent<UIPanel>().GetViewSize().y - this.GetSumSizes(dataIndex);
			component.SetAnchor(this.scrollView.gameObject, 0, num - this.sizeCell, 0, -this.GetSumSizes(dataIndex));
			component.ResetAndUpdateAnchors();
		}
		else
		{
			component.transform.localPosition = new Vector3(0f, (float)(-(float)this.GetSumSizes(dataIndex)), 0f);
		}
		this.FillCell(item, dataIndex);
		if (this.dataTracker.ContainsKey(this.itemsPool[poolIndex].GetComponent<SPScrollItemView>().itemDataIndex))
		{
			this.dataTracker[this.itemsPool[poolIndex].GetComponent<SPScrollItemView>().itemDataIndex] = this.itemsPool[poolIndex].GetComponent<SPScrollItemView>().itemNumber;
		}
		else
		{
			this.dataTracker.Add(this.itemsPool[poolIndex].GetComponent<SPScrollItemView>().itemDataIndex, this.itemsPool[poolIndex].GetComponent<SPScrollItemView>().itemNumber);
		}
	}

	// Token: 0x060052BC RID: 21180 RVA: 0x0017DC94 File Offset: 0x0017BE94
	public void FillCell(Transform t, int withIndex)
	{
		if (this.popDel != null)
		{
			this.popDel(t, withIndex);
		}
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x0017DCB0 File Offset: 0x0017BEB0
	private void OnDestroy()
	{
		if (this.popDel != null)
		{
			this.popDel = null;
		}
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x0017DCC4 File Offset: 0x0017BEC4
	public IEnumerator ItemIsInvisible(int itemNumber)
	{
		if (this.isUpdatingList)
		{
			yield return null;
		}
		this.isUpdatingList = true;
		if (this.infoList.Count > this.poolSize)
		{
			Transform item = this.itemsPool[itemNumber];
			int itemDataIndex = 0;
			itemDataIndex = item.GetComponent<SPScrollItemView>().itemDataIndex;
			int indexToCheck = 0;
			SPScrollItemView infItem = null;
			if (this.dataTracker.ContainsKey(itemDataIndex + 1))
			{
				infItem = this.itemsPool[(int)this.dataTracker[itemDataIndex + 1]].GetComponent<SPScrollItemView>();
				if (infItem != null && infItem.verifyVisibility())
				{
					indexToCheck = itemDataIndex - this.extraBuffer / 2;
					if (this.dataTracker.ContainsKey(indexToCheck))
					{
						for (int i = indexToCheck; i >= 0; i--)
						{
							if (!this.dataTracker.ContainsKey(i))
							{
								break;
							}
							infItem = this.itemsPool[(int)this.dataTracker[i]].GetComponent<SPScrollItemView>();
							if (infItem != null && !infItem.verifyVisibility())
							{
								item = this.itemsPool[(int)this.dataTracker[i]];
								if (i + this.poolSize < this.infoList.Count && i > -1)
								{
									this.PrepareListItemWithIndex(item, i + this.poolSize, i);
								}
							}
						}
					}
				}
			}
			if (this.dataTracker.ContainsKey(itemDataIndex - 1))
			{
				infItem = this.itemsPool[(int)this.dataTracker[itemDataIndex - 1]].GetComponent<SPScrollItemView>();
				if (infItem != null && infItem.verifyVisibility())
				{
					indexToCheck = itemDataIndex + this.extraBuffer / 2;
					if (this.dataTracker.ContainsKey(indexToCheck))
					{
						for (int j = indexToCheck; j < this.infoList.Count; j++)
						{
							if (!this.dataTracker.ContainsKey(j))
							{
								break;
							}
							infItem = this.itemsPool[(int)this.dataTracker[j]].GetComponent<SPScrollItemView>();
							if (infItem != null && !infItem.verifyVisibility())
							{
								item = this.itemsPool[(int)this.dataTracker[j]];
								if (j - this.poolSize > -1 && j < this.infoList.Count)
								{
									this.PrepareListItemWithIndex(item, j - this.poolSize, j);
								}
							}
						}
					}
				}
			}
		}
		this.isUpdatingList = false;
		yield break;
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x0017DCF0 File Offset: 0x0017BEF0
	private int GetSumSizes(int toIndex = -1)
	{
		int num = 0;
		for (int i = 0; i < this.itemsPool.Count; i++)
		{
			if (toIndex != -1 && i == toIndex)
			{
				break;
			}
			num += this.itemsPool[i].GetComponent<SPScrollItemView>().sizeCell;
		}
		return num;
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x0017DD48 File Offset: 0x0017BF48
	public void UpdateInfoShown()
	{
		for (int i = 0; i < this.itemsPool.Count; i++)
		{
			this.FillCell(this.itemsPool[i], this.itemsPool[i].GetComponent<SPScrollItemView>().itemDataIndex);
		}
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x0017DD9C File Offset: 0x0017BF9C
	private void PrepareListItemWithIndex(Transform item, int newIndex, int oldIndex)
	{
		if (newIndex < oldIndex)
		{
			item.localPosition += new Vector3(0f, (float)this.GetSumSizes(-1), 0f);
		}
		else
		{
			item.localPosition -= new Vector3(0f, (float)this.GetSumSizes(-1), 0f);
		}
		item.GetComponent<SPScrollItemView>().itemDataIndex = newIndex;
		item.name = "item" + newIndex;
		this.FillCell(item, newIndex);
		this.dataTracker.Add(newIndex, (int)this.dataTracker[oldIndex]);
		this.dataTracker.Remove(oldIndex);
	}

	// Token: 0x0400435F RID: 17247
	public GameObject scrollView;

	// Token: 0x04004360 RID: 17248
	public GameObject gridView;

	// Token: 0x04004361 RID: 17249
	public UIPanel panel;

	// Token: 0x04004362 RID: 17250
	[HideInInspector]
	public GameObject itemPrefab;

	// Token: 0x04004363 RID: 17251
	private List<Transform> itemsPool = new List<Transform>();

	// Token: 0x04004364 RID: 17252
	public int poolSize = 6;

	// Token: 0x04004365 RID: 17253
	public int sizeCell = 50;

	// Token: 0x04004366 RID: 17254
	private int extraBuffer = 10;

	// Token: 0x04004367 RID: 17255
	[HideInInspector]
	public SPScrollView.PopulateDelegate popDel;

	// Token: 0x04004368 RID: 17256
	private ArrayList infoList;

	// Token: 0x04004369 RID: 17257
	private Hashtable dataTracker = new Hashtable();

	// Token: 0x0400436A RID: 17258
	private bool isUpdatingList;

	// Token: 0x02000E93 RID: 3731
	// (Invoke) Token: 0x0600700A RID: 28682
	[HideInInspector]
	public delegate void PopulateDelegate(Transform item, int dataIndex);
}
