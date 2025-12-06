using System;
using UnityEngine;

// Token: 0x02000B4E RID: 2894
public class OfferBadgeContainer : MonoBehaviour
{
	// Token: 0x06005702 RID: 22274 RVA: 0x00189250 File Offset: 0x00187450
	private void OnEnable()
	{
		string spriteName = string.Empty;
		int num = 0;
		if (GameData.Instance.IsShopOfferActive())
		{
			spriteName = GameData.Instance.ShopIAPManager.GetOfferTypeImage();
			num = GameData.Instance.ShopIAPManager.DiscountNumber;
		}
		else if (GameData.Instance.IsFlashOfferActive())
		{
			spriteName = GameData.Instance.OfferManager.GetOfferTypeImage();
			num = GameData.Instance.OfferManager.Offer.DiscountNumber;
		}
		if (this.DiscountOfferSprite != null)
		{
			this.DiscountOfferSprite.spriteName = spriteName;
		}
		this.LabelDiscount.SetKey("tid_offer_percent", false, new string[]
		{
			num.ToString()
		});
	}

	// Token: 0x04004760 RID: 18272
	public UILabel LabelDiscount;

	// Token: 0x04004761 RID: 18273
	public UISprite DiscountOfferSprite;
}
