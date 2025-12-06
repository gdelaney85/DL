using System;

// Token: 0x02000B51 RID: 2897
public class OfferManager
{
	// Token: 0x06005735 RID: 22325 RVA: 0x0018965C File Offset: 0x0018785C
	public OfferManager(OfferData data)
	{
		this.Offer = data;
	}

	// Token: 0x17000A99 RID: 2713
	// (get) Token: 0x06005737 RID: 22327 RVA: 0x00189678 File Offset: 0x00187878
	// (set) Token: 0x06005736 RID: 22326 RVA: 0x0018966C File Offset: 0x0018786C
	public OfferData Offer { get; private set; }

	// Token: 0x17000A9A RID: 2714
	// (get) Token: 0x06005739 RID: 22329 RVA: 0x0018968C File Offset: 0x0018788C
	// (set) Token: 0x06005738 RID: 22328 RVA: 0x00189680 File Offset: 0x00187880
	public bool IsActive { get; set; }

	// Token: 0x17000A9B RID: 2715
	// (get) Token: 0x0600573A RID: 22330 RVA: 0x00189694 File Offset: 0x00187894
	// (set) Token: 0x0600573B RID: 22331 RVA: 0x001896B0 File Offset: 0x001878B0
	public bool FirstTimeCheck
	{
		get
		{
			bool firstTimeCheck = this._firstTimeCheck;
			this._firstTimeCheck = false;
			return firstTimeCheck;
		}
		set
		{
			this._firstTimeCheck = value;
		}
	}

	// Token: 0x17000A9C RID: 2716
	// (get) Token: 0x0600573C RID: 22332 RVA: 0x001896BC File Offset: 0x001878BC
	public bool CanBeBought
	{
		get
		{
			return this.IsActive && !UserState.Instance.OfferPayed && InAppPurchaseHelper.IAPLoaded();
		}
	}

	// Token: 0x17000A9D RID: 2717
	// (get) Token: 0x0600573D RID: 22333 RVA: 0x001896EC File Offset: 0x001878EC
	public bool EnterDirectlyShop
	{
		get
		{
			bool flag = !this.firstTimeShop;
			this.firstTimeShop = true;
			return this.CanBeBought && flag;
		}
	}

	// Token: 0x0600573E RID: 22334 RVA: 0x0018971C File Offset: 0x0018791C
	public void CheckIfActive()
	{
		this.IsActive = (this.GetRemainingTime() > 0);
		if (!this.IsActive && UserState.Instance.OfferPayed)
		{
			UserState.Instance.OfferPayedTS = 0;
		}
	}

	// Token: 0x0600573F RID: 22335 RVA: 0x00189760 File Offset: 0x00187960
	public int GetRemainingTime()
	{
		int num = UserState.Instance.StartOfferTS + this.Offer.OfferDuration - TimeEx.GetTimeStamp();
		if (num <= 0)
		{
			this.IsActive = false;
		}
		return num;
	}

	// Token: 0x06005740 RID: 22336 RVA: 0x0018979C File Offset: 0x0018799C
	public void BuyOffer()
	{
		if (this.CanBeBought)
		{
			InAppPurchaseHelper.OnPurchaseProductButtonClicked(this.Offer.OfferID);
		}
	}

	// Token: 0x06005741 RID: 22337 RVA: 0x001897BC File Offset: 0x001879BC
	public void OfferBoughtComplete()
	{
		this.IsActive = false;
		UserState.Instance.OfferPayedTS = TimeEx.GetTimeStamp();
		UserState.Instance.SaveState(true);
	}

	// Token: 0x06005742 RID: 22338 RVA: 0x001897E0 File Offset: 0x001879E0
	public bool CheckNeedShowOffer(OfferData.TransactionType type)
	{
		if (GameData.Instance.IsShopOfferActive() || !this.Offer.JSONActivated || UserState.Instance.OfferPayed || !InAppPurchaseHelper.IAPLoaded())
		{
			this.IsActive = false;
			return false;
		}
		if (!string.IsNullOrEmpty(ServiceLocator.Instance.HttpManager.SPLogin.GenericData.UserImportance) && this.Offer.OnlyForNonPayers)
		{
			return false;
		}
		bool flag = type == OfferData.TransactionType.BOOST_STATS_CLOSE || type == OfferData.TransactionType.EPISODE_BUY_CLOSE;
		this.CheckIfActive();
		if (!this.IsActive)
		{
			bool flag2 = UserState.Instance.MaxLevelCompleted > this.Offer.UnlockNode;
			bool flag3 = ServiceLocator.Instance.HttpManager.SPLogin.Session >= this.Offer.UnlockSession;
			bool flag4 = TimeEx.GetTimeStamp() > UserState.Instance.StartOfferTS + this.Offer.OfferDuration + this.Offer.OfferCooldown;
			if (flag2 && flag3 && flag4)
			{
				this.IsActive = this.Offer.CheckIfCanActivate(type);
				if (this.IsActive)
				{
					this.FirstTimeCheck = true;
					flag = false;
					UserState.Instance.StartOfferTS = TimeEx.GetTimeStamp();
					UserState.Instance.SaveState(true);
				}
			}
		}
		return this.IsActive && !UserState.Instance.OfferPayed && !flag;
	}

	// Token: 0x06005743 RID: 22339 RVA: 0x00189960 File Offset: 0x00187B60
	public string GetOfferTypeImage()
	{
		return GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS, 0);
	}

	// Token: 0x0400478C RID: 18316
	private bool _firstTimeCheck;

	// Token: 0x0400478D RID: 18317
	private bool firstTimeShop;
}
