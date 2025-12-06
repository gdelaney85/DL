using System;
using System.Collections.Generic;
using System.Diagnostics;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Purchase
{
	// Token: 0x02000558 RID: 1368
	public class SocialPointPurchaseStore : IGamePurchaseStore
	{
		// Token: 0x06002EA6 RID: 11942 RVA: 0x000D0994 File Offset: 0x000CEB94
		public SocialPointPurchaseStore(IHttpClient httpClient, ICommandQueue commandQueue)
		{
			this._purchaseStore = new AndroidPurchaseStore();
			this._httpClient = httpClient;
			this._commandQueue = commandQueue;
			this._purchaseStore.ValidatePurchase = new ValidatePurchaseDelegate(this.SocialPointValidatePurchase);
			this._purchasesInProcess = new List<string>();
			this.ProductListReceived = false;
			this.RegisterEvents();
		}

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06002EA7 RID: 11943 RVA: 0x000D09F0 File Offset: 0x000CEBF0
		// (remove) Token: 0x06002EA8 RID: 11944 RVA: 0x000D0A00 File Offset: 0x000CEC00
		public event ProductsUpdatedDelegate ProductsUpdated
		{
			add
			{
				this._purchaseStore.ProductsUpdated += value;
			}
			remove
			{
				this._purchaseStore.ProductsUpdated -= value;
			}
		}

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06002EA9 RID: 11945 RVA: 0x000D0A10 File Offset: 0x000CEC10
		// (remove) Token: 0x06002EAA RID: 11946 RVA: 0x000D0A20 File Offset: 0x000CEC20
		public event PurchaseUpdatedDelegate PurchaseUpdated
		{
			add
			{
				this._purchaseStore.PurchaseUpdated += value;
			}
			remove
			{
				this._purchaseStore.PurchaseUpdated -= value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000D0A30 File Offset: 0x000CEC30
		// (set) Token: 0x06002EAC RID: 11948 RVA: 0x000D0A38 File Offset: 0x000CEC38
		public bool ProductListReceived { get; private set; }

		// Token: 0x06002EAD RID: 11949 RVA: 0x000D0A44 File Offset: 0x000CEC44
		public void SetUseAppReceipt(bool shouldUseAppReceipt)
		{
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000D0A48 File Offset: 0x000CEC48
		public void Setup(AttrDic settings)
		{
			this._purchaseStore.Setup(settings);
		}

		// Token: 0x17000775 RID: 1909
		// (set) Token: 0x06002EAF RID: 11951 RVA: 0x000D0A58 File Offset: 0x000CEC58
		public GetUserIdDelegate GetUserId
		{
			set
			{
				this._purchaseStore.GetUserId = value;
			}
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000D0A68 File Offset: 0x000CEC68
		[Conditional("DEBUG_SPPURCHASE")]
		private void DebugLog(string msg)
		{
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000D0A6C File Offset: 0x000CEC6C
		private void SocialPointValidatePurchase(Receipt receipt, ValidatePurchaseResponseDelegate response)
		{
			if (this._purchaseStore is MockPurchaseStore)
			{
				PurchaseGameInfo info = this._purchaseCompleted(receipt, PurchaseResponseType.Complete);
				this.TrackPurchaseStart(receipt, info);
				return;
			}
			HttpRequest httpRequest = new HttpRequest();
			if (this.RequestSetup != null)
			{
				this.RequestSetup(httpRequest, this.UriPayment);
			}
			AttrDic attrDic = new AttrDic(null);
			attrDic.Set("purchaseData", new AttrString(receipt.OriginalJson));
			attrDic.Set("dataSignature", new AttrString(receipt.DataSignature));
			httpRequest.AddParam("order_data_base64", new JsonAttrSerializer().SerializeString(attrDic));
			this._httpClient.Send(httpRequest, delegate(HttpResponse _1)
			{
				this.OnBackendResponse(_1, response, receipt);
			});
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000D0B58 File Offset: 0x000CED58
		private void OnBackendResponse(HttpResponse resp, ValidatePurchaseResponseDelegate response, Receipt receipt)
		{
			int statusCode = resp.StatusCode;
			if (statusCode != 264)
			{
				if (statusCode == 265)
				{
					this._purchaseCompleted(receipt, PurchaseResponseType.Duplicated);
					response(PurchaseResponseType.Duplicated);
					return;
				}
				if (statusCode != 200)
				{
					if (statusCode != 480)
					{
						response(PurchaseResponseType.Error);
						this._purchaseCompleted(receipt, PurchaseResponseType.Error);
						return;
					}
					this._purchaseCompleted(receipt, PurchaseResponseType.Error);
					response(PurchaseResponseType.Error);
					return;
				}
			}
			this._purchaseStore.PurchaseStateChanged(PurchaseState.ValidateSuccess, receipt.ProductId);
			this.PurchaseSync(receipt, response);
			PurchaseGameInfo info = this._purchaseCompleted(receipt, PurchaseResponseType.Complete);
			this.TrackPurchaseStart(receipt, info);
			this._commandQueue.Send(null);
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x000D0C30 File Offset: 0x000CEE30
		private void TrackPurchaseStart(Receipt receipt, PurchaseGameInfo info)
		{
			if (this.TrackEvent == null || info == null)
			{
				return;
			}
			AttrDic attrDic = info.AdditionalData ?? new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("order", attrDic2);
			attrDic2.SetValue("transaction_id", receipt.OrderId);
			attrDic2.SetValue("product_id", receipt.ProductId);
			attrDic2.SetValue("payment_provider", receipt.Store);
			attrDic2.SetValue("offer", info.OfferName);
			attrDic2.SetValue("resource_type", info.ResourceName);
			attrDic2.SetValue("resource_amount", info.ResourceAmount);
			if (this.ProductList.Length > 0)
			{
				List<Product> list = new List<Product>(this.ProductList);
				Product product = list.Find((Product x) => x.Id == receipt.ProductId);
				if (product.Id != default(Product).Id)
				{
					attrDic2.SetValue("amount_gross", product.Price);
				}
			}
			this.TrackEvent("monetization.transaction_start", attrDic, null);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000D0D7C File Offset: 0x000CEF7C
		private void PurchaseSync(Receipt receipt, ValidatePurchaseResponseDelegate response)
		{
			PurchaseCommand cmd = new PurchaseCommand(receipt.OrderId, receipt.Store);
			this._commandQueue.Add(cmd, delegate(Error err, AttrDic data)
			{
				if (Error.IsNullOrEmpty(err))
				{
					response(PurchaseResponseType.Complete);
				}
			});
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x000D0DC4 File Offset: 0x000CEFC4
		public string UriPayment
		{
			get
			{
				return "purchase/google_play";
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000D0DCC File Offset: 0x000CEFCC
		public Product[] ProductList
		{
			get
			{
				return this._purchaseStore.ProductList;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x000D0DDC File Offset: 0x000CEFDC
		public bool HasProductsLoaded
		{
			get
			{
				return this._purchaseStore.HasProductsLoaded;
			}
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000D0DEC File Offset: 0x000CEFEC
		public void LoadProducts(string[] productIds)
		{
			this._purchaseStore.LoadProducts(productIds);
		}

		// Token: 0x17000779 RID: 1913
		// (set) Token: 0x06002EB9 RID: 11961 RVA: 0x000D0DFC File Offset: 0x000CEFFC
		public PurchaseCompletedDelegate PurchaseCompleted
		{
			set
			{
				if (this._purchaseCompleted != null && this._purchaseCompleted != value)
				{
					throw new Exception("Only one delegate allowed!");
				}
				if (this._purchaseCompleted == null)
				{
					this._purchaseCompleted = value;
				}
			}
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000D0E38 File Offset: 0x000CF038
		public bool Purchase(string productId)
		{
			UnityEngine.Debug.Log("Purchase: " + this._purchasesInProcess.Contains(productId));
			if (this._purchasesInProcess.Contains(productId))
			{
				this._purchaseStore.PurchaseStateChanged(PurchaseState.AlreadyBeingPurchased, productId);
				return false;
			}
			this._purchasesInProcess.Add(productId);
			return this._purchaseStore.Purchase(productId);
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000D0EA0 File Offset: 0x000CF0A0
		public void ForceFinishPendingTransactions()
		{
			this._purchaseStore.ForceFinishPendingTransactions();
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000D0EB0 File Offset: 0x000CF0B0
		public virtual void Dispose()
		{
			this.UnregisterEvents();
			this._commandQueue = null;
			this._purchaseStore.Dispose();
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000D0ECC File Offset: 0x000CF0CC
		private void RegisterEvents()
		{
			this.ProductsUpdated += this.OnCheckProducts;
			this.PurchaseUpdated += this.OnPurchaseUpdated;
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000D0F00 File Offset: 0x000CF100
		private void UnregisterEvents()
		{
			this.ProductsUpdated -= this.OnCheckProducts;
			this.PurchaseUpdated -= this.OnPurchaseUpdated;
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x000D0F34 File Offset: 0x000CF134
		private void OnCheckProducts(LoadProductsState state, Error error)
		{
			if (state == LoadProductsState.Success)
			{
				if (this.ProductList.Length > 0)
				{
					this.Currency = this.ProductList[0].Currency;
				}
				this.ProductListReceived = true;
			}
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000D0F74 File Offset: 0x000CF174
		private void OnPurchaseUpdated(PurchaseState state, string productId)
		{
			switch (state)
			{
			case PurchaseState.PurchaseFailed:
			case PurchaseState.PurchaseCanceled:
			case PurchaseState.PurchaseConsumed:
				UnityEngine.Debug.Log(string.Concat(new object[]
				{
					"OnPurchaseUpdated: ",
					state,
					" ",
					productId
				}));
				this._purchasesInProcess.Remove(productId);
				break;
			}
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x000D0FE0 File Offset: 0x000CF1E0
		public void SetProductMockList(IEnumerable<Product> productMockList)
		{
			if (this._purchaseStore is MockPurchaseStore)
			{
				(this._purchaseStore as MockPurchaseStore).SetProductMockList(productMockList);
			}
		}

		// Token: 0x04002116 RID: 8470
		private const string HttpParamOrderData = "order_data_base64";

		// Token: 0x04002117 RID: 8471
		private const string HttpParamPurchaseData = "purchaseData";

		// Token: 0x04002118 RID: 8472
		private const string HttpParamDataSignature = "dataSignature";

		// Token: 0x04002119 RID: 8473
		private const string AttrKeyStatus = "status";

		// Token: 0x0400211A RID: 8474
		private const string EventNameMonetizationTransactionStart = "monetization.transaction_start";

		// Token: 0x0400211B RID: 8475
		private IPurchaseStore _purchaseStore;

		// Token: 0x0400211C RID: 8476
		private IHttpClient _httpClient;

		// Token: 0x0400211D RID: 8477
		private ICommandQueue _commandQueue;

		// Token: 0x0400211E RID: 8478
		private List<string> _purchasesInProcess;

		// Token: 0x0400211F RID: 8479
		private PurchaseCompletedDelegate _purchaseCompleted;

		// Token: 0x04002120 RID: 8480
		public string Currency;

		// Token: 0x04002121 RID: 8481
		public SocialPointPurchaseStore.TrackEventDelegate TrackEvent;

		// Token: 0x04002122 RID: 8482
		public SocialPointPurchaseStore.RequestSetupDelegate RequestSetup;

		// Token: 0x02000559 RID: 1369
		private enum BackendResponse
		{
			// Token: 0x04002125 RID: 8485
			ORDER_INVALID = 480,
			// Token: 0x04002126 RID: 8486
			ORDER_NOTSYNC = 264,
			// Token: 0x04002127 RID: 8487
			ORDER_SYNCED
		}

		// Token: 0x02000E65 RID: 3685
		// (Invoke) Token: 0x06006F52 RID: 28498
		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x02000E66 RID: 3686
		// (Invoke) Token: 0x06006F56 RID: 28502
		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);
	}
}
