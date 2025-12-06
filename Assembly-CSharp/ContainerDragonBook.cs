using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CD9 RID: 3289
public class ContainerDragonBook : MonoBehaviour
{
	// Token: 0x1400009F RID: 159
	// (add) Token: 0x060060FB RID: 24827 RVA: 0x001C274C File Offset: 0x001C094C
	// (remove) Token: 0x060060FC RID: 24828 RVA: 0x001C2768 File Offset: 0x001C0968
	public event EventHandler<OnChangeDragon> EventChangeDragon;

	// Token: 0x140000A0 RID: 160
	// (add) Token: 0x060060FD RID: 24829 RVA: 0x001C2784 File Offset: 0x001C0984
	// (remove) Token: 0x060060FE RID: 24830 RVA: 0x001C27A0 File Offset: 0x001C09A0
	public event EventHandler<OnTooltip> EventTooltip;

	// Token: 0x17000B35 RID: 2869
	// (get) Token: 0x06006100 RID: 24832 RVA: 0x001C27C8 File Offset: 0x001C09C8
	// (set) Token: 0x060060FF RID: 24831 RVA: 0x001C27BC File Offset: 0x001C09BC
	public bool IsDragonsBook
	{
		get
		{
			return this._isDragonsBook;
		}
		set
		{
			this._isDragonsBook = value;
		}
	}

	// Token: 0x06006101 RID: 24833 RVA: 0x001C27D0 File Offset: 0x001C09D0
	public bool isDragonOwned()
	{
		return UserState.Instance.IsDragonOwned(this._idDragon);
	}

	// Token: 0x06006102 RID: 24834 RVA: 0x001C27E4 File Offset: 0x001C09E4
	public void reloadParams(bool isUsed, DragonData dragonData, int dragonId)
	{
		this._isUsed = isUsed;
		this._idDragon = dragonId;
		this._dragonData = dragonData;
		this.premiumSprite.gameObject.SetActive(!dragonData.IsPremium);
		this.nameDragonLabel.SetKey(dragonData.Name, false);
		this._delegateTooltip = new EventDelegate(this, "Tooltip");
		if (this.CanChangeDragon)
		{
			this._delegateChange = new EventDelegate(this, "ChangeDragon");
			this.tooltipButton.onClick.Add(this._delegateChange);
			UnityEngine.Object.Destroy(this.toolTip.gameObject);
			this.tooltipButton.onClick.Remove(this._delegateTooltip);
		}
		else if (this.IsInShop)
		{
			this.tooltipButton.onClick.Add(this._delegateTooltip);
			this.tooltipButton.onClick.Remove(this._delegateChange);
		}
		else
		{
			UnityEngine.Object.Destroy(this.toolTip.gameObject);
			this.tooltipButton.onClick.Remove(this._delegateTooltip);
		}
		if (!dragonData.ComingSoonDragon)
		{
			this._delegateBuy = new EventDelegate(this, "BuyDragon");
			this._delegateUpgrade = new EventDelegate(this, "ChangeDragon");
			this._box = this.button.GetComponent<BoxCollider>();
			this.containerDragon.ReloadDragon(dragonData.Id, 0, "GUILevel2", 130f, 121f, false);
			this.tooltipButton.transform.name = "ButtonDragon" + dragonData.Id;
			this._costD = GameData.Instance.GetDragonById(this._idDragon).Cost;
			this.toolTip.dragonId = this._idDragon;
			this.levelLabel.SetText(dragonData.StartLevel.ToString(), false);
			this.ShowButton();
		}
		else
		{
			this.levelLabel.transform.parent.gameObject.SetActive(false);
			this.extraSkinLabel.gameObject.SetActive(false);
			this.lockedObj.SetActive(true);
			this.unlockedObj.SetActive(false);
			this.containerDragon.LoadingSprite.SetActive(false);
			this.containerImage.gameObject.SetActive(true);
			this.containerImage.mainTexture = (Resources.Load(dragonData.ImageName) as Texture);
			this.lockedLabel.SetKey("Coming", false);
		}
	}

