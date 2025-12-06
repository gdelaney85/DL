using System;

// Token: 0x02000B4F RID: 2895
public class OfferData
{
	// Token: 0x06005703 RID: 22275 RVA: 0x0018930C File Offset: 0x0018750C
	public OfferData(bool jsonActivated, bool offerShop, bool offerLobby, bool activeRevive, bool activeEvolve, bool activeEvolveClose, bool activeBoostStats, bool activeBoostStatsClose, bool activeBuyLives, bool activeBuyEnergy, bool activeBuyItems, bool activeBuyDragon, bool activeBuySkin, bool activeBuyEpisode, bool activeBuyEpisodeClose, bool onlyPayers, int idPackOffered, int discountNumber, int offerDuration, int offerCooldown, int unlockNode, int unlockSession, string offerID, string offerImageName)
	{
		this.JSONActivated = jsonActivated;
		this.ShowOfferShop = offerShop;
		this.ShowOfferLobby = offerLobby;
		this.ActiveRevive = activeRevive;
		this.ActiveEvolve = activeEvolve;
		this.ActiveEvolveClose = activeEvolveClose;
		this.ActiveBoostStats = activeBoostStats;
		this.ActiveBoostStatsClose = activeBoostStatsClose;
		this.ActiveBuyLivesPopup = activeBuyLives;
		this.ActiveBuyItems = activeBuyItems;
		this.ActiveBuyDragon = activeBuyDragon;
		this.ActiveBuySkin = activeBuySkin;
		this.ActiveBuyEpisode = activeBuyEpisode;
		this.ActiveBuyEpisodeClose = activeBuyEpisodeClose;
		this.OnlyForNonPayers = onlyPayers;
		this.IDPackOffered = idPackOffered;
		this.DiscountNumber = discountNumber;
		this.OfferDuration = offerDuration;
		this.OfferCooldown = offerCooldown;
		this.UnlockNode = unlockNode;
		this.UnlockSession = unlockSession;
		this.OfferID = offerID;
		this.OfferImageName = offerImageName;
	}

	// Token: 0x17000A81 RID: 2689
	// (get) Token: 0x06005705 RID: 22277 RVA: 0x001893E0 File Offset: 0x001875E0
	// (set) Token: 0x06005704 RID: 22276 RVA: 0x001893D4 File Offset: 0x001875D4
	public bool JSONActivated { get; private set; }

	// Token: 0x17000A82 RID: 2690
	// (get) Token: 0x06005707 RID: 22279 RVA: 0x001893F4 File Offset: 0x001875F4
	// (set) Token: 0x06005706 RID: 22278 RVA: 0x001893E8 File Offset: 0x001875E8
	public bool ShowOfferShop { get; private set; }

	// Token: 0x17000A83 RID: 2691
	// (get) Token: 0x06005709 RID: 22281 RVA: 0x00189408 File Offset: 0x00187608
	// (set) Token: 0x06005708 RID: 22280 RVA: 0x001893FC File Offset: 0x001875FC
	public bool ShowOfferLobby { get; private set; }

	// Token: 0x17000A84 RID: 2692
	// (get) Token: 0x0600570B RID: 22283 RVA: 0x0018941C File Offset: 0x0018761C
	// (set) Token: 0x0600570A RID: 22282 RVA: 0x00189410 File Offset: 0x00187610
	public bool ActiveRevive { get; private set; }

	// Token: 0x17000A85 RID: 2693
	// (get) Token: 0x0600570D RID: 22285 RVA: 0x00189430 File Offset: 0x00187630
	// (set) Token: 0x0600570C RID: 22284 RVA: 0x00189424 File Offset: 0x00187624
	public bool ActiveEvolve { get; private set; }

	// Token: 0x17000A86 RID: 2694
	// (get) Token: 0x0600570F RID: 22287 RVA: 0x00189444 File Offset: 0x00187644
	// (set) Token: 0x0600570E RID: 22286 RVA: 0x00189438 File Offset: 0x00187638
	public bool ActiveEvolveClose { get; private set; }

	// Token: 0x17000A87 RID: 2695
	// (get) Token: 0x06005711 RID: 22289 RVA: 0x00189458 File Offset: 0x00187658
	// (set) Token: 0x06005710 RID: 22288 RVA: 0x0018944C File Offset: 0x0018764C
	public bool ActiveBoostStats { get; private set; }

