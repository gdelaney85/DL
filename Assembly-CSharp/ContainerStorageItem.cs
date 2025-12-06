using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CE5 RID: 3301
public class ContainerStorageItem : MonoBehaviour
{
	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x06006174 RID: 24948 RVA: 0x001C5438 File Offset: 0x001C3638
	// (remove) Token: 0x06006175 RID: 24949 RVA: 0x001C5454 File Offset: 0x001C3654
	public event EventHandler<ItemUsedArgs> UseItemButtonClicked;

	// Token: 0x06006176 RID: 24950 RVA: 0x001C5470 File Offset: 0x001C3670
	public ContainerStorageItem Init(int itemUserStateId)
	{
		base.transform.name = "CointainerStorageItem" + itemUserStateId;
		UIButton buyButton = this.BuyButton;
		buyButton.name = buyButton.name + itemUserStateId + string.Empty;
		this._itemData = GameData.Instance.GetItemById(itemUserStateId);
		this._childWidgets = new List<UIWidget>(this.BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		this.ItemSprite.spriteName = string.Empty;
		this._item = (UnityEngine.Object.Instantiate(ResourcesEx.Load(this._itemData.PrefabName)) as GameObject);
		this._item.transform.parent = base.transform;
		this._item.transform.localScale = Vector3.one * 110f;
		this._item.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
		this._item.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		InitializeBooster component = this._item.GetComponent<InitializeBooster>();
		component.SetUse(InitializeBooster.BoosterUse.GUI, null);
		this.OriginalButtonPosition = this.BuyButton.transform.localPosition;
		return this;
	}

	// Token: 0x06006177 RID: 24951 RVA: 0x001C55B0 File Offset: 0x001C37B0
	public GameObject GetItem()
	{
		return this._item;
	}

	// Token: 0x06006178 RID: 24952 RVA: 0x001C55B8 File Offset: 0x001C37B8
	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget uiwidget in this._childWidgets)
		{
			uiwidget.color = ((!isEnabled) ? this.BuyButton.disabledColor : this.BuyButton.defaultColor);
		}
		this.BuyButton.isEnabled = isEnabled;
		this.BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
	}

	// Token: 0x06006179 RID: 24953 RVA: 0x001C5664 File Offset: 0x001C3864
	public void EnableRecommended()
	{
		this.RecommendedSprite.gameObject.SetActive(true);
	}

	// Token: 0x0600617A RID: 24954 RVA: 0x001C5678 File Offset: 0x001C3878
	public void ChangeColorToYellow()
	{
		UISprite component = this.PriceLabel.transform.parent.GetComponent<UISprite>();
		component.spriteName = "bt-yellow";
		this.PriceLabel.transform.parent.parent.GetComponent<UIButton>().normalSprite = "bt-yellow";
	}

	// Token: 0x0600617B RID: 24955 RVA: 0x001C56CC File Offset: 0x001C38CC
	public void ChangeToBuy()
	{
		this.GemSprite.gameObject.SetActive(true);
		UISprite component = this.PriceLabel.transform.parent.GetComponent<UISprite>();
		component.spriteName = "bt-yellow";
		this.PriceLabel.transform.parent.parent.GetComponent<UIButton>().normalSprite = "bt-yellow";
		this.PriceLabel.SetText(this._itemData.PriceGems.ToString(), false);
		this.NumItemsUserOwnsLabel.gradientTop = Color.red;
		this.NumItemsUserOwnsLabel.gradientBottom = Color.red;
	}

	// Token: 0x0600617C RID: 24956 RVA: 0x001C5770 File Offset: 0x001C3970
	public void ReloadSelect()
	{
		this.PriceLabel.SetKey("Use", false);
	}

	// Token: 0x0600617D RID: 24957 RVA: 0x001C5784 File Offset: 0x001C3984
	public void OnUseButtonClicked()
	{
		if (this.UseItemButtonClicked != null)
		{
			this.UseItemButtonClicked(this, new ItemUsedArgs(this._itemData));
		}
	}

	// Token: 0x0600617E RID: 24958 RVA: 0x001C57B4 File Offset: 0x001C39B4
	private void LateUpdate()
	{
		if (this._item)
		{
			Vector3 position = this.ItemSprite.transform.position;
			this._item.transform.position = position;
		}
	}

	// Token: 0x0600617F RID: 24959 RVA: 0x001C57F4 File Offset: 0x001C39F4
	private void OnDestroy()
	{
		if (this._item)
		{
			UnityEngine.Object.DestroyImmediate(this._item);
		}
	}

	// Token: 0x0400532F RID: 21295
	public UISprite ItemSprite;

	// Token: 0x04005330 RID: 21296
	public UILabel ItemNameLabel;

	// Token: 0x04005331 RID: 21297
	public UILabel PriceLabel;

	// Token: 0x04005332 RID: 21298
	public UILabel NumItemsUserOwnsLabel;

	// Token: 0x04005333 RID: 21299
	public UIButton BuyButton;

	// Token: 0x04005334 RID: 21300
	public UISprite GemSprite;

	// Token: 0x04005335 RID: 21301
	public UISprite RecommendedSprite;

	// Token: 0x04005336 RID: 21302
	public UISprite Arrow;

	// Token: 0x04005337 RID: 21303
	public UIWidget ArrowPoint;

	// Token: 0x04005338 RID: 21304
	private GameObject _item;

	// Token: 0x04005339 RID: 21305
	private ItemData _itemData;

	// Token: 0x0400533A RID: 21306
	[HideInInspector]
	public Vector3 OriginalButtonPosition;

	// Token: 0x0400533B RID: 21307
	private List<UIWidget> _childWidgets = new List<UIWidget>();
}
