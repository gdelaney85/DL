using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CE2 RID: 3298
public class ContainerShopItem : MonoBehaviour
{
	// Token: 0x140000A2 RID: 162
	// (add) Token: 0x0600614F RID: 24911 RVA: 0x001C414C File Offset: 0x001C234C
	// (remove) Token: 0x06006150 RID: 24912 RVA: 0x001C4168 File Offset: 0x001C2368
	public event EventHandler<ItemBoughtArgs> BuyButtonClicked;

	// Token: 0x17000B3F RID: 2879
	// (get) Token: 0x06006151 RID: 24913 RVA: 0x001C4184 File Offset: 0x001C2384
	// (set) Token: 0x06006152 RID: 24914 RVA: 0x001C418C File Offset: 0x001C238C
	public BaseItem ItemUserState { get; set; }

	// Token: 0x06006153 RID: 24915 RVA: 0x001C4198 File Offset: 0x001C2398
	public ContainerShopItem Init(BaseItem itemUserState)
	{
		this.ItemUserState = itemUserState;
		this._childWidgets = new List<UIWidget>(this.BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		this.CreateShopItem();
		return this;
	}

	// Token: 0x06006154 RID: 24916 RVA: 0x001C41D0 File Offset: 0x001C23D0
	public ContainerShopItem Init(IAPData iapData)
	{
		this._iapData = iapData;
		this._childWidgets = new List<UIWidget>(this.BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		this.Refresh();
		return this;
	}

	// Token: 0x06006155 RID: 24917 RVA: 0x001C41FC File Offset: 0x001C23FC
	public void CreateShopItem()
	{
		if (this.ItemUserState != null)
		{
			this._item = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(this.ItemUserState.PrefabGUIName, ResourcesFolderPathHelper.COLLECTABLES))) as GameObject);
			this._item.transform.parent = this.ItemSprite.transform;
			this._item.transform.localScale = Vector3.one * 120f;
			this._item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			this.ItemSpriteIAP.gameObject.SetActive(false);
		}
		else
		{
			this.ItemSprite.spriteName = string.Empty;
			this.ItemSpriteIAP.gameObject.SetActive(true);
			this.ItemSpriteIAP.mainTexture = (Resources.Load("IAP/" + this._iapData.ImageName) as Texture);
		}
		this.Refresh();
	}

	// Token: 0x06006156 RID: 24918 RVA: 0x001C42FC File Offset: 0x001C24FC
	private void UpdateVideoAdInfo()
	{
		if (this._iapData != null && this._iapData.VideoAd)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.cooldown.SetActive(false);
				this.BuyButton.isEnabled |= !this._waitingVideoAd;
				this.PriceLabel.SetKey("tid_popup_watch_a_trailer_get_a_live", false);
			}
			else
			{
				this.cooldown.SetActive(true);
				this.PriceLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft()), false);
				this.BuyButton.isEnabled = false;
			}
		}
	}

	// Token: 0x06006157 RID: 24919 RVA: 0x001C43B0 File Offset: 0x001C25B0
	private void UpdateFlashOfferInfo()
	{
		if (this._iapData != null && this._iapData.Id == GameData.Instance.OfferManager.Offer.IDPackOffered)
		{
			int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
			if (!GameData.Instance.OfferManager.CanBeBought)
			{
				this.OfferRay.SetActive(false);
				this.OfferObject.SetActive(false);
				this.BuyButton.gameObject.SetActive(true);
				this.Refresh();
			}
			else if (remainingTime != this.remOfferTime)
			{
				this.remOfferTime = remainingTime;
				this.OfferTimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)remainingTime), false);
			}
		}
	}

	// Token: 0x06006158 RID: 24920 RVA: 0x001C446C File Offset: 0x001C266C
	private void LateUpdate()
	{
		if (this._item)
		{
			Vector3 position = this.ItemSprite.transform.position;
			this._item.transform.position = position;
		}
		this.UpdateVideoAdInfo();
		this.UpdateFlashOfferInfo();
	}

	// Token: 0x06006159 RID: 24921 RVA: 0x001C44B8 File Offset: 0x001C26B8
	private bool HasSetOfferElements()
	{
		if (!GameData.Instance.OfferManager.CanBeBought || !GameData.Instance.OfferManager.Offer.ShowOfferShop)
		{
			return false;
		}
		if (this._iapData.Id != GameData.Instance.OfferManager.Offer.IDPackOffered)
		{
			return false;
		}
		this.backGrass.enabled = false;
		this.frontGrass.enabled = false;
		this.shadow.enabled = false;
		this.OfferRay.SetActive(true);
		this.OfferObject.SetActive(true);
		this.BuyButton.gameObject.SetActive(false);
		this.remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
		this.OfferPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(GameData.Instance.OfferManager.Offer.OfferID), false);
		this.OfferCrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(this._iapData.IapId), false);
		this.OfferPercentageLabel.SetKey("tid_offer_percent", false, new string[]
		{
			GameData.Instance.OfferManager.Offer.DiscountNumber.ToString()
		});
		this.OfferTimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)this.remOfferTime), false);
		this.NumItemsUserOwnsContainer.gameObject.SetActive(false);
		this.ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.Gems), false);
		this.ItemSpriteIAP.gameObject.SetActive(true);
		this.ItemSpriteIAP.mainTexture = (Resources.Load("IAP/" + GameData.Instance.OfferManager.Offer.OfferImageName) as Texture);
		this.ItemSpriteTypeIAPGem.enabled = true;
		this.EnableButton(true);
		return true;
	}

	// Token: 0x0600615A RID: 24922 RVA: 0x001C4690 File Offset: 0x001C2890
	private void SetItemInfo()
	{
		this.PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.ItemUserState.Price), false);
		this.NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.ItemUserState.Amount), false);
		this.ItemNameLabel.SetKey(this.ItemUserState.Name, false);
		this.ItemSpriteIAP.gameObject.SetActive(false);
		this.ItemSpriteNumberIAP.gameObject.SetActive(false);
		this.backgroundTop.SetActive(false);
		this.StaticBuyForLabel.Clear();
		this.backGrass.enabled = true;
		this.frontGrass.enabled = true;
		this.shadow.enabled = true;
		if (this.ItemUserState.BuyUsing == PayMethod.COINS)
		{
			this.CurrencySprite.enabled = true;
			this.GemSprite.enabled = false;
		}
		else
		{
			this.CurrencySprite.enabled = false;
			this.GemSprite.enabled = true;
		}
		this.EnableButton(this.ItemUserState.ShopButtonCanBuyItem);
	}

	// Token: 0x0600615B RID: 24923 RVA: 0x001C47A0 File Offset: 0x001C29A0
	private void SetVideoAdPurchaseInfo()
	{
		if (this._iapData.VideoAd)
		{
			ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
			if (!ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				this.cooldown.SetActive(true);
				this.BuyButton.isEnabled = false;
			}
			this.backgroundTop.SetActive(false);
			this.info.SetActive(true);
		}
	}

	// Token: 0x0600615C RID: 24924 RVA: 0x001C4810 File Offset: 0x001C2A10
	private void SetConversionPurchaseInfo()
	{
		this.ItemSpriteTypeIAPCoin.gameObject.SetActive(!this._iapData.VideoAd);
		this.ItemSpriteNumberIAP.gameObject.SetActive(!this._iapData.VideoAd);
		if (this._iapData.Gems > 0)
		{
			if (!this._iapData.VideoAd)
			{
				this.ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.Gems), false);
			}
		}
		else if (!this._iapData.VideoAd)
		{
			this.ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.Coins), false);
		}
	}

	// Token: 0x0600615D RID: 24925 RVA: 0x001C48C8 File Offset: 0x001C2AC8
	private void SetIAPPurchaseInfo()
	{
		if (this.PriceLabel != null)
		{
			if (this._iapData.PayedPurchase)
			{
				bool active = GameData.Instance.IsShopOfferActive() && this._iapData.OfferType == GameData.Instance.ShopIAPManager.OfferType;
				this.ShopOfferBadge.SetActive(active);
				this.ShopOfferCrossPriceLabel.gameObject.SetActive(active);
				IAPData iapdataByInternalId = GameData.Instance.GetIAPDataByInternalId(this._iapData.BaseIAPId);
				if (iapdataByInternalId != null)
				{
					this.ShopOfferCrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iapdataByInternalId.IapId), false);
				}
				else
				{
					this.ShopOfferCrossPriceLabel.Clear();
				}
				this.PriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(this._iapData.IapId), false);
			}
			else if (this._iapData.VideoAd)
			{
				this.PriceLabel.ChangeLocalization(true);
			}
			else
			{
				this.PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.CostResource.Value), false);
			}
		}
		this.NumItemsUserOwnsContainer.gameObject.SetActive(false);
		this.CurrencySprite.enabled &= (!this._iapData.PayedPurchase && !this._iapData.VideoAd && (this._iapData.PayedPurchase || this._iapData.CostResource.TypeResource == GameResourcesManager.ResourceType.GOLD));
		this.GemSprite.enabled &= (!this._iapData.PayedPurchase && !this._iapData.VideoAd && (this._iapData.PayedPurchase || this._iapData.CostResource.TypeResource == GameResourcesManager.ResourceType.GEMS));
		this.ItemSpriteIAP.gameObject.SetActive(true);
		this.ItemSpriteIAP.mainTexture = (Resources.Load("IAP/" + this._iapData.ImageName) as Texture);
		this.ItemNameLabel.SetKey(this._iapData.Name, false);
		if (string.IsNullOrEmpty(this._iapData.ExtraInfo))
		{
			this.StaticBuyForLabel.Clear();
		}
		else
		{
			this.StaticBuyForLabel.SetKey("tid_shop_card_free", false, new string[]
			{
				this._iapData.ExtraInfo
			});
		}
	}

	// Token: 0x0600615E RID: 24926 RVA: 0x001C4B4C File Offset: 0x001C2D4C
	public void Refresh()
	{
		if (this.ItemUserState != null)
		{
			this.SetItemInfo();
		}
		else if (this._iapData != null)
		{
			if (this.HasSetOfferElements())
			{
				return;
			}
			this.backGrass.enabled = false;
			this.frontGrass.enabled = false;
			this.shadow.enabled = false;
			this.SetVideoAdPurchaseInfo();
			this.SetConversionPurchaseInfo();
			this.SetIAPPurchaseInfo();
			this.EnableButton(true);
		}
	}

	// Token: 0x0600615F RID: 24927 RVA: 0x001C4BC4 File Offset: 0x001C2DC4
	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget uiwidget in this._childWidgets)
		{
			uiwidget.color = ((!isEnabled) ? this.disabledColor : this.defaultColor);
		}
		this.BuyButton.isEnabled = isEnabled;
		this.BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		if (this.OfferPriceLabel)
		{
			UIButton component = this.OfferPriceLabel.transform.parent.GetComponent<UIButton>();
			component.isEnabled = isEnabled;
			component.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	// Token: 0x06006160 RID: 24928 RVA: 0x001C4CA4 File Offset: 0x001C2EA4
	public void OnBuyButtonClicked()
	{
		if (this.BuyButtonClicked != null)
		{
			if (this.ItemUserState != null)
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(this.ItemKind, this.ItemUserState.Id, string.Empty, this._item));
			}
			else if (this._iapData != null)
			{
				if (this._iapData.VideoAd)
				{
					if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
					{
						this.ShowVideoAd();
					}
					else
					{
						this.ShowPrepareVideoAd();
					}
				}
				else
				{
					this.BuyButtonClicked(this, new ItemBoughtArgs(this.ItemKind, 0, this._iapData.IapId, this._item));
				}
			}
		}
	}

	// Token: 0x06006161 RID: 24929 RVA: 0x001C4D68 File Offset: 0x001C2F68
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource((this._iapData.Coins <= 0) ? "StoreGems" : "StoreGold");
		if (this.loading != null)
		{
			this.loading.SetActive(false);
		}
		if (this.BuyButton != null)
		{
			this.BuyButton.isEnabled = true;
		}
		this._waitingVideoAd = false;
	}

	// Token: 0x06006162 RID: 24930 RVA: 0x001C4DE8 File Offset: 0x001C2FE8
	private void ShowPrepareVideoAd()
	{
		if (this.loading != null)
		{
			this.loading.SetActive(true);
		}
		if (this.BuyButton != null)
		{
			this.BuyButton.isEnabled = false;
		}
		this._waitingVideoAd = true;
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x06006163 RID: 24931 RVA: 0x001C4E60 File Offset: 0x001C3060
	public void ShowInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdShopInfo);
	}

	// Token: 0x06006164 RID: 24932 RVA: 0x001C4E74 File Offset: 0x001C3074
	private void OnDestroy()
	{
		if (this._item)
		{
			UnityEngine.Object.DestroyImmediate(this._item);
		}
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		}
	}

	// Token: 0x040052F2 RID: 21234
	public SHOP_KIND ItemKind;

	// Token: 0x040052F3 RID: 21235
	public UISprite ItemSprite;

	// Token: 0x040052F4 RID: 21236
	public UITexture ItemSpriteIAP;

	// Token: 0x040052F5 RID: 21237
	public UILabel ItemSpriteNumberIAP;

	// Token: 0x040052F6 RID: 21238
	public UISprite ItemSpriteTypeIAPCoin;

	// Token: 0x040052F7 RID: 21239
	public UISprite ItemSpriteTypeIAPGem;

	// Token: 0x040052F8 RID: 21240
	public UILabel ItemNameLabel;

	// Token: 0x040052F9 RID: 21241
	public UILabel PriceLabel;

	// Token: 0x040052FA RID: 21242
	public UIWidget NumItemsUserOwnsContainer;

	// Token: 0x040052FB RID: 21243
	public UILabel NumItemsUserOwnsLabel;

	// Token: 0x040052FC RID: 21244
	public UIButton BuyButton;

	// Token: 0x040052FD RID: 21245
	public UISprite CurrencySprite;

	// Token: 0x040052FE RID: 21246
	public UISprite GemSprite;

	// Token: 0x040052FF RID: 21247
	public GameObject backgroundTop;

	// Token: 0x04005300 RID: 21248
	public UILabel StaticBuyForLabel;

	// Token: 0x04005301 RID: 21249
	public UISprite backGrass;

	// Token: 0x04005302 RID: 21250
	public UISprite frontGrass;

	// Token: 0x04005303 RID: 21251
	public UISprite shadow;

	// Token: 0x04005304 RID: 21252
	public Color defaultColor = Color.white;

	// Token: 0x04005305 RID: 21253
	public Color disabledColor = Color.grey;

	// Token: 0x04005306 RID: 21254
	public GameObject loading;

	// Token: 0x04005307 RID: 21255
	public GameObject cooldown;

	// Token: 0x04005308 RID: 21256
	public GameObject info;

	// Token: 0x04005309 RID: 21257
	public GameObject OfferObject;

	// Token: 0x0400530A RID: 21258
	public GameObject OfferRay;

	// Token: 0x0400530B RID: 21259
	public UILabel OfferPercentageLabel;

	// Token: 0x0400530C RID: 21260
	public UILabel OfferPriceLabel;

	// Token: 0x0400530D RID: 21261
	public UILabel OfferCrossPriceLabel;

	// Token: 0x0400530E RID: 21262
	public UILabel OfferTimeLabel;

	// Token: 0x0400530F RID: 21263
	public GameObject ShopOfferBadge;

	// Token: 0x04005310 RID: 21264
	public UILabel ShopOfferCrossPriceLabel;

	// Token: 0x04005311 RID: 21265
	private GameObject _item;

	// Token: 0x04005312 RID: 21266
	private bool _waitingVideoAd;

	// Token: 0x04005313 RID: 21267
	private int remOfferTime;

	// Token: 0x04005314 RID: 21268
	private IAPData _iapData;

	// Token: 0x04005315 RID: 21269
	private List<UIWidget> _childWidgets = new List<UIWidget>();
}