	// Token: 0x06006103 RID: 24835 RVA: 0x001C2A6C File Offset: 0x001C0C6C
	public void reloadParamsSkins(bool isUsed, bool isUsedSkin, DragonData dragonData, int dragonId, int skinId)
	{
		this._isUsedSkin = isUsedSkin;
		this._isUsed = isUsed;
		this._idDragon = dragonId;
		this._idDragonSkin = skinId;
		this.premiumSprite.gameObject.SetActive(false);
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(this._idDragon, this._idDragonSkin);
		this.nameDragonLabel.SetKey(dragonSkinByDragonIdAndSkinId.Name, false);
		UnityEngine.Object.Destroy(this.toolTip.gameObject);
		this._delegateBuy = new EventDelegate(this, "BuyDragon");
		this._delegateUpgrade = new EventDelegate(this, "ChangeDragon");
		this._delegateTooltip = new EventDelegate(this, "Tooltip");
		this._box = this.button.GetComponent<BoxCollider>();
		this.containerDragon.ReloadDragon(this._idDragon, this._idDragonSkin, "GUILevel2", 130f, 121f, false);
		this.levelLabel.transform.parent.gameObject.SetActive(false);
		if (this.IsInSkinsShop)
		{
			this.tooltipButton.onClick.Add(this._delegateTooltip);
			this.tooltipButton.onClick.Remove(this._delegateChange);
		}
		this._costD = dragonSkinByDragonIdAndSkinId.Cost;
		this.toolSkinTip.dragonId = this._idDragon;
		this.toolSkinTip.skinId = this._idDragonSkin;
		this.ShowButton();
	}

