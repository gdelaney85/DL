using System;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CEE RID: 3310
public class FullScreenShop : ScreenController
{
	// Token: 0x060061D9 RID: 25049 RVA: 0x001C846C File Offset: 0x001C666C
	public void SetDirty()
	{
		this._dirty = true;
	}

	// Token: 0x060061DA RID: 25050 RVA: 0x001C8478 File Offset: 0x001C6678
	public static FullScreenShop Create()
	{
		GameObject original = Resources.Load("Popups/PopupShop") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		FullScreenShop component = gameObject.GetComponent<FullScreenShop>();
		component.Init();
		return component;
	}

	// Token: 0x060061DB RID: 25051 RVA: 0x001C84AC File Offset: 0x001C66AC
	public override void Init()
	{
		this.GetOffersInfo();
		if (GameController.instance != null)
		{
			this.ShowTabs(false, false, false, false, true);
		}
		else
		{
			this.EnableTabs(true);
			this.ShowTabs(true, true, true, true, true);
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kShopScreen);
		if ((this._shopContent != SharedDataDragon.Instance.ShopType && SharedDataDragon.Instance.ShopType != SHOP_KIND.NONE) || this._dirty)
		{
			this.DestroyCurrentItems();
			this._shopContent = SharedDataDragon.Instance.ShopType;
			SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			switch (this._shopContent)
			{
			case SHOP_KIND.IAP_GEMS:
				this.SelectGems();
				this.CreateShopItems(GameData.Instance.GetIAPGems(), SHOP_KIND.IAP_GEMS);
				break;
			case SHOP_KIND.IAP_GOLD:
				this.SelectCoins();
				this.CreateShopItems(GameData.Instance.GetIAPGold(), SHOP_KIND.IAP_GOLD);
				break;
			case SHOP_KIND.ITEMS:
				this.SelectBoosters();
				this.CreateShopBoosters(GameData.Instance.ItemManager.ShopItems);
				break;
			case SHOP_KIND.DRAGONS:
				this.SelectDragons();
				this.CreateDragons();
				break;
			case SHOP_KIND.DRAGON_SKINS:
				this.SelectDragonsSkins();
				this.CreateDragonsSkins();
				break;
			}
			this._dirty = false;
		}
		else if (this._shopContent == SharedDataDragon.Instance.ShopType)
		{
			switch (this._shopContent)
			{
			case SHOP_KIND.IAP_GEMS:
				this.SelectGems();
				break;
			case SHOP_KIND.IAP_GOLD:
				this.SelectCoins();
				break;
			case SHOP_KIND.ITEMS:
				this.SelectBoosters();
				break;
			case SHOP_KIND.DRAGONS:
				this.SelectDragons();
				break;
			case SHOP_KIND.DRAGON_SKINS:
				this.SelectDragonsSkins();
				break;
			}
		}
	}

	// Token: 0x060061DC RID: 25052 RVA: 0x001C867C File Offset: 0x001C687C
	private void GetOffersInfo()
	{
		this.shopOfferActive = GameData.Instance.IsShopOfferActive();
		this.flasOfferActive = GameData.Instance.IsFlashOfferActive();
		this.goldOfferActive = GameData.Instance.IsGoldIAPOfferActive();
		this.gemOfferActive = GameData.Instance.IsGemsIAPOfferActive();
		this.CheckTimerToUpdate();
	}

	// Token: 0x060061DD RID: 25053 RVA: 0x001C86D0 File Offset: 0x001C68D0
	private void CheckTimerToUpdate()
	{
		if (this.gemOfferActive || this.flasOfferActive)
		{
			this.TimerLabel = ((this._shopContent != SHOP_KIND.IAP_GEMS) ? this.GemsOfferTimerDisabled : this.GemsOfferTimerEnabled);
			this.UpdateTimer();
		}
		else if (this.goldOfferActive)
		{
			this.TimerLabel = ((this._shopContent != SHOP_KIND.IAP_GOLD) ? this.GoldOfferTimerDisabled : this.GoldOfferTimerEnabled);
			this.UpdateTimer();
		}
		else
		{
			this.TimerLabel = null;
		}
	}

