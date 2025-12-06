using System;
using UnityEngine;

// Token: 0x02000A9E RID: 2718
public class InGameShopCell : MonoBehaviour
{
	// Token: 0x06005036 RID: 20534 RVA: 0x0016DDE8 File Offset: 0x0016BFE8
	public void SetIAPData(IAPData data)
	{
		this._iapData = data;
		this.IAPTexture.mainTexture = (Resources.Load("IAP/" + this._iapData.ImageName) as Texture);
		this.IAPAmount.SetText(PrototypeHelper.FormatValueWithPoints(this._iapData.Gems), false);
		bool flag = GameData.Instance.IsGemsIAPOfferActive() && this._iapData.IsGemOfferIAP();
		this.BadgeOffer.SetActive(flag);
		this.IAPPrice.gameObject.SetActive(!flag);
		this.IAPriceOffer.gameObject.SetActive(flag);
		this.IAPriceOfferCross.gameObject.SetActive(flag);
		if (flag)
		{
			this.IAPriceOffer.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(this._iapData.IapId), false);
			IAPData iapdataByInternalId = GameData.Instance.GetIAPDataByInternalId(this._iapData.BaseIAPId);
			if (iapdataByInternalId != null)
			{
				this.IAPriceOfferCross.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iapdataByInternalId.IapId), false);
			}
			else
			{
				this.IAPriceOfferCross.Clear();
			}
		}
		else
		{
			this.IAPPrice.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(this._iapData.IapId), false);
		}
	}

	// Token: 0x06005037 RID: 20535 RVA: 0x0016DF28 File Offset: 0x0016C128
	public void OnBuyButton()
	{
		InAppPurchaseHelper.OnPurchaseProductButtonClicked(this._iapData.IapId);
	}

	// Token: 0x0400400F RID: 16399
	public UITexture IAPTexture;

	// Token: 0x04004010 RID: 16400
	public UILabel IAPAmount;

	// Token: 0x04004011 RID: 16401
	public UILabel IAPPrice;

	// Token: 0x04004012 RID: 16402
	public UILabel IAPriceOffer;

	// Token: 0x04004013 RID: 16403
	public UILabel IAPriceOfferCross;

	// Token: 0x04004014 RID: 16404
	public GameObject BadgeOffer;

	// Token: 0x04004015 RID: 16405
	private IAPData _iapData;
}
