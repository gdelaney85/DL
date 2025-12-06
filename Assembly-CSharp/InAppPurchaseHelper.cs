using System;
using SocialPoint.Base;
using SocialPoint.Purchase;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000BBF RID: 3007
public static class InAppPurchaseHelper
{
	// Token: 0x06005A51 RID: 23121 RVA: 0x0019B4A8 File Offset: 0x001996A8
	public static bool ExistsIAP(string iapId)
	{
		Product[] productList = ServiceLocator.Instance.PurchaseStore.ProductList;
		for (int i = 0; i < productList.Length; i++)
		{
			if (productList[i].Id == iapId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005A52 RID: 23122 RVA: 0x0019B4F4 File Offset: 0x001996F4
	public static bool IAPLoaded()
	{
		return ServiceLocator.Instance.PurchaseStore.HasProductsLoaded;
	}

	// Token: 0x06005A53 RID: 23123 RVA: 0x0019B508 File Offset: 0x00199708
	public static Product GetProductForId(string productId)
	{
		return Array.Find<Product>(ServiceLocator.Instance.PurchaseStore.ProductList, (Product p) => p.Id.Equals(productId));
	}

	// Token: 0x06005A54 RID: 23124 RVA: 0x0019B544 File Offset: 0x00199744
	public static string GetFormattedPriceForProduct(string productId)
	{
		return InAppPurchaseHelper.GetProductForId(productId).FormattedPrice;
	}

	// Token: 0x06005A55 RID: 23125 RVA: 0x0019B560 File Offset: 0x00199760
	public static float GetRawPriceForProduct(string productId)
	{
		return InAppPurchaseHelper.GetProductForId(productId).Price;
	}

	// Token: 0x06005A56 RID: 23126 RVA: 0x0019B57C File Offset: 0x0019977C
	public static void OnPurchaseStoreProductsUpdated(LoadProductsState state, Error error)
	{
		if (error != null || state == LoadProductsState.Success)
		{
		}
	}

	// Token: 0x06005A57 RID: 23127 RVA: 0x0019B590 File Offset: 0x00199790
	public static void OnPurchaseProductButtonClicked(string productId)
	{
		ServiceLocator.Instance.PurchaseStore.Purchase(productId);
	}

	// Token: 0x06005A58 RID: 23128 RVA: 0x0019B5A4 File Offset: 0x001997A4
	public static void OnPurchaseUpdated(PurchaseState state, string productId)
	{
		InAppPurchaseHelper.TrackPurchaseUpdated(state, productId);
		PopupInGameShopController popupInGameShopController = UnityEngine.Object.FindObjectOfType<PopupInGameShopController>();
		switch (state)
		{
		case PurchaseState.PurchaseStarted:
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(false);
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(false);
			}
			break;
		case PurchaseState.ValidateFailed:
		case PurchaseState.ValidateFailedMissingNetwork:
		case PurchaseState.PurchaseFailed:
		case PurchaseState.AlreadyBeingPurchased:
			if (PopupFlashOffer.IsActive)
			{
				PopupFlashOffer.Instance.EnableButtons(true);
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(true);
			}
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
			break;
		case PurchaseState.PurchaseCanceled:
			if (PopupFlashOffer.IsActive)
			{
				PopupFlashOffer.Instance.EnableButtons(true);
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.EnableButtons(true);
			}
			break;
		case PurchaseState.PurchaseConsumed:
			if (GameData.Instance.IsFlashOfferActive() && productId == GameData.Instance.OfferManager.Offer.OfferID)
			{
				GameData.Instance.OfferManager.OfferBoughtComplete();
				if (PopupFlashOffer.IsActive)
				{
					PopupFlashOffer.Instance.EnableButtons(true);
					EventTrackerHelper.FlashOfferPopupClose("buy", PopupFlashOffer.Instance.Trigger.ToString(), PopupFlashOffer.Instance.GemsMissing, GameData.Instance.OfferManager.FirstTimeCheck);
					UIController.Instance.Pop(false);
				}
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
			}
			if (popupInGameShopController != null)
			{
				popupInGameShopController.OnClose();
			}
			break;
		}
	}

	// Token: 0x06005A59 RID: 23129 RVA: 0x0019B80C File Offset: 0x00199A0C
	private static void TrackPurchaseUpdated(PurchaseState state, string productId)
	{
		switch (state)
		{
		case PurchaseState.PurchaseStarted:
			InAppPurchaseHelper.GeneratePurchaseSession();
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1000", state.ToString(), productId);
			break;
		case PurchaseState.ValidateFailed:
		case PurchaseState.ValidateFailedMissingNetwork:
		case PurchaseState.PurchaseFailed:
		case PurchaseState.AlreadyBeingPurchased:
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1002", state.ToString(), productId);
			InAppPurchaseHelper.ClearPurchaseSession();
			break;
		case PurchaseState.PurchaseCanceled:
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1001", state.ToString(), productId);
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1002", state.ToString(), productId);
			InAppPurchaseHelper.ClearPurchaseSession();
			break;
		case PurchaseState.PurchaseConsumed:
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1002", state.ToString(), productId);
			InAppPurchaseHelper.ClearPurchaseSession();
			break;
		}
	}

	// Token: 0x06005A5A RID: 23130 RVA: 0x0019B8FC File Offset: 0x00199AFC
	public static PurchaseGameInfo OnPurchaseCompleted(Receipt receipt, PurchaseResponseType response)
	{
		InAppPurchaseHelper.TrackPurchaseCompleted(receipt, response);
		if (response == PurchaseResponseType.Complete)
		{
			IAPData iapdata;
			if (GameData.Instance.OfferManager.Offer.OfferID == receipt.ProductId)
			{
				iapdata = GameData.Instance.GetIAPDataByInternalId(GameData.Instance.OfferManager.Offer.IDPackOffered);
			}
			else
			{
				iapdata = GameData.Instance.GetIAPDataById(receipt.ProductId);
			}
			if (UserState.IsValid)
			{
				UserState.Instance.IAPComplete(iapdata);
			}
			return new PurchaseGameInfo(iapdata.Name, (iapdata.Coins <= 0) ? "c" : "g", (iapdata.Coins <= 0) ? iapdata.Gems : iapdata.Coins, null);
		}
		if (response == PurchaseResponseType.Error)
		{
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.ShopFullScreenUI.EnableAllButtons(true);
				if (NodemapScenesController.Instance.InitScreenUI.isActiveAndEnabled)
				{
					NodemapScenesController.Instance.ShowLoading(false);
				}
			}
			if (SharedDataDragon.Instance.nodeMapPopUpController)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
			}
		}
		return null;
	}

