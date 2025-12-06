using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CE3 RID: 3299
public class ContainerShopResourceItems : MonoBehaviour
{
	// Token: 0x140000A3 RID: 163
	// (add) Token: 0x06006166 RID: 24934 RVA: 0x001C4F00 File Offset: 0x001C3100
	// (remove) Token: 0x06006167 RID: 24935 RVA: 0x001C4F1C File Offset: 0x001C311C
	public event EventHandler<ItemBoughtArgs> BuyButtonClicked;

	// Token: 0x06006168 RID: 24936 RVA: 0x001C4F38 File Offset: 0x001C3138
	public ContainerShopResourceItems Init(ShopItemData iapData)
	{
		this._iapData = iapData;
		this._childWidgets = new List<UIWidget>(this.BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		this.CreateShopItem();
		this.Refresh();
		return this;
	}

	// Token: 0x06006169 RID: 24937 RVA: 0x001C4F74 File Offset: 0x001C3174
	public ContainerShopResourceItems Init(PotionItem potionItem)
	{
		this._potionItem = potionItem;
		this._childWidgets = new List<UIWidget>(this.BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		this.Refresh();
		return this;
	}

	// Token: 0x0600616A RID: 24938 RVA: 0x001C4FA0 File Offset: 0x001C31A0
	public void CreateShopItem()
	{
		if (this._iapData != null)
		{
			this.backGrass.enabled = true;
			this.frontGrass.enabled = true;
			this.shadow.enabled = true;
			this._item = (UnityEngine.Object.Instantiate(ResourcesEx.Load(GameResourcesManager.GetUIPrefab(this._iapData.Type, 0))) as GameObject);
			this._item.transform.parent = this.ItemSprite.transform;
			this._item.transform.localScale = Vector3.one * 120f;
			this._item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			this.SpriteCrystal.spriteName = GameResourcesManager.GetIconResource(this._iapData.Type, 0);
			this.ItemSpriteIAP.spriteName = string.Empty;
			this.ItemSpriteIAP.gameObject.SetActive(false);
		}
		else if (this._potionItem != null)
		{
			this._item = (UnityEngine.Object.Instantiate(ResourcesEx.Load(this._potionItem.PrefabGUI)) as GameObject);
			this._item.transform.parent = this.ItemSprite.transform;
			this._item.transform.localScale = Vector3.one * 110f;
			this._item.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
			this._item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			this.ItemSpriteIAP.gameObject.SetActive(false);
		}
		this.Refresh();
	}

	// Token: 0x0600616B RID: 24939 RVA: 0x001C5154 File Offset: 0x001C3354
	private void LateUpdate()
	{
		if (this._item)
		{
			Vector3 position = this.ItemSprite.transform.position;
			this._item.transform.position = position;
		}
	}

	// Token: 0x0600616C RID: 24940 RVA: 0x001C5194 File Offset: 0x001C3394
	public void Refresh()
	{
		if (this._iapData != null)
		{
			if (this._iapData.Type == GameResourcesManager.ResourceType.RED_CRYSTAL)
			{
				this.NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.RedCrystals), false);
			}
			else if (this._iapData.Type == GameResourcesManager.ResourceType.LIVES)
			{
				this.NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Lives), false);
			}
			else if (this._iapData.Type == GameResourcesManager.ResourceType.KEY)
			{
				this.NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Keys), false);
			}
			this.PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.Gems), false);
			this.ItemNameLabel.SetKey(this._iapData.Name, false);
			this.amountLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(this._iapData.Amount), false);
			this.EnableButton(true);
		}
	}

	// Token: 0x0600616D RID: 24941 RVA: 0x001C529C File Offset: 0x001C349C
	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget uiwidget in this._childWidgets)
		{
			uiwidget.color = ((!isEnabled) ? this.disabledColor : this.defaultColor);
		}
		if (this.BuyButton)
		{
			this.BuyButton.isEnabled = isEnabled;
			this.BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	// Token: 0x0600616E RID: 24942 RVA: 0x001C534C File Offset: 0x001C354C
	public void OnBuyButtonClicked()
	{
		if (this._active && this.BuyButtonClicked != null)
		{
			if (this._iapData != null)
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(this.ItemKind, this._iapData.Id, string.Empty, this._item));
			}
			else if (this._potionItem != null)
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(SHOP_KIND.EXP_POTIONS, this._potionItem.ID, string.Empty, this._item));
			}
		}
	}

	// Token: 0x0600616F RID: 24943 RVA: 0x001C53E0 File Offset: 0x001C35E0
	private void OnDestroy()
	{
		if (this._item)
		{
			UnityEngine.Object.DestroyImmediate(this._item);
		}
	}

	// Token: 0x04005318 RID: 21272
	public SHOP_KIND ItemKind;

	// Token: 0x04005319 RID: 21273
	public UISprite ItemSprite;

	// Token: 0x0400531A RID: 21274
	public UISprite ItemSpriteIAP;

	// Token: 0x0400531B RID: 21275
	public UILabel ItemNameLabel;

	// Token: 0x0400531C RID: 21276
	public UILabel PriceLabel;

	// Token: 0x0400531D RID: 21277
	public UIWidget NumItemsUserOwnsContainer;

	// Token: 0x0400531E RID: 21278
	public UILabel NumItemsUserOwnsLabel;

	// Token: 0x0400531F RID: 21279
	public UIButton BuyButton;

	// Token: 0x04005320 RID: 21280
	public Color defaultColor = Color.white;

	// Token: 0x04005321 RID: 21281
	public Color disabledColor = Color.grey;

	// Token: 0x04005322 RID: 21282
	private GameObject _item;

	// Token: 0x04005323 RID: 21283
	private bool _active = true;

	// Token: 0x04005324 RID: 21284
	private ShopItemData _iapData;

	// Token: 0x04005325 RID: 21285
	private List<UIWidget> _childWidgets = new List<UIWidget>();

	// Token: 0x04005326 RID: 21286
	private PotionItem _potionItem;

	// Token: 0x04005327 RID: 21287
	public UISprite backGrass;

	// Token: 0x04005328 RID: 21288
	public UISprite frontGrass;

	// Token: 0x04005329 RID: 21289
	public UISprite shadow;

	// Token: 0x0400532A RID: 21290
	public UILabel freePercentLabel;

	// Token: 0x0400532B RID: 21291
	public UILabel amountLabel;

	// Token: 0x0400532C RID: 21292
	public UISprite SpriteCrystal;
}
