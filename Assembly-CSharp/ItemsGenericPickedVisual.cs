using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AA9 RID: 2729
public class ItemsGenericPickedVisual : MonoBehaviour
{
	// Token: 0x060050BA RID: 20666 RVA: 0x00172610 File Offset: 0x00170810
	private void Awake()
	{
		this._defaultCellWidth = (int)this.gridContainer.cellWidth;
		this._defaultGridWidth = this.background.width;
		this._defaultGridHeight = this.background.height;
	}

	// Token: 0x060050BB RID: 20667 RVA: 0x00172654 File Offset: 0x00170854
	public void Reset()
	{
		this._isShown = false;
		this._timer = 0f;
		this._maxCapacity = false;
		this._items.Clear();
		this.ResetGrid(this._defaultGridWidth, this._defaultGridHeight);
		base.gameObject.transform.localPosition = Vector3.up * 400f;
	}

	// Token: 0x060050BC RID: 20668 RVA: 0x001726B8 File Offset: 0x001708B8
	private void ClearGrid()
	{
		List<Transform> childList = this.gridContainer.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			UnityEngine.Object.Destroy(childList[i].gameObject);
		}
		this.gridContainer.Reposition();
	}

	// Token: 0x060050BD RID: 20669 RVA: 0x00172704 File Offset: 0x00170904
	private void ResetGrid(int defaultWidth, int defaultHeight)
	{
		this.ClearGrid();
		this.background.height = defaultHeight;
		this.background.width = defaultWidth;
	}

	// Token: 0x060050BE RID: 20670 RVA: 0x00172724 File Offset: 0x00170924
	private void Update()
	{
		if (this._isShown)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (this._items[i] != null)
				{
					this._items[i].transform.localRotation = Quaternion.Euler(new Vector3(0f, this.KRotationSpeed * Time.time, 0f));
				}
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

	// Token: 0x060050BF RID: 20671 RVA: 0x00172858 File Offset: 0x00170A58
	public GameObject GetGameObjectCurrentNewWidget()
	{
		GameObject result;
		if (!this._maxCapacity)
		{
			result = NGUITools.AddChild(this.gridContainer.gameObject);
		}
		else
		{
			List<Transform> childList = this.gridContainer.GetChildList();
			GameObject gameObject = childList[0].gameObject;
			if (gameObject.transform.childCount > 0)
			{
				this.RemoveItems(gameObject.transform.GetChild(0).gameObject);
			}
			this.gridContainer.RemoveChild(childList[0]);
			UnityEngine.Object.Destroy(gameObject);
			this.gridContainer.Reposition();
			result = NGUITools.AddChild(this.gridContainer.gameObject);
		}
		this.gridContainer.Reposition();
		return result;
	}

	// Token: 0x060050C0 RID: 20672 RVA: 0x0017290C File Offset: 0x00170B0C
	public void CheckDestroyGameObject()
	{
		if ((float)this.gridContainer.transform.childCount >= 5f)
		{
			this._maxCapacity = true;
		}
	}

	// Token: 0x060050C1 RID: 20673 RVA: 0x0017293C File Offset: 0x00170B3C
	public void ShowCollectableItemInWidget(GameObject objectItem, GameObject widget)
	{
		objectItem.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		objectItem.transform.parent = widget.transform;
		objectItem.transform.localPosition = -Vector3.forward * 50f;
		objectItem.transform.localScale = Vector3.one * 35f;
		ItemsGenericPickedVisual.ShowFlareItemPicked(widget);
		this._items.Add(objectItem);
	}

	// Token: 0x060050C2 RID: 20674 RVA: 0x001729BC File Offset: 0x00170BBC
	public void RemoveItems(GameObject item)
	{
		this._items.Remove(item);
	}

	// Token: 0x060050C3 RID: 20675 RVA: 0x001729CC File Offset: 0x00170BCC
	private static void ShowFlareItemPicked(GameObject widget)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.GET_OBJECT_COIN, Vector3.zero, Quaternion.identity, widget.transform, -1);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.localPosition = Vector3.zero;
	}

	// Token: 0x060050C4 RID: 20676 RVA: 0x00172A1C File Offset: 0x00170C1C
	public Vector3 GetViewportPositionForSpawnItem(GameObject widget)
	{
		return this.MyCamera.WorldToViewportPoint(widget.transform.position);
	}

	// Token: 0x060050C5 RID: 20677 RVA: 0x00172A34 File Offset: 0x00170C34
	public void ShowAndHide()
	{
		this._timer = 0f;
		this._isShown = true;
		if (!this._maxCapacity)
		{
			this.background.width += this._defaultCellWidth;
		}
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

	// Token: 0x040040E1 RID: 16609
	private const float kMaxNumber = 5f;

	// Token: 0x040040E2 RID: 16610
	private const float OnScreenHeight = 259f;

	// Token: 0x040040E3 RID: 16611
	private const float OffScreenHeight = 400f;

	// Token: 0x040040E4 RID: 16612
	public Camera MyCamera;

	// Token: 0x040040E5 RID: 16613
	public UIWidget ContainerLeft;

	// Token: 0x040040E6 RID: 16614
	public UIWidget ContainerMiddleLeft;

	// Token: 0x040040E7 RID: 16615
	public UIWidget ContainerMiddle;

	// Token: 0x040040E8 RID: 16616
	public UIWidget ContainerMiddleRight;

	// Token: 0x040040E9 RID: 16617
	public UIWidget ContainerRight;

	// Token: 0x040040EA RID: 16618
	public UISprite background;

	// Token: 0x040040EB RID: 16619
	public UIGrid gridContainer;

	// Token: 0x040040EC RID: 16620
	[HideInInspector]
	public float KTimeShown = 3f;

	// Token: 0x040040ED RID: 16621
	private float KRotationSpeed = 60f;

	// Token: 0x040040EE RID: 16622
	private float kTimeFlaserAfter = 0.6f;

	// Token: 0x040040EF RID: 16623
	private List<GameObject> _items = new List<GameObject>();

	// Token: 0x040040F0 RID: 16624
	private int _defaultCellWidth;

	// Token: 0x040040F1 RID: 16625
	private int _defaultGridWidth;

	// Token: 0x040040F2 RID: 16626
	private int _defaultGridHeight;

	// Token: 0x040040F3 RID: 16627
	private bool _isShown;

	// Token: 0x040040F4 RID: 16628
	private float _timer;

	// Token: 0x040040F5 RID: 16629
	private bool _maxCapacity;
}
