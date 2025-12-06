using System;
using UnityEngine;

// Token: 0x02000AB7 RID: 2743
public class PopupFlashOffer : ViewController
{
	// Token: 0x06005130 RID: 20784 RVA: 0x001758A8 File Offset: 0x00173AA8
	public static PopupFlashOffer Create()
	{
		GameObject original = Resources.Load("Popups/PopupFlashOffer") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupFlashOffer component = gameObject.GetComponent<PopupFlashOffer>();
		component.Init();
		return component;
	}

	// Token: 0x170008F7 RID: 2295
	// (get) Token: 0x06005131 RID: 20785 RVA: 0x001758DC File Offset: 0x00173ADC
	public static bool IsActive
	{
		get
		{
			return PopupFlashOffer._instance != null;
		}
	}

	// Token: 0x170008F8 RID: 2296
	// (get) Token: 0x06005132 RID: 20786 RVA: 0x001758EC File Offset: 0x00173AEC
	public static PopupFlashOffer Instance
	{
		get
		{
			return PopupFlashOffer._instance;
		}
	}

	// Token: 0x06005133 RID: 20787 RVA: 0x001758F4 File Offset: 0x00173AF4
	public override void Init()
	{
		base.Init();
		PopupFlashOffer._instance = this;
		OfferData offer = GameData.Instance.OfferManager.Offer;
		IAPData iapdataByInternalId = GameData.Instance.GetIAPDataByInternalId(offer.IDPackOffered);
		this.remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
		this.PriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(GameData.Instance.OfferManager.Offer.OfferID), false);
		this.CrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iapdataByInternalId.IapId), false);
		this.PercentageLabel.SetKey("tid_offer_percent", false, new string[]
		{
			GameData.Instance.OfferManager.Offer.DiscountNumber.ToString()
		});
		this.TimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)this.remOfferTime), false);
		this.AmountGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(iapdataByInternalId.Gems), false);
		this.IAPImage.mainTexture = (Texture)Resources.Load("IAP/" + offer.OfferImageName);
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x00175A0C File Offset: 0x00173C0C
	private void Update()
	{
		int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
		if (remainingTime < 0)
		{
			EventTrackerHelper.FlashOfferPopupClose("end_offer", this.Trigger.ToString(), this.GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
			base.OnClose();
			PopupFlashOffer._instance = null;
		}
		else if (remainingTime != this.remOfferTime)
		{
			this.remOfferTime = remainingTime;
			this.TimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec((float)this.remOfferTime), false);
		}
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x00175AAC File Offset: 0x00173CAC
	public void EnableButtons(bool enable)
	{
		this.buyLoading.SetActive(!enable);
		base.updateColliders(enable, null);
	}

	// Token: 0x06005136 RID: 20790 RVA: 0x00175AC8 File Offset: 0x00173CC8
	public void OnBuyPress()
	{
		this.EnableButtons(false);
		GameData.Instance.OfferManager.BuyOffer();
	}

	// Token: 0x06005137 RID: 20791 RVA: 0x00175AE0 File Offset: 0x00173CE0
	public override void OnClose()
	{
		EventTrackerHelper.FlashOfferPopupClose("close_popup", this.Trigger.ToString(), this.GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
		PopupFlashOffer._instance = null;
	}

	// Token: 0x0400417D RID: 16765
	public UILabel AmountGemsLabel;

	// Token: 0x0400417E RID: 16766
	public UILabel TimeLabel;

	// Token: 0x0400417F RID: 16767
	public UILabel PercentageLabel;

	// Token: 0x04004180 RID: 16768
	public UILabel CrossPriceLabel;

	// Token: 0x04004181 RID: 16769
	public UILabel PriceLabel;

	// Token: 0x04004182 RID: 16770
	public UITexture IAPImage;

	// Token: 0x04004183 RID: 16771
	public GameObject buyLoading;

	// Token: 0x04004184 RID: 16772
	[HideInInspector]
	public OfferData.TransactionType Trigger;

	// Token: 0x04004185 RID: 16773
	[HideInInspector]
	public int GemsMissing;

	// Token: 0x04004186 RID: 16774
	private int remOfferTime;

	// Token: 0x04004187 RID: 16775
	private static PopupFlashOffer _instance;
}