	// Token: 0x060061DE RID: 25054 RVA: 0x001C8760 File Offset: 0x001C6960
	public void AddSuportPad()
	{
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < this.ScrollGrid.transform.childCount; i++)
		{
			Transform child = this.ScrollGrid.GetChild(i);
			if (this.GetButton(child))
			{
				if (num == 0)
				{
					UIButton button = this.GetButton(child);
					UIButton nextButton = this.GetNextButton(i);
					string text = (!this.ExistMoreOneDragonTOUpgrade() || !nextButton) ? string.Empty : nextButton.name;
					if (text != string.Empty)
					{
						num++;
					}
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button, text, string.Empty, false, true);
					ProxyPadController.Instance.PadNavigation.Focus(button);
				}
				else if (num == this.ScrollGrid.transform.childCount - 1)
				{
					UIButton button2 = this.GetButton(child);
					UIButton previousButton = this.GetPreviousButton(i);
					string text2 = (!this.ExistMoreOneDragonTOUpgrade() || !previousButton) ? string.Empty : previousButton.name;
					if (text2 != string.Empty)
					{
						num++;
					}
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button2, string.Empty, text2, false, false);
				}
				else
				{
					UIButton button3 = this.GetButton(child);
					UIButton previousButton2 = this.GetPreviousButton(i);
					UIButton nextButton2 = this.GetNextButton(i);
					string previous = (!(previousButton2 != null)) ? string.Empty : previousButton2.name;
					string next = (!(nextButton2 != null)) ? string.Empty : nextButton2.name;
					ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button3, next, previous, false, false);
					num++;
				}
			}
		}
		ProxyPadController.Instance.PadNavigation.AddCustomNavigationButton("BackButton");
	}

	// Token: 0x060061DF RID: 25055 RVA: 0x001C895C File Offset: 0x001C6B5C
	private bool ExistMoreOneDragonTOUpgrade()
	{
		int num = 0;
		for (int i = 0; i < this.ScrollGrid.transform.childCount; i++)
		{
			Transform child = this.ScrollGrid.GetChild(i);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			foreach (UIButton uibutton in componentsInChildren)
			{
				if (uibutton.name.Contains("Button - BuyButton"))
				{
					num++;
				}
			}
		}
		return num > 1;
	}

	// Token: 0x060061E0 RID: 25056 RVA: 0x001C89E4 File Offset: 0x001C6BE4
	private UIButton GetNextButton(int index)
	{
		for (int i = index + 1; i < this.ScrollGrid.transform.childCount; i++)
		{
			Transform child = this.ScrollGrid.GetChild(i);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			foreach (UIButton uibutton in componentsInChildren)
			{
				if (uibutton.name.Contains("Button - BuyButton"))
				{
					return uibutton;
				}
			}
		}
		return null;
	}

	// Token: 0x060061E1 RID: 25057 RVA: 0x001C8A64 File Offset: 0x001C6C64
	private UIButton GetButton(Transform child)
	{
		UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
		foreach (UIButton uibutton in componentsInChildren)
		{
			if (uibutton.name.Contains("Button - BuyButton"))
			{
				return uibutton;
			}
		}
		return null;
	}

	// Token: 0x060061E2 RID: 25058 RVA: 0x001C8AAC File Offset: 0x001C6CAC
	private UIButton GetPreviousButton(int index)
	{
		for (int i = index - 1; i >= 0; i--)
		{
			Transform child = this.ScrollGrid.GetChild(i);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			foreach (UIButton uibutton in componentsInChildren)
			{
				if (uibutton.name.Contains("Button - BuyButton"))
				{
					return uibutton;
				}
			}
		}
		return null;
	}

	// Token: 0x060061E3 RID: 25059 RVA: 0x001C8B1C File Offset: 0x001C6D1C
	public override void ReloadData()
	{
		this.Init();
		if (GameController.instance != null)
		{
			this.ShowTabs(false, false, false, false, true);
		}
		else
		{
			this.EnableTabs(true);
			this.ShowTabs(true, true, true, true, true);
		}
	}

	// Token: 0x060061E4 RID: 25060 RVA: 0x001C8B64 File Offset: 0x001C6D64
	private void Update()
	{
		if (this._repositionFirstTime && (!this.ScrollView.GetComponent<SpringPanel>() || !this.ScrollView.GetComponent<SpringPanel>().enabled))
		{
			this.ScrollView.RestrictWithinBounds(false);
			if (this.ScrollView.GetComponent<SpringPanel>() && this.ScrollView.GetComponent<SpringPanel>().enabled)
			{
				this.ScrollView.GetComponent<SpringPanel>().strength = 30f;
				this._repositionFirstTime = false;
			}
		}
	}

	// Token: 0x060061E5 RID: 25061 RVA: 0x001C8BFC File Offset: 0x001C6DFC
	private void LateUpdate()
	{
		this.UpdateTimer();
	}

	// Token: 0x060061E6 RID: 25062 RVA: 0x001C8C04 File Offset: 0x001C6E04
	private void UpdateTimer()
	{
		if (this.shopOfferActive || this.flasOfferActive)
		{
			int num = (!this.shopOfferActive) ? GameData.Instance.OfferManager.GetRemainingTime() : GameData.Instance.ShopIAPManager.GetRemainingTime();
			if (num <= 0)
			{
				this.GetOffersInfo();
				this.OfferFinished();
				this.ReloadData();
				return;
			}
			if (this.TimerLabel != null)
			{
				this.TimerLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)num), false);
			}
		}
	}

	// Token: 0x060061E7 RID: 25063 RVA: 0x001C8C94 File Offset: 0x001C6E94
	private void CreateShopBoosters(List<BaseItem> items)
	{
		int num = 0;
		this.ScrollView.ResetPosition();
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i].ItemInShop && items[i].ItemType != PowerUpType.LIFE && items[i].ItemType != PowerUpType.ENERGY)
			{
				GameObject gameObject = NGUITools.AddChild(this.ScrollGrid.gameObject, this.itemsPrefab);
				ContainerShopItem component = gameObject.GetComponent<ContainerShopItem>();
				component.ItemKind = this._shopContent;
				this._shopItems.Add(component);
				component.Init(items[i]);
				this._shopItems[num].EnableButton(this._shopItems[num].ItemUserState.ShopButtonCanBuyItem);
				this._shopItems[num].BuyButton.name = "Button - BuyButton " + i.ToString();
				num++;
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.ITEMS;
		this.ScrollGrid.Reposition();
		this.ScrollView.ResetPosition();
		if (this._firstTime)
		{
			this._localPosition = this.ScrollView.transform.localPosition;
		}
		this.ScrollView.transform.localPosition = this._localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		this._repositionFirstTime = true;
		this.ScrollView.RestrictWithinBounds(false);
		this.RegisterBuyButtonHandlers();
		this.RefreshAll();
		this.AddSuportPad();
		this.GetOffersInfo();
	}

	// Token: 0x060061E8 RID: 25064 RVA: 0x001C8E34 File Offset: 0x001C7034
	private static int SortByOrder(int o1, int o2)
	{
		return (o1 <= o2) ? ((o1 >= o2) ? 0 : -1) : 1;
	}

	// Token: 0x060061E9 RID: 25065 RVA: 0x001C8E54 File Offset: 0x001C7054
	private void CreateDragons()
	{
		this.ScrollView.ResetPosition();
		GameObject gameObject = null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			dictionary.Add(GameData.Instance.GetDragonById(i).ShopOrder, i);
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort(new Comparison<int>(FullScreenShop.SortByOrder));
		for (int j = 0; j < list.Count; j++)
		{
			GameObject gameObject2 = NGUITools.AddChild(this.ScrollGrid.gameObject, this.dragonsPrefab);
			int num = dictionary[list[j]];
			DragonData dragonById = GameData.Instance.GetDragonById(num);
			bool isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(num));
			gameObject2.name = "ContainerChangeDragon" + num.ToString();
			ContainerDragonBook component = gameObject2.GetComponent<ContainerDragonBook>();
			if (component != null)
			{
				component.EventTooltip += this.HandleEventTooltip;
				component.CanChangeDragon = false;
				component.IsInShop = true;
				component.IsInSkinsShop = false;
				component.IsDragonsBook = false;
				component.reloadParams(isUsed, dragonById, num);
			}
			component.button.name = "Button - BuyButton " + j.ToString();
			this._dragons.Add(gameObject2.GetComponent<ContainerDragonBook>());
			if (gameObject == null && SharedDataDragon.Instance.ShouldCenterDragon && SharedDataDragon.Instance.CenterDragonId == num)
			{
				SharedDataDragon.Instance.ProcessCenterShopOnDragon();
				gameObject = gameObject2;
			}
		}
		if (GameData.Instance.GetDragonCount() < 5)
		{
			for (int k = GameData.Instance.GetDragonCount(); k < 5; k++)
			{
				GameObject item = NGUITools.AddChild(this.ScrollGrid.gameObject, this.emptyPrefab);
				this._emptyElements.Add(item);
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		this.ScrollGrid.Reposition();
		this.ScrollView.ResetPosition();
		if (this._firstTime)
		{
			this._localPosition = this.ScrollView.transform.localPosition;
		}
		this.ScrollView.transform.localPosition = this._localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		if (gameObject != null)
		{
			this.ScrollGrid.GetComponent<UICenterOnChild>().CenterOnDragonLandMenu(gameObject.transform, false);
		}
		else
		{
			this._repositionFirstTime = true;
		}
		this.ScrollView.RestrictWithinBounds(false);
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		}
		this.AddSuportPad();
		this.GetOffersInfo();
	}

	// Token: 0x060061EA RID: 25066 RVA: 0x001C9138 File Offset: 0x001C7338
	private void CreateDragonsSkins()
	{
		this.ScrollView.ResetPosition();
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			dictionary.Add(GameData.Instance.GetDragonById(i).ShopOrder, i);
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort(new Comparison<int>(FullScreenShop.SortByOrder));
		for (int j = 0; j < list.Count; j++)
		{
			int num2 = dictionary[list[j]];
			DragonData dragonById = GameData.Instance.GetDragonById(num2);
			if (dragonById != null && !dragonById.ComingSoonDragon)
			{
				List<SkinsDragon> dragonSkinsByDragonId = GameData.Instance.GetDragonSkinsByDragonId(num2);
				for (int k = 0; k < dragonSkinsByDragonId.Count; k++)
				{
					if (dragonSkinsByDragonId[k].SkinID > 0 && dragonSkinsByDragonId[k].InStore)
					{
						GameObject gameObject = NGUITools.AddChild(this.ScrollGrid.gameObject, this.dragonsPrefab);
						bool isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(num2));
						bool isUsedSkin = UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByDragonId[k].SkinID);
						ContainerDragonBook component = gameObject.GetComponent<ContainerDragonBook>();
						if (component != null)
						{
							component.EventTooltip += this.HandleEventTooltip;
							component.CanChangeDragon = false;
							component.IsInShop = false;
							component.IsInSkinsShop = true;
							component.IsDragonsBook = false;
							component.reloadParamsSkins(isUsed, isUsedSkin, dragonById, num2, dragonSkinsByDragonId[k].SkinID);
						}
						component.button.name = "Button - BuyButton " + num.ToString();
						this._dragonsSkins.Add(gameObject.GetComponent<ContainerDragonBook>());
						num++;
					}
				}
			}
		}
		if (num < 5)
		{
			for (int l = num; l < 5; l++)
			{
				GameObject item = NGUITools.AddChild(this.ScrollGrid.gameObject, this.emptyPrefab);
				this._emptyElements.Add(item);
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGON_SKINS;
		this.ScrollGrid.Reposition();
		this.ScrollView.ResetPosition();
		if (this._firstTime)
		{
			this._localPosition = this.ScrollView.transform.localPosition;
		}
		this.ScrollView.transform.localPosition = this._localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		this._repositionFirstTime = true;
		this.ScrollView.RestrictWithinBounds(false);
		this.AddSuportPad();
		this.GetOffersInfo();
	}

	// Token: 0x060061EB RID: 25067 RVA: 0x001C9404 File Offset: 0x001C7604
	private void CreateShopItems(List<BaseItem> items)
	{
		this.ScrollView.ResetPosition();
		for (int i = 0; i < items.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.ScrollGrid.gameObject, this.itemsPrefab);
			ContainerShopItem component = gameObject.GetComponent<ContainerShopItem>();
			component.ItemKind = this._shopContent;
			this._shopItems.Add(component);
			component.ItemKind = SHOP_KIND.ITEMS;
			component.Init(items[i]);
			component.EnableButton(component.ItemUserState.ShopButtonCanBuyItem);
		}
		this.ScrollGrid.Reposition();
		this.ScrollView.ResetPosition();
		if (this._firstTime)
		{
			this._localPosition = this.ScrollView.transform.localPosition;
		}
		this.ScrollView.transform.localPosition = this._localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		this._repositionFirstTime = true;
		this.ScrollView.RestrictWithinBounds(false);
		this.RefreshAll();
		this.AddSuportPad();
		this.GetOffersInfo();
	}

	// Token: 0x060061EC RID: 25068 RVA: 0x001C9524 File Offset: 0x001C7724
	private void HandleEventTooltip(object sender, OnTooltip e)
	{
		if (e._container.IsInShop)
		{
			foreach (ContainerDragonBook containerDragonBook in this._dragons)
			{
				if (containerDragonBook.GetInstanceID() == e._container.GetInstanceID())
				{
					e._container.toolTip.gameObject.SetActive(e._container.TooltipIsShown);
				}
				else
				{
					containerDragonBook.toolTip.gameObject.SetActive(false);
					containerDragonBook.TooltipIsShown = false;
				}
			}
		}
		else if (e._container.IsInSkinsShop)
		{
			foreach (ContainerDragonBook containerDragonBook2 in this._dragonsSkins)
			{
				if (containerDragonBook2.GetInstanceID() == e._container.GetInstanceID())
				{
					e._container.toolSkinTip.gameObject.SetActive(e._container.TooltipIsShown);
				}
				else
				{
					containerDragonBook2.toolSkinTip.gameObject.SetActive(false);
					containerDragonBook2.TooltipIsShown = false;
				}
			}
		}
	}

	// Token: 0x060061ED RID: 25069 RVA: 0x001C969C File Offset: 0x001C789C
	public void OpenNotEnoughCoinsPopup(OfferData.TransactionType triggered, int coins)
	{
		NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, triggered, coins);
		SharedDataDragon.Instance.ShopType = this._shopContent;
	}

	// Token: 0x060061EE RID: 25070 RVA: 0x001C96CC File Offset: 0x001C78CC
	public void OpenNotEnoughGemsPopup(OfferData.TransactionType triggered, int gems)
	{
		NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, triggered, gems);
		SharedDataDragon.Instance.ShopType = this._shopContent;
	}

	// Token: 0x060061EF RID: 25071 RVA: 0x001C96FC File Offset: 0x001C78FC
	private void CreateShopItems(IEnumerable<IAPData> iaps, SHOP_KIND shopType)
	{
		int num = 0;
		GameObject gameObject = null;
		for (int i = 0; i < iaps.Count<IAPData>(); i++)
		{
			IAPData iapdata = iaps.ElementAt(i);
			if (iapdata.Show && ((!iapdata.PayedPurchase && (!iapdata.VideoAd || (iapdata.VideoAd && GameData.Instance.GetVideoAdsData().Enable && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors))) || (ServiceLocator.Instance.PurchaseStore.HasProductsLoaded && InAppPurchaseHelper.ExistsIAP(iapdata.IapId))))
			{
				GameObject gameObject2 = NGUITools.AddChild(this.ScrollGrid.gameObject, this.itemsPrefab);
				ContainerShopItem component = gameObject2.GetComponent<ContainerShopItem>();
				this._shopItems.Add(component);
				component.BuyButton.name = "Button - BuyButton " + i;
				component.Init(iapdata);
				component.EnableButton(this._IAPConfirmed);
				if (gameObject == null && GameData.Instance.OfferManager.CanBeBought && GameData.Instance.OfferManager.Offer.IDPackOffered == iapdata.Id)
				{
					gameObject = gameObject2;
				}
				num++;
			}
		}
		SharedDataDragon.Instance.ShopType = shopType;
		this.ScrollGrid.Reposition();
		this.ScrollView.ResetPosition();
		if (gameObject != null)
		{
			this.ScrollGrid.GetComponent<UICenterOnChild>().CenterOnDragonLandMenu(gameObject.transform, false);
		}
		else
		{
			this._localPosition = this.ScrollView.transform.localPosition;
		}
		this.ScrollView.transform.localPosition = this._localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		this._repositionFirstTime = true;
		this.ScrollView.RestrictWithinBounds(false);
		this.RegisterBuyButtonHandlers();
		this.RefreshAll();
		this.AddSuportPad();
		this.GetOffersInfo();
	}

	// Token: 0x060061F0 RID: 25072 RVA: 0x001C990C File Offset: 0x001C7B0C
	private void DestroyCurrentItems()
	{
		if (this._shopContent == SHOP_KIND.DRAGONS)
		{
			this.DestroyDragons();
		}
		else if (this._shopContent == SHOP_KIND.DRAGON_SKINS)
		{
			this.DestroyDragonsSkins();
		}
		else
		{
			this.DestroyItems();
		}
	}

	// Token: 0x060061F1 RID: 25073 RVA: 0x001C9950 File Offset: 0x001C7B50
	private void DestroyItems()
	{
		this.UnregisterBuyButtonHandlers();
		for (int i = 0; i < this._shopItems.Count; i++)
		{
			NGUITools.Destroy(this._shopItems[i].gameObject);
		}
		this._shopItems.Clear();
	}

	// Token: 0x060061F2 RID: 25074 RVA: 0x001C99A0 File Offset: 0x001C7BA0
	private void DestroyDragons()
	{
		for (int i = 0; i < this._dragons.Count; i++)
		{
			this._dragons[i].EventTooltip -= this.HandleEventTooltip;
			NGUITools.Destroy(this._dragons[i].gameObject);
		}
		this._dragons.Clear();
		this.DestroyEmptyElements();
	}

	// Token: 0x060061F3 RID: 25075 RVA: 0x001C9A10 File Offset: 0x001C7C10
	private void DestroyDragonsSkins()
	{
		for (int i = 0; i < this._dragonsSkins.Count; i++)
		{
			this._dragonsSkins[i].EventTooltip -= this.HandleEventTooltip;
			NGUITools.Destroy(this._dragonsSkins[i].gameObject);
		}
		this._dragonsSkins.Clear();
		this.DestroyEmptyElements();
	}

	// Token: 0x060061F4 RID: 25076 RVA: 0x001C9A80 File Offset: 0x001C7C80
	private void DestroyEmptyElements()
	{
		for (int i = 0; i < this._emptyElements.Count; i++)
		{
			NGUITools.Destroy(this._emptyElements[i]);
		}
		this._emptyElements.Clear();
	}

	// Token: 0x060061F5 RID: 25077 RVA: 0x001C9AC8 File Offset: 0x001C7CC8
	private void PlayParticleEffect(GameObject sender)
	{
		if (sender != null)
		{
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BUY_SMALL, sender.transform.position, -1);
			if (gameObject != null)
			{
				gameObject.transform.parent = sender.transform;
				gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
			}
		}
	}

	// Token: 0x060061F6 RID: 25078 RVA: 0x001C9B28 File Offset: 0x001C7D28
	private void PlaySoundPurchase(PayMethod pm)
	{
		if (pm == PayMethod.COINS)
		{
			MasterAudio.PlaySoundAndForget("EFBuyCoins", 1f, null, 0f, null);
		}
		else if (pm == PayMethod.GEMS)
		{
			MasterAudio.PlaySoundAndForget("EFBuyGems", 1f, null, 0f, null);
		}
	}

	// Token: 0x060061F7 RID: 25079 RVA: 0x001C9B84 File Offset: 0x001C7D84
	private OfferData.TransactionType GetPopupTriggered(SHOP_KIND shopKind)
	{
		switch (shopKind)
		{
		case SHOP_KIND.IAP_GEMS:
			return OfferData.TransactionType.IAP_GEMS;
		case SHOP_KIND.IAP_GOLD:
			return OfferData.TransactionType.IAP_GOLD;
		case SHOP_KIND.ITEMS:
			return OfferData.TransactionType.ITEMS;
		case SHOP_KIND.DRAGONS:
			return OfferData.TransactionType.DRAGON;
		case SHOP_KIND.DRAGON_SKINS:
			return OfferData.TransactionType.SKIN;
		}
		return OfferData.TransactionType.OTHER;
	}

	// Token: 0x060061F8 RID: 25080 RVA: 0x001C9BC8 File Offset: 0x001C7DC8
	private void OnBuyItemClicked(object sender, ItemBoughtArgs e)
	{
		if (e.PurchaseKind == SHOP_KIND.ITEMS)
		{
			BaseItem baseItem = GameData.Instance.ItemManager.FindById(e.ItemId);
			if (baseItem.CanBuyItem)
			{
				this.PlayParticleEffect(e.Item);
				baseItem.BuyItem();
				this.PlaySoundPurchase(baseItem.BuyUsing);
			}
			else if (baseItem.BuyUsing == PayMethod.COINS)
			{
				this.OpenNotEnoughCoinsPopup(this.GetPopupTriggered(e.PurchaseKind), baseItem.Price);
			}
			else if (baseItem.BuyUsing == PayMethod.GEMS && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.ITEMS) && !this.shopOfferActive)
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
				PopupFlashOffer.Instance.GemsMissing = baseItem.Price - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.ITEMS;
			}
			else
			{
				this.OpenNotEnoughGemsPopup(this.GetPopupTriggered(e.PurchaseKind), baseItem.Price);
			}
			this.RefreshAll();
		}
		else if (e.PurchaseKind == SHOP_KIND.IAP_GEMS || e.PurchaseKind == SHOP_KIND.IAP_GOLD)
		{
			IAPData iapdataById = GameData.Instance.GetIAPDataById(e.IAPIdentifier);
			if (iapdataById.PayedPurchase)
			{
				UIController.Instance.LockBackButton();
				if (GameData.Instance.OfferManager.CanBeBought && GameData.Instance.GetIAPDataByInternalId(GameData.Instance.OfferManager.Offer.IDPackOffered).IapId == e.IAPIdentifier)
				{
					GameData.Instance.OfferManager.BuyOffer();
				}
				else
				{
					InAppPurchaseHelper.OnPurchaseProductButtonClicked(e.IAPIdentifier);
				}
			}
			else if (!UserState.Instance.CanBuyNotPaidIAP(iapdataById, "shop gold", iapdataById.Id.ToString()))
			{
				if (iapdataById.CostResource.TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					this.OpenNotEnoughGemsPopup(this.GetPopupTriggered(e.PurchaseKind), iapdataById.Gems);
				}
				else if (iapdataById.CostResource.TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					this.OpenNotEnoughCoinsPopup(this.GetPopupTriggered(e.PurchaseKind), iapdataById.Coins);
				}
			}
		}
	}

	// Token: 0x060061F9 RID: 25081 RVA: 0x001C9DF8 File Offset: 0x001C7FF8
	public void EnableAllButtons(bool enable)
	{
		this.buyLoading.SetActive(!enable);
		if (enable)
		{
			UIController.Instance.UnLockBackButton();
			this.RefreshAll();
		}
		else
		{
			UIController.Instance.LockBackButton();
		}
	}

	// Token: 0x060061FA RID: 25082 RVA: 0x001C9E3C File Offset: 0x001C803C
	private void EnableScrollView(bool enable)
	{
		this.ScrollView.enabled = enable;
	}

	// Token: 0x060061FB RID: 25083 RVA: 0x001C9E4C File Offset: 0x001C804C
	private void EnableCloseButton(bool enable)
	{
		if (this.CloseButton != null)
		{
			this.CloseButton.isEnabled = enable;
			this.CloseButton.state = ((!enable) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	// Token: 0x060061FC RID: 25084 RVA: 0x001C9E84 File Offset: 0x001C8084
	private void RefreshShopItems()
	{
		foreach (ContainerShopItem containerShopItem in this._shopItems)
		{
			containerShopItem.Refresh();
		}
	}

	// Token: 0x060061FD RID: 25085 RVA: 0x001C9EEC File Offset: 0x001C80EC
	private void RefreshUserResources()
	{
		this.TotalCoinsLabel.SetText(UserState.Instance.Coins.ToString(), false);
		this.TotalGemsLabel.SetText(UserState.Instance.Gems.ToString(), false);
	}

	// Token: 0x060061FE RID: 25086 RVA: 0x001C9F38 File Offset: 0x001C8138
	public void RefreshAll()
	{
		this.RefreshShopItems();
		foreach (ContainerShopResourceItems containerShopResourceItems in this._shopCrystals)
		{
			containerShopResourceItems.Refresh();
		}
		foreach (ContainerShopResourceItems containerShopResourceItems2 in this._shopPotions)
		{
			containerShopResourceItems2.Refresh();
		}
	}

	// Token: 0x060061FF RID: 25087 RVA: 0x001C9FF8 File Offset: 0x001C81F8
	private void RegisterBuyButtonHandlers()
	{
		foreach (ContainerShopItem containerShopItem in this._shopItems)
		{
			containerShopItem.BuyButtonClicked += this.OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems containerShopResourceItems in this._shopCrystals)
		{
			containerShopResourceItems.BuyButtonClicked += this.OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems containerShopResourceItems2 in this._shopPotions)
		{
			containerShopResourceItems2.BuyButtonClicked += this.OnBuyItemClicked;
		}
	}

	// Token: 0x06006200 RID: 25088 RVA: 0x001CA130 File Offset: 0x001C8330
	private void UnregisterBuyButtonHandlers()
	{
		foreach (ContainerShopItem containerShopItem in this._shopItems)
		{
			containerShopItem.BuyButtonClicked -= this.OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems containerShopResourceItems in this._shopCrystals)
		{
			containerShopResourceItems.BuyButtonClicked -= this.OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems containerShopResourceItems2 in this._shopPotions)
		{
			containerShopResourceItems2.BuyButtonClicked -= this.OnBuyItemClicked;
		}
	}

	// Token: 0x06006201 RID: 25089 RVA: 0x001CA268 File Offset: 0x001C8468
	public void onclickPlay()
	{
	}

	// Token: 0x06006202 RID: 25090 RVA: 0x001CA26C File Offset: 0x001C846C
	private void SetShopItemsEnable(bool enabled)
	{
		foreach (ContainerShopItem containerShopItem in this._shopItems)
		{
			containerShopItem.EnableButton(enabled);
		}
	}

	// Token: 0x06006203 RID: 25091 RVA: 0x001CA2D4 File Offset: 0x001C84D4
	public void ClosePopupFlow()
	{
		this.OnClose();
	}

	// Token: 0x06006204 RID: 25092 RVA: 0x001CA2DC File Offset: 0x001C84DC
	public override void Close()
	{
		this.UnregisterBuyButtonHandlers();
		base.Close();
	}

	// Token: 0x06006205 RID: 25093 RVA: 0x001CA2EC File Offset: 0x001C84EC
	public void ShowGameItems()
	{
		if (this._shopContent != SHOP_KIND.ITEMS)
		{
			this.SelectBoosters();
			this.DestroyCurrentItems();
			this._shopContent = SHOP_KIND.ITEMS;
			this.CreateShopBoosters(GameData.Instance.ItemManager.ShopItems);
		}
	}

	// Token: 0x06006206 RID: 25094 RVA: 0x001CA330 File Offset: 0x001C8530
	public void ShowDragons()
	{
		if (this._shopContent != SHOP_KIND.DRAGONS)
		{
			this.SelectDragons();
			this.DestroyCurrentItems();
			this._shopContent = SHOP_KIND.DRAGONS;
			this.CreateDragons();
		}
	}

	// Token: 0x06006207 RID: 25095 RVA: 0x001CA358 File Offset: 0x001C8558
	public void ShowDragonsSkins()
	{
		if (this._shopContent != SHOP_KIND.DRAGON_SKINS)
		{
			this.SelectDragonsSkins();
			this.DestroyCurrentItems();
			this._shopContent = SHOP_KIND.DRAGON_SKINS;
			this.CreateDragonsSkins();
		}
	}

	// Token: 0x06006208 RID: 25096 RVA: 0x001CA380 File Offset: 0x001C8580
	public void ShowIAPGems()
	{
		if (this._shopContent != SHOP_KIND.IAP_GEMS)
		{
			this.SelectGems();
			this.DestroyCurrentItems();
			this._shopContent = SHOP_KIND.IAP_GEMS;
			this.CreateShopItems(GameData.Instance.GetIAPGems(), SHOP_KIND.IAP_GEMS);
		}
	}

	// Token: 0x06006209 RID: 25097 RVA: 0x001CA3BC File Offset: 0x001C85BC
	public void ShowIAPGold()
	{
		if (this._shopContent != SHOP_KIND.IAP_GOLD)
		{
			this.SelectCoins();
			this.DestroyCurrentItems();
			this._shopContent = SHOP_KIND.IAP_GOLD;
			this.CreateShopItems(GameData.Instance.GetIAPGold(), SHOP_KIND.IAP_GOLD);
		}
	}

	// Token: 0x0600620A RID: 25098 RVA: 0x001CA3FC File Offset: 0x001C85FC
	public void OnRecievedProducts(object sender, EventArgs args)
	{
		this._IAPConfirmed = true;
	}

	// Token: 0x0600620B RID: 25099 RVA: 0x001CA408 File Offset: 0x001C8608
	private void EnableTabs(bool enable)
	{
		this.BoosterTabSprite.isEnabled = enable;
		this.GemsTabSprite.isEnabled = enable;
		this.CoinsTabSprite.isEnabled = enable;
		this.DragonsTabSprite.isEnabled = enable;
		this.DragonsSkinsTabSprite.isEnabled = enable;
	}

	// Token: 0x0600620C RID: 25100 RVA: 0x001CA454 File Offset: 0x001C8654
	private void ShowTabs(bool dragonTab, bool skinTab, bool itemTab, bool coinTab, bool gemTab)
	{
		this.BoosterTabSprite.gameObject.SetActive(itemTab);
		this.GemsTabSprite.gameObject.SetActive(gemTab);
		this.CoinsTabSprite.gameObject.SetActive(coinTab);
		this.DragonsTabSprite.gameObject.SetActive(dragonTab);
		this.DragonsSkinsTabSprite.gameObject.SetActive(skinTab);
	}

	// Token: 0x0600620D RID: 25101 RVA: 0x001CA4B8 File Offset: 0x001C86B8
	private void EnableOnlyTabs(bool dragonTab, bool skinTab, bool itemTab, bool coinTab, bool gemTab)
	{
		this.BoosterTabSprite.isEnabled = itemTab;
		this.GemsTabSprite.isEnabled = gemTab;
		this.CoinsTabSprite.isEnabled = coinTab;
		this.DragonsTabSprite.isEnabled = dragonTab;
		this.DragonsSkinsTabSprite.isEnabled = skinTab;
	}

	// Token: 0x0600620E RID: 25102 RVA: 0x001CA504 File Offset: 0x001C8704
	private void RestoreDefaultTabsUI()
	{
		this.SetChildsToSelected(this.BoosterTabSprite.gameObject, false, false);
		this.SetChildsToSelected(this.GemsTabSprite.gameObject, false, this.gemOfferActive || this.flasOfferActive);
		this.SetChildsToSelected(this.CoinsTabSprite.gameObject, false, this.goldOfferActive);
		this.SetChildsToSelected(this.DragonsTabSprite.gameObject, false, false);
		this.SetChildsToSelected(this.DragonsSkinsTabSprite.gameObject, false, false);
	}

	// Token: 0x0600620F RID: 25103 RVA: 0x001CA588 File Offset: 0x001C8788
	public void OfferFinished()
	{
		this.SetChildsToSelected(this.CoinsTabSprite.gameObject, this._shopContent == SHOP_KIND.IAP_GOLD, this.goldOfferActive);
		this.SetChildsToSelected(this.GemsTabSprite.gameObject, this._shopContent == SHOP_KIND.IAP_GEMS, this.gemOfferActive || this.flasOfferActive);
	}

	// Token: 0x06006210 RID: 25104 RVA: 0x001CA5E4 File Offset: 0x001C87E4
	private void SetChildsToSelected(GameObject obj, bool selected, bool hasOffer = false)
	{
		obj.GetComponent<UISprite>().enabled = selected;
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			if (transform.name == "Selected")
			{
				transform.gameObject.SetActive(selected && !hasOffer);
			}
			else if (transform.name == "NotSelected")
			{
				transform.gameObject.SetActive(!selected && !hasOffer);
			}
			else if (transform.name == "Selected Offer")
			{
				transform.gameObject.SetActive(selected && hasOffer);
			}
			else if (transform.name == "NotSelected Offer")
			{
				transform.gameObject.SetActive(!selected && hasOffer);
			}
		}
	}

	// Token: 0x06006211 RID: 25105 RVA: 0x001CA718 File Offset: 0x001C8918
	private void SelectBoosters()
	{
		this.RestoreDefaultTabsUI();
		this.SetChildsToSelected(this.BoosterTabSprite.gameObject, true, false);
	}

	// Token: 0x06006212 RID: 25106 RVA: 0x001CA740 File Offset: 0x001C8940
	private void SelectCoins()
	{
		this.RestoreDefaultTabsUI();
		this.SetChildsToSelected(this.CoinsTabSprite.gameObject, true, this.goldOfferActive);
	}

	// Token: 0x06006213 RID: 25107 RVA: 0x001CA76C File Offset: 0x001C896C
	private void SelectGems()
	{
		this.RestoreDefaultTabsUI();
		this.SetChildsToSelected(this.GemsTabSprite.gameObject, true, this.gemOfferActive || this.flasOfferActive);
	}

	// Token: 0x06006214 RID: 25108 RVA: 0x001CA7A8 File Offset: 0x001C89A8
	private void SelectDragons()
	{
		this.RestoreDefaultTabsUI();
		this.SetChildsToSelected(this.DragonsTabSprite.gameObject, true, false);
	}

	// Token: 0x06006215 RID: 25109 RVA: 0x001CA7D0 File Offset: 0x001C89D0
	private void SelectDragonsSkins()
	{
		this.RestoreDefaultTabsUI();
		this.SetChildsToSelected(this.DragonsSkinsTabSprite.gameObject, true, false);
	}

	// Token: 0x06006216 RID: 25110 RVA: 0x001CA7F8 File Offset: 0x001C89F8
	public override void OnBack()
	{
		NodemapScenesController.Instance.InitScreenUI.OnBack();
	}

	// Token: 0x040053B0 RID: 21424
	private const string selectedObj = "Selected";

	// Token: 0x040053B1 RID: 21425
	private const string notSelectedObj = "NotSelected";

	// Token: 0x040053B2 RID: 21426
	private const string selectedOfferObj = "Selected Offer";

	// Token: 0x040053B3 RID: 21427
	private const string notSelectedOfferObj = "NotSelected Offer";

	// Token: 0x040053B4 RID: 21428
	[HideInInspector]
	public SHOP_KIND _shopContent = SHOP_KIND.EXP_POTIONS;

	// Token: 0x040053B5 RID: 21429
	private bool _IAPConfirmed;

	// Token: 0x040053B6 RID: 21430
	public UILabel TotalCoinsLabel;

	// Token: 0x040053B7 RID: 21431
	public UILabel TotalGemsLabel;

	// Token: 0x040053B8 RID: 21432
	public UIScrollView ScrollView;

	// Token: 0x040053B9 RID: 21433
	public List<GameObject> listContainerItems;

	// Token: 0x040053BA RID: 21434
	public List<string> listNameItems;

	// Token: 0x040053BB RID: 21435
	public UIButton CloseButton;

	// Token: 0x040053BC RID: 21436
	public UIGrid ScrollGrid;

	// Token: 0x040053BD RID: 21437
	private List<ContainerShopResourceItems> _shopCrystals = new List<ContainerShopResourceItems>();

	// Token: 0x040053BE RID: 21438
	private List<ContainerShopResourceItems> _shopPotions = new List<ContainerShopResourceItems>();

	// Token: 0x040053BF RID: 21439
	private List<ContainerShopItem> _shopItems = new List<ContainerShopItem>();

	// Token: 0x040053C0 RID: 21440
	private List<ContainerDragonBook> _dragons = new List<ContainerDragonBook>();

	// Token: 0x040053C1 RID: 21441
	private List<ContainerDragonBook> _dragonsSkins = new List<ContainerDragonBook>();

	// Token: 0x040053C2 RID: 21442
	private List<GameObject> _emptyElements = new List<GameObject>();

	// Token: 0x040053C3 RID: 21443
	public UIPanel ShopClipPanel;

	// Token: 0x040053C4 RID: 21444
	public UIButton BoosterTabSprite;

	// Token: 0x040053C5 RID: 21445
	public UIButton GemsTabSprite;

	// Token: 0x040053C6 RID: 21446
	public UIButton DragonsTabSprite;

	// Token: 0x040053C7 RID: 21447
	public UIButton DragonsSkinsTabSprite;

	// Token: 0x040053C8 RID: 21448
	public UIButton CoinsTabSprite;

	// Token: 0x040053C9 RID: 21449
	public GameObject itemsPrefab;

	// Token: 0x040053CA RID: 21450
	public GameObject dragonsPrefab;

	// Token: 0x040053CB RID: 21451
	public GameObject emptyPrefab;

	// Token: 0x040053CC RID: 21452
	public GameObject buyLoading;

	// Token: 0x040053CD RID: 21453
	public UILabel GemsOfferTimerEnabled;

	// Token: 0x040053CE RID: 21454
	public UILabel GemsOfferTimerDisabled;

	// Token: 0x040053CF RID: 21455
	public UILabel GoldOfferTimerEnabled;

	// Token: 0x040053D0 RID: 21456
	public UILabel GoldOfferTimerDisabled;

	// Token: 0x040053D1 RID: 21457
	private Vector3 _gridInitialPosition;

	// Token: 0x040053D2 RID: 21458
	private bool _repositionFirstTime;

	// Token: 0x040053D3 RID: 21459
	private Vector3 _localPosition = Vector3.zero;

	// Token: 0x040053D4 RID: 21460
	private bool _firstTime = true;

	// Token: 0x040053D5 RID: 21461
	private UILabel TimerLabel;

	// Token: 0x040053D6 RID: 21462
	private bool shopOfferActive;

	// Token: 0x040053D7 RID: 21463
	private bool flasOfferActive;

	// Token: 0x040053D8 RID: 21464
	private bool gemOfferActive;

	// Token: 0x040053D9 RID: 21465
	private bool goldOfferActive;

	// Token: 0x040053DA RID: 21466
	private bool _dirty;

	// Token: 0x02000E9F RID: 3743
	// (Invoke) Token: 0x0600703A RID: 28730
	public delegate void RefreshNodes();
}