	// Token: 0x17000A88 RID: 2696
	// (get) Token: 0x06005713 RID: 22291 RVA: 0x0018946C File Offset: 0x0018766C
	// (set) Token: 0x06005712 RID: 22290 RVA: 0x00189460 File Offset: 0x00187660
	public bool ActiveBoostStatsClose { get; private set; }

	// Token: 0x17000A89 RID: 2697
	// (get) Token: 0x06005715 RID: 22293 RVA: 0x00189480 File Offset: 0x00187680
	// (set) Token: 0x06005714 RID: 22292 RVA: 0x00189474 File Offset: 0x00187674
	public bool ActiveBuyLivesPopup { get; private set; }

	// Token: 0x17000A8A RID: 2698
	// (get) Token: 0x06005717 RID: 22295 RVA: 0x00189494 File Offset: 0x00187694
	// (set) Token: 0x06005716 RID: 22294 RVA: 0x00189488 File Offset: 0x00187688
	public bool ActiveBuyEnergyPopup { get; private set; }

	// Token: 0x17000A8B RID: 2699
	// (get) Token: 0x06005719 RID: 22297 RVA: 0x001894A8 File Offset: 0x001876A8
	// (set) Token: 0x06005718 RID: 22296 RVA: 0x0018949C File Offset: 0x0018769C
	public bool ActiveBuyItems { get; private set; }

	// Token: 0x17000A8C RID: 2700
	// (get) Token: 0x0600571B RID: 22299 RVA: 0x001894BC File Offset: 0x001876BC
	// (set) Token: 0x0600571A RID: 22298 RVA: 0x001894B0 File Offset: 0x001876B0
	public bool ActiveBuyDragon { get; private set; }

	// Token: 0x17000A8D RID: 2701
	// (get) Token: 0x0600571D RID: 22301 RVA: 0x001894D0 File Offset: 0x001876D0
	// (set) Token: 0x0600571C RID: 22300 RVA: 0x001894C4 File Offset: 0x001876C4
	public bool ActiveBuySkin { get; private set; }

	// Token: 0x17000A8E RID: 2702
	// (get) Token: 0x0600571F RID: 22303 RVA: 0x001894E4 File Offset: 0x001876E4
	// (set) Token: 0x0600571E RID: 22302 RVA: 0x001894D8 File Offset: 0x001876D8
	public bool ActiveBuyEpisode { get; private set; }

	// Token: 0x17000A8F RID: 2703
	// (get) Token: 0x06005721 RID: 22305 RVA: 0x001894F8 File Offset: 0x001876F8
	// (set) Token: 0x06005720 RID: 22304 RVA: 0x001894EC File Offset: 0x001876EC
	public bool ActiveBuyEpisodeClose { get; private set; }

	// Token: 0x17000A90 RID: 2704
	// (get) Token: 0x06005723 RID: 22307 RVA: 0x0018950C File Offset: 0x0018770C
	// (set) Token: 0x06005722 RID: 22306 RVA: 0x00189500 File Offset: 0x00187700
	public bool OnlyForNonPayers { get; private set; }

	// Token: 0x17000A91 RID: 2705
	// (get) Token: 0x06005725 RID: 22309 RVA: 0x00189520 File Offset: 0x00187720
	// (set) Token: 0x06005724 RID: 22308 RVA: 0x00189514 File Offset: 0x00187714
	public int IDPackOffered { get; private set; }

	// Token: 0x17000A92 RID: 2706
	// (get) Token: 0x06005727 RID: 22311 RVA: 0x00189534 File Offset: 0x00187734
	// (set) Token: 0x06005726 RID: 22310 RVA: 0x00189528 File Offset: 0x00187728
	public int DiscountNumber { get; private set; }

	// Token: 0x17000A93 RID: 2707
	// (get) Token: 0x06005729 RID: 22313 RVA: 0x00189548 File Offset: 0x00187748
	// (set) Token: 0x06005728 RID: 22312 RVA: 0x0018953C File Offset: 0x0018773C
	public int OfferDuration { get; private set; }

