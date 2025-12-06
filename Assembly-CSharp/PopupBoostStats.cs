using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D26 RID: 3366
public class PopupBoostStats : ViewController
{
	// Token: 0x060063E7 RID: 25575 RVA: 0x001D4B90 File Offset: 0x001D2D90
	public static PopupBoostStats Create()
	{
		GameObject original = Resources.Load("Popups/PopupBoostStats") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupBoostStats component = gameObject.GetComponent<PopupBoostStats>();
		component.Init();
		return component;
	}

	// Token: 0x060063E8 RID: 25576 RVA: 0x001D4BC4 File Offset: 0x001D2DC4
	private void Start()
	{
	}

	// Token: 0x060063E9 RID: 25577 RVA: 0x001D4BC8 File Offset: 0x001D2DC8
	public override void Init()
	{
		base.Init();
		this.amountToSeparate = GameData.Instance.DragonBoostCost.BoostList.Count;
		int num = this.amountToSeparate - 1;
		this.separation = this.SizeBarHelper.width / this.amountToSeparate;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.Separator.gameObject);
			gameObject.transform.parent = this.Separator.transform.parent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = this.SizeBarHelper.transform.localPosition + new Vector3((float)(this.separation * (i + 1)), 0f, 0f);
			gameObject.name = "Sep " + i;
		}
		this.Separator.gameObject.SetActive(false);
		this.dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		this.dus = UserState.Instance.GetDragonOwnedById(this.dragonId);
		float num2 = 10f;
		this.PercentLabel.SetText(num2 + " %", false);
		this.SetBoostLevel();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpBoostStats, true);
		if (this.BlockedButton.activeSelf)
		{
			ProxyPadController.Instance.PadNavigation.ForceFocusButton("ContainerClose");
		}
	}

	// Token: 0x060063EA RID: 25578 RVA: 0x001D4D4C File Offset: 0x001D2F4C
	public void OnBuyPressed()
	{
		if (this.dus.BoostLevel < GameData.Instance.DragonBoostCost.BoostList.Count)
		{
			if (UserState.Instance.BuyDragonUpgrade(this.dragonId))
			{
				this.SetBoostLevel();
				NodemapScenesController.Instance.DragonUpgradeScreenUI.UpdateStats();
				MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
			}
			else
			{
				int value = GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel).Cost.Value;
				if (GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GEMS && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.BOOST_STATS))
				{
					UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
					PopupFlashOffer.Instance.GemsMissing = value - UserState.Instance.Gems;
					PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.BOOST_STATS;
				}
				else if (GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.BOOST_STATS, value);
				}
				else if (GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.BOOST_STATS, value);
				}
			}
		}
	}

	// Token: 0x060063EB RID: 25579 RVA: 0x001D4EE0 File Offset: 0x001D30E0
	private void SetBoostLevel()
	{
		int num = this.dus.BoostLevel * this.separation;
		if (this.dus.BoostLevel >= this.amountToSeparate)
		{
			num = this.GreenPanel.gameObject.transform.parent.GetComponent<UIWidget>().width;
		}
		int absolute = (this.dus.BoostLevel < this.amountToSeparate) ? (num + this.separation) : (num - 2);
		int num2 = (this.dus.BoostLevel < GameData.Instance.DragonBoostCost.BoostList.Count) ? (this.dus.BoostLevel + 1) : this.dus.BoostLevel;
		if (num2 >= this.amountToSeparate)
		{
			absolute = this.YellowPanel.gameObject.transform.parent.GetComponent<UIWidget>().width;
		}
		this.GreenPanel.rightAnchor.absolute = num;
		this.YellowPanel.rightAnchor.absolute = absolute;
		BoosterCostInfo boostInfo = GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel);
		if (boostInfo != null)
		{
			int value = boostInfo.Cost.Value;
			this.CostLabel.SetText(value + string.Empty, false);
		}
		this.BoostButton.SetActive(this.dus.BoostLevel < this.amountToSeparate);
		this.BlockedButton.SetActive(this.dus.BoostLevel >= this.amountToSeparate);
		this.baseStatHealth.SetText((int)this.dus.MaxHealth() + string.Empty, false);
		this.boostedStatHealth.SetText((int)this.dus.GetStat(STATS_DRAGON.HEALTH, num2) + string.Empty, false);
		this.maxBoostedStatHealth.SetText((int)this.dus.MaxHealth() + string.Empty, false);
		this.baseStatDamage.SetText((int)this.dus.AttackDamage() + string.Empty, false);
		this.boostedStatDamage.SetText((int)this.dus.GetStat(STATS_DRAGON.ATTACK_DMG, num2) + string.Empty, false);
		this.maxBoostedStatDamage.SetText((int)this.dus.AttackDamage() + string.Empty, false);
		this.desc.gameObject.SetActive(this.dus.BoostLevel < this.amountToSeparate);
		this.maxDesc.gameObject.SetActive(this.dus.BoostLevel >= this.amountToSeparate);
		this.HealthContainer.SetActive(this.dus.BoostLevel < this.amountToSeparate);
		this.BoostedHealthContainer.SetActive(this.dus.BoostLevel >= this.amountToSeparate);
		this.DamageContainer.SetActive(this.dus.BoostLevel < this.amountToSeparate);
		this.BoostedDamageContainer.SetActive(this.dus.BoostLevel >= this.amountToSeparate);
		if (this.BlockedButton.activeSelf)
		{
			ProxyPadController.Instance.PadNavigation.ForceFocusButton("ContainerClose");
		}
	}

	// Token: 0x060063EC RID: 25580 RVA: 0x001D5250 File Offset: 0x001D3450
	public override void OnClose()
	{
		base.OnClose();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
		if (this.dus.BoostLevel < GameData.Instance.DragonBoostCost.BoostList.Count)
		{
			int value = GameData.Instance.DragonBoostCost.GetBoostInfo(this.dus.BoostLevel).Cost.Value;
			if (UserState.Instance.Gems < value && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.BOOST_STATS_CLOSE))
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
				PopupFlashOffer.Instance.GemsMissing = value - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.BOOST_STATS_CLOSE;
			}
		}
	}

	// Token: 0x04005588 RID: 21896
	public UISprite Separator;

	// Token: 0x04005589 RID: 21897
	public UIWidget SizeBarHelper;

	// Token: 0x0400558A RID: 21898
	public UILabel PercentLabel;

	// Token: 0x0400558B RID: 21899
	public UILabel CostLabel;

	// Token: 0x0400558C RID: 21900
	public UIPanel GreenPanel;

	// Token: 0x0400558D RID: 21901
	public UIPanel YellowPanel;

	// Token: 0x0400558E RID: 21902
	public GameObject BoostButton;

	// Token: 0x0400558F RID: 21903
	public GameObject BlockedButton;

	// Token: 0x04005590 RID: 21904
	public UILabel baseStatHealth;

	// Token: 0x04005591 RID: 21905
	public UILabel boostedStatHealth;

	// Token: 0x04005592 RID: 21906
	public UILabel maxBoostedStatHealth;

	// Token: 0x04005593 RID: 21907
	public UILabel baseStatDamage;

	// Token: 0x04005594 RID: 21908
	public UILabel boostedStatDamage;

	// Token: 0x04005595 RID: 21909
	public UILabel maxBoostedStatDamage;

	// Token: 0x04005596 RID: 21910
	public GameObject HealthContainer;

	// Token: 0x04005597 RID: 21911
	public GameObject BoostedHealthContainer;

	// Token: 0x04005598 RID: 21912
	public GameObject DamageContainer;

	// Token: 0x04005599 RID: 21913
	public GameObject BoostedDamageContainer;

	// Token: 0x0400559A RID: 21914
	public GameObject desc;

	// Token: 0x0400559B RID: 21915
	public GameObject maxDesc;

	// Token: 0x0400559C RID: 21916
	private int amountToSeparate = 10;

	// Token: 0x0400559D RID: 21917
	private int dragonId;

	// Token: 0x0400559E RID: 21918
	private DragonUserState dus;

	// Token: 0x0400559F RID: 21919
	private int separation;
}