	// Token: 0x06006104 RID: 24836 RVA: 0x001C2BD4 File Offset: 0x001C0DD4
	private void ShowButton()
	{
		this.extraSkinLabel.gameObject.SetActive(false);
		if (this.IsDragonsBook)
		{
			this.lockedObj.SetActive(false);
			this.unlockedObj.SetActive(true);
			this.button.gameObject.SetActive(false);
		}
		else if (this.IsInShop)
		{
			if (this._isUsed)
			{
				this.lockedObj.SetActive(false);
				this.unlockedObj.SetActive(true);
				this.button.gameObject.SetActive(false);
			}
			else
			{
				bool flag = !GameData.Instance.GetDragonToUnlockInGameMode(GAMEMODE.EPISODE, this._dragonData.Id, false) || GameData.Instance.GetGlobalByKey("can_buy_unlocked_dragons", "0").AsBool;
				this.lockedObj.SetActive(!flag);
				this.unlockedObj.SetActive(flag);
				bool active = UserState.Instance.HasExtraSkins(this._idDragon);
				this.extraSkinLabel.gameObject.SetActive(active);
				if (flag)
				{
					this.buttonLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._costD.Quantity), false);
					if (this._costD.CostType == CostDragon.UseToBuy.GEMS)
					{
						this.resourceIcon.spriteName = "diamond_ico";
					}
					this.button.isEnabled = true;
				}
				else
				{
					this.lockedLabel.SetKey("tid_shop_unlock_dragon", false, new string[]
					{
						GameData.Instance.GetEpisodeThatUnlocksDragon(this._idDragon)
					});
				}
			}
		}
		else if (this.IsInSkinsShop)
		{
			if (this._isUsedSkin)
			{
				this.lockedObj.SetActive(false);
				this.unlockedObj.SetActive(true);
				this.button.gameObject.SetActive(false);
			}
			else if (this._isUsed)
			{
				this.lockedObj.SetActive(false);
				this.unlockedObj.SetActive(true);
				this.buttonLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._costD.Quantity), false);
				if (this._costD.CostType == CostDragon.UseToBuy.GEMS)
				{
					this.resourceIcon.spriteName = "diamond_ico";
				}
				this.button.isEnabled = true;
			}
			else
			{
				this.lockedObj.SetActive(true);
				this.unlockedObj.SetActive(false);
				this.lockedLabel.SetKey("BuyDragonFirst", false, new string[]
				{
					GameData.Instance.GetDragonById(this._idDragon).Name
				});
				this.button.isEnabled = false;
			}
		}
		else
		{
			this.buttonLabel.SetKey("Use", false);
			this.resourceIcon.spriteName = string.Empty;
			this.button.onWaitPress.Add(this._delegateUpgrade);
		}
	}

	// Token: 0x06006105 RID: 24837 RVA: 0x001C2EAC File Offset: 0x001C10AC
	private void PlaySoundPurchase(CostDragon.UseToBuy cd)
	{
		if (cd == CostDragon.UseToBuy.COINS)
		{
			MasterAudio.PlaySoundAndForget("EFBuyCoins", 1f, null, 0f, null);
		}
		else if (cd == CostDragon.UseToBuy.GEMS)
		{
			MasterAudio.PlaySoundAndForget("EFBuyGems", 1f, null, 0f, null);
		}
	}

	// Token: 0x06006106 RID: 24838 RVA: 0x001C2F08 File Offset: 0x001C1108
	public void BuyDragon()
	{
		if (this._costD.CostType == CostDragon.UseToBuy.COINS && UserState.Instance.Coins < this._costD.Quantity)
		{
			if (!this.IsInShop && !this.IsInSkinsShop)
			{
				SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			}
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.DRAGON, this._costD.Quantity);
		}
		else if (!this.IsInSkinsShop && this._costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < this._costD.Quantity && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.DRAGON))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
			PopupFlashOffer.Instance.GemsMissing = this._costD.Quantity - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.DRAGON;
		}
		else if (this.IsInSkinsShop && this._costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < this._costD.Quantity && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.SKIN))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
			PopupFlashOffer.Instance.GemsMissing = this._costD.Quantity - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.SKIN;
		}
		else if (!this.IsInSkinsShop && this._costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < this._costD.Quantity)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.DRAGON, this._costD.Quantity);
		}
		else if (this.IsInSkinsShop && this._costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < this._costD.Quantity)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.SKIN, this._costD.Quantity);
		}
		else
		{
			this.EnableCollider(false);
			bool flag;
			if (this.IsInSkinsShop)
			{
				flag = UserState.Instance.BuyDragonSkin(this._idDragon, this._idDragonSkin);
			}
			else
			{
				flag = UserState.Instance.BuyDragon(this._idDragon);
			}
			if (flag)
			{
				this.PlaySoundPurchase(this._costD.CostType);
				TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
				this.button.onWaitPress.Remove(this._delegateBuy);
				base.StartCoroutine(this.buyButtonEffect());
				this.PlayDragonAnimation();
				this.PlayParticleEffect();
			}
			if (!this.IsInShop && !this.IsInSkinsShop)
			{
				this.EventChangeDragon(this, new OnChangeDragon(this));
			}
		}
	}

	// Token: 0x06006107 RID: 24839 RVA: 0x001C3200 File Offset: 0x001C1400
	public void PlayDragonAnimation()
	{
		this.containerDragon.PlayLevelUpAnimation();
	}

	// Token: 0x06006108 RID: 24840 RVA: 0x001C3210 File Offset: 0x001C1410
	private void PlayParticleEffect()
	{
		if (this.containerDragon != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle_Buy_Dragon")) as GameObject;
			gameObject.transform.position = this.containerDragon.transform.position;
			gameObject.transform.ChangeLayerAndChildrens(this.containerDragon.gameObject.layer);
			UnityEngine.Object.Destroy(gameObject, 2f);
		}
	}

	// Token: 0x06006109 RID: 24841 RVA: 0x001C3284 File Offset: 0x001C1484
	private void EnableCollider(bool enable)
	{
		if (this._box != null)
		{
			this._box.enabled = enable;
		}
	}

	// Token: 0x0600610A RID: 24842 RVA: 0x001C32A4 File Offset: 0x001C14A4
	private IEnumerator buyButtonEffect()
	{
		ProxyPadController.Instance.PadNavigation.LockPress();
		ProxyPadController.Instance.PadNavigation.LockMovement();
		yield return new WaitForSeconds(0.2f);
		this.ReloadButton();
		UserState.Instance.ChangeDragon(this._idDragon, true);
		if (GameController.instance == null && SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			this.EnableCollider(true);
		}
		else if (GameController.instance != null)
		{
			ChangeDragonEffect ddE = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			ddE.IdNewDragon = this._idDragon;
			this._saveDragon = true;
		}
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			FullScreenShop pESI = base.gameObject.GetComponentInParent<FullScreenShop>();
			if (pESI)
			{
				pESI.AddSuportPad();
			}
		}
		ProxyPadController.Instance.PadNavigation.UnlockPress();
		ProxyPadController.Instance.PadNavigation.UnlockMovement();
		yield break;
	}

	// Token: 0x0600610B RID: 24843 RVA: 0x001C32C0 File Offset: 0x001C14C0
	public void Tooltip()
	{
		if (((this.IsInShop && !this._dragonData.ComingSoonDragon) || this.IsInSkinsShop) && this.CanApplyTooltip)
		{
			this.TooltipIsShown = !this.TooltipIsShown;
			this.EventTooltip(this, new OnTooltip(this));
		}
	}

	// Token: 0x0600610C RID: 24844 RVA: 0x001C3320 File Offset: 0x001C1520
	public void ChangeDragon()
	{
		this.EventChangeDragon(this, new OnChangeDragon(this));
	}

	// Token: 0x0600610D RID: 24845 RVA: 0x001C3334 File Offset: 0x001C1534
	public void ReloadButton()
	{
		this._isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(this._idDragon));
		this._isUsedSkin = UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(this._idDragon), this._idDragonSkin);
		this.ShowButton();
	}

	// Token: 0x0600610E RID: 24846 RVA: 0x001C3390 File Offset: 0x001C1590
	private void OnDestroy()
	{
		if (this._saveDragon)
		{
			UserState.Instance.ChangeDragon(this._idDragon, true);
		}
	}

	// Token: 0x04005292 RID: 21138
	private const string CanBuyLockedDragonsGlobalKey = "can_buy_unlocked_dragons";

	// Token: 0x04005293 RID: 21139
	public UILabel nameDragonLabel;

	// Token: 0x04005294 RID: 21140
	public UI3DDragonLoader containerDragon;

	// Token: 0x04005295 RID: 21141
	public UITexture containerImage;

	// Token: 0x04005296 RID: 21142
	public UIButton button;

	// Token: 0x04005297 RID: 21143
	public UILabel buttonLabel;

	// Token: 0x04005298 RID: 21144
	public UISprite resourceIcon;

	// Token: 0x04005299 RID: 21145
	public UIButton tooltipButton;

	// Token: 0x0400529A RID: 21146
	public GameObject lockedObj;

	// Token: 0x0400529B RID: 21147
	public GameObject unlockedObj;

	// Token: 0x0400529C RID: 21148
	public UILabel lockedLabel;

	// Token: 0x0400529D RID: 21149
	public UILabel extraSkinLabel;

	// Token: 0x0400529E RID: 21150
	public ContainerDragonBookToolTip toolTip;

	// Token: 0x0400529F RID: 21151
	public ContainerDragonBookSkinToolTip toolSkinTip;

	// Token: 0x040052A0 RID: 21152
	public UISprite premiumSprite;

	// Token: 0x040052A1 RID: 21153
	public UILabel levelLabel;

	// Token: 0x040052A2 RID: 21154
	[HideInInspector]
	public bool CanChangeDragon;

	// Token: 0x040052A3 RID: 21155
	[HideInInspector]
	public bool TooltipIsShown;

	// Token: 0x040052A4 RID: 21156
	[HideInInspector]
	public bool IsInShop;

	// Token: 0x040052A5 RID: 21157
	[HideInInspector]
	public bool IsInSkinsShop;

	// Token: 0x040052A6 RID: 21158
	[HideInInspector]
	public bool CanApplyTooltip = true;

	// Token: 0x040052A7 RID: 21159
	private bool _isUsed;

	// Token: 0x040052A8 RID: 21160
	private bool _isUsedSkin;

	// Token: 0x040052A9 RID: 21161
	private bool _isDragonsBook = true;

	// Token: 0x040052AA RID: 21162
	private bool _saveDragon;

	// Token: 0x040052AB RID: 21163
	private CostDragon _costD;

	// Token: 0x040052AC RID: 21164
	private BoxCollider _box;

	// Token: 0x040052AD RID: 21165
	[HideInInspector]
	public int _idDragon;

	// Token: 0x040052AE RID: 21166
	public int _idDragonSkin;

	// Token: 0x040052AF RID: 21167
	private DragonData _dragonData;

	// Token: 0x040052B0 RID: 21168
	private EventDelegate _delegateBuy;

	// Token: 0x040052B1 RID: 21169
	private EventDelegate _delegateTooltip;

	// Token: 0x040052B2 RID: 21170
	private EventDelegate _delegateChange;

	// Token: 0x040052B3 RID: 21171
	private EventDelegate _delegateUpgrade;
}