	// Token: 0x06005A5B RID: 23131 RVA: 0x0019BA38 File Offset: 0x00199C38
	private static void TrackPurchaseCompleted(Receipt receipt, PurchaseResponseType response)
	{
		switch (response + 1)
		{
		case PurchaseResponseType.Complete:
		case PurchaseResponseType.Duplicated:
		case (PurchaseResponseType)2:
			InAppPurchaseHelper.TrackPurchase(InAppPurchaseHelper.GetPurchaseSession(), "1001", response.ToString(), receipt.ProductId);
			break;
		}
	}

	// Token: 0x06005A5C RID: 23132 RVA: 0x0019BA88 File Offset: 0x00199C88
	private static void TrackPurchase(string uid, string step, string result, string productId)
	{
		EventTrackerHelper.PaymentStep(uid, step, result, productId);
	}

	// Token: 0x06005A5D RID: 23133 RVA: 0x0019BA94 File Offset: 0x00199C94
	private static void GeneratePurchaseSession()
	{
		InAppPurchaseHelper._purchaseSessionUID = RandomUtils.GetUuid("N");
	}

	// Token: 0x06005A5E RID: 23134 RVA: 0x0019BAA8 File Offset: 0x00199CA8
	private static void ClearPurchaseSession()
	{
		InAppPurchaseHelper._purchaseSessionUID = string.Empty;
	}

	// Token: 0x06005A5F RID: 23135 RVA: 0x0019BAB4 File Offset: 0x00199CB4
	private static string GetPurchaseSession()
	{
		return InAppPurchaseHelper._purchaseSessionUID;
	}

	// Token: 0x04004B42 RID: 19266
	private const string PurchaseFunnelStart = "1000";

	// Token: 0x04004B43 RID: 19267
	private const string PurchaseFunnelBackendResponse = "1001";

	// Token: 0x04004B44 RID: 19268
	private const string PurchaseFunnelEnd = "1002";

	// Token: 0x04004B45 RID: 19269
	private static string _purchaseSessionUID;
}