	// Token: 0x17000A94 RID: 2708
	// (get) Token: 0x0600572B RID: 22315 RVA: 0x0018955C File Offset: 0x0018775C
	// (set) Token: 0x0600572A RID: 22314 RVA: 0x00189550 File Offset: 0x00187750
	public int OfferCooldown { get; private set; }

	// Token: 0x17000A95 RID: 2709
	// (get) Token: 0x0600572D RID: 22317 RVA: 0x00189570 File Offset: 0x00187770
	// (set) Token: 0x0600572C RID: 22316 RVA: 0x00189564 File Offset: 0x00187764
	public int UnlockNode { get; private set; }

	// Token: 0x17000A96 RID: 2710
	// (get) Token: 0x0600572F RID: 22319 RVA: 0x00189584 File Offset: 0x00187784
	// (set) Token: 0x0600572E RID: 22318 RVA: 0x00189578 File Offset: 0x00187778
	public int UnlockSession { get; private set; }

	// Token: 0x17000A97 RID: 2711
	// (get) Token: 0x06005731 RID: 22321 RVA: 0x00189598 File Offset: 0x00187798
	// (set) Token: 0x06005730 RID: 22320 RVA: 0x0018958C File Offset: 0x0018778C
	public string OfferID { get; private set; }

	// Token: 0x17000A98 RID: 2712
	// (get) Token: 0x06005733 RID: 22323 RVA: 0x001895AC File Offset: 0x001877AC
	// (set) Token: 0x06005732 RID: 22322 RVA: 0x001895A0 File Offset: 0x001877A0
	public string OfferImageName { get; private set; }

	// Token: 0x06005734 RID: 22324 RVA: 0x001895B4 File Offset: 0x001877B4
	public bool CheckIfCanActivate(OfferData.TransactionType type)
	{
		switch (type)
		{
		case OfferData.TransactionType.REVIVE:
			return this.ActiveRevive;
		case OfferData.TransactionType.BOOST_STATS:
			return this.ActiveBoostStats;
		case OfferData.TransactionType.BOOST_STATS_CLOSE:
			return this.ActiveBoostStatsClose;
		case OfferData.TransactionType.LIVES_POPUP:
			return this.ActiveBuyLivesPopup;
		case OfferData.TransactionType.ENERGY_POPUP:
			return this.ActiveBuyEnergyPopup;
		case OfferData.TransactionType.ITEMS:
			return this.ActiveBuyItems;
		case OfferData.TransactionType.DRAGON:
			return this.ActiveBuyDragon;
		case OfferData.TransactionType.SKIN:
			return this.ActiveBuySkin;
		case OfferData.TransactionType.EPISODE_BUY:
			return this.ActiveBuyEpisode;
		case OfferData.TransactionType.EPISODE_BUY_CLOSE:
			return this.ActiveBuyEpisodeClose;
		case OfferData.TransactionType.EVOLVE_SPEED_UP:
			return this.ActiveEvolve;
		}
		return false;
	}

	// Token: 0x02000B50 RID: 2896
	public enum TransactionType
	{
		// Token: 0x0400477B RID: 18299
		REVIVE,
		// Token: 0x0400477C RID: 18300
		EVOLVE,
		// Token: 0x0400477D RID: 18301
		EVOLVE_CLOSE,
		// Token: 0x0400477E RID: 18302
		BOOST_STATS,
		// Token: 0x0400477F RID: 18303
		BOOST_STATS_CLOSE,
		// Token: 0x04004780 RID: 18304
		LIVES_POPUP,
		// Token: 0x04004781 RID: 18305
		ENERGY_POPUP,
		// Token: 0x04004782 RID: 18306
		ITEMS,
		// Token: 0x04004783 RID: 18307
		DRAGON,
		// Token: 0x04004784 RID: 18308
		SKIN,
		// Token: 0x04004785 RID: 18309
		EPISODE_BUY,
		// Token: 0x04004786 RID: 18310
		EPISODE_BUY_CLOSE,
		// Token: 0x04004787 RID: 18311
		LEVEL_UP,
		// Token: 0x04004788 RID: 18312
		IAP_GEMS,
		// Token: 0x04004789 RID: 18313
		IAP_GOLD,
		// Token: 0x0400478A RID: 18314
		EVOLVE_SPEED_UP,
		// Token: 0x0400478B RID: 18315
		OTHER
	}
}
