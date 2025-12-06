using System;
using UnityEngine;

// Token: 0x02000A08 RID: 2568
public class SharedDataDragon
{
	// Token: 0x170008D5 RID: 2261
	// (get) Token: 0x06004C3F RID: 19519 RVA: 0x00156B38 File Offset: 0x00154D38
	// (set) Token: 0x06004C40 RID: 19520 RVA: 0x00156B40 File Offset: 0x00154D40
	public int GemsUsedInReviveFastTrack { get; set; }

	// Token: 0x170008D6 RID: 2262
	// (get) Token: 0x06004C41 RID: 19521 RVA: 0x00156B4C File Offset: 0x00154D4C
	public static SharedDataDragon Instance
	{
		get
		{
			if (SharedDataDragon._sharedData == null)
			{
				SharedDataDragon._sharedData = new SharedDataDragon();
			}
			return SharedDataDragon._sharedData;
		}
	}

	// Token: 0x170008D7 RID: 2263
	// (get) Token: 0x06004C42 RID: 19522 RVA: 0x00156B68 File Offset: 0x00154D68
	// (set) Token: 0x06004C43 RID: 19523 RVA: 0x00156B70 File Offset: 0x00154D70
	public int IdLevelBonusUnlocked
	{
		get
		{
			return this._idLevelBonusUnlocked;
		}
		set
		{
			this._idLevelBonusUnlocked = value;
		}
	}

	// Token: 0x170008D8 RID: 2264
	// (get) Token: 0x06004C45 RID: 19525 RVA: 0x00156B88 File Offset: 0x00154D88
	// (set) Token: 0x06004C44 RID: 19524 RVA: 0x00156B7C File Offset: 0x00154D7C
	public int NumTapsUpgrade
	{
		get
		{
			return this._upgradeTaps;
		}
		set
		{
			this._upgradeTaps = value;
		}
	}

	// Token: 0x170008D9 RID: 2265
	// (get) Token: 0x06004C47 RID: 19527 RVA: 0x00156B9C File Offset: 0x00154D9C
	// (set) Token: 0x06004C46 RID: 19526 RVA: 0x00156B90 File Offset: 0x00154D90
	public int IdRecommendedItem
	{
		get
		{
			return this._idRecommendedItem;
		}
		set
		{
			this._idRecommendedItem = value;
		}
	}

	// Token: 0x170008DA RID: 2266
	// (get) Token: 0x06004C49 RID: 19529 RVA: 0x00156BB0 File Offset: 0x00154DB0
	// (set) Token: 0x06004C48 RID: 19528 RVA: 0x00156BA4 File Offset: 0x00154DA4
	public bool IsNotEnoughCoinsAfterTutorial
	{
		get
		{
			return this._isNotEnoughCoinsAfterTutorial;
		}
		set
		{
			this._isNotEnoughCoinsAfterTutorial = value;
		}
	}

	// Token: 0x170008DB RID: 2267
	// (get) Token: 0x06004C4B RID: 19531 RVA: 0x00156BC4 File Offset: 0x00154DC4
	// (set) Token: 0x06004C4A RID: 19530 RVA: 0x00156BB8 File Offset: 0x00154DB8
	public bool EnableTutorialBooster
	{
		get
		{
			return this._enabledTutorialBoosters;
		}
		set
		{
			this._enabledTutorialBoosters = value;
		}
	}

	// Token: 0x170008DC RID: 2268
	// (get) Token: 0x06004C4D RID: 19533 RVA: 0x00156BD8 File Offset: 0x00154DD8
	// (set) Token: 0x06004C4C RID: 19532 RVA: 0x00156BCC File Offset: 0x00154DCC
	public bool EnableTutorialChest
	{
		get
		{
			return this._enabledTutorialChest;
		}
		set
		{
			this._enabledTutorialChest = value;
		}
	}

	// Token: 0x170008DD RID: 2269
	// (get) Token: 0x06004C4F RID: 19535 RVA: 0x00156BEC File Offset: 0x00154DEC
	// (set) Token: 0x06004C4E RID: 19534 RVA: 0x00156BE0 File Offset: 0x00154DE0
	public bool UsedTutorialBooster
	{
		get
		{
			return this._usedTutorialBoosters;
		}
		set
		{
			this._usedTutorialBoosters = value;
		}
	}

	// Token: 0x170008DE RID: 2270
	// (get) Token: 0x06004C51 RID: 19537 RVA: 0x00156C00 File Offset: 0x00154E00
	// (set) Token: 0x06004C50 RID: 19536 RVA: 0x00156BF4 File Offset: 0x00154DF4
	public bool UsedTutorialChest
	{
		get
		{
			return this._usedTutorialChest;
		}
		set
		{
			this._usedTutorialChest = value;
		}
	}

	// Token: 0x170008DF RID: 2271
	// (get) Token: 0x06004C52 RID: 19538 RVA: 0x00156C08 File Offset: 0x00154E08
	// (set) Token: 0x06004C53 RID: 19539 RVA: 0x00156C10 File Offset: 0x00154E10
	public NodeMapGUIController nodeMapGUI
	{
		get
		{
			return this._nMG;
		}
		set
		{
			this._nMG = value;
		}
	}

	// Token: 0x170008E0 RID: 2272
	// (get) Token: 0x06004C54 RID: 19540 RVA: 0x00156C1C File Offset: 0x00154E1C
	// (set) Token: 0x06004C55 RID: 19541 RVA: 0x00156C24 File Offset: 0x00154E24
	public NodeMapController nodeMapController
	{
		get
		{
			return this._nMC;
		}
		set
		{
			this._nMC = value;
		}
	}

	// Token: 0x170008E1 RID: 2273
	// (get) Token: 0x06004C56 RID: 19542 RVA: 0x00156C30 File Offset: 0x00154E30
	// (set) Token: 0x06004C57 RID: 19543 RVA: 0x00156C38 File Offset: 0x00154E38
	public AdminController adminController
	{
		get
		{
			return this._ad;
		}
		set
		{
			this._ad = value;
		}
	}

	// Token: 0x170008E2 RID: 2274
	// (get) Token: 0x06004C58 RID: 19544 RVA: 0x00156C44 File Offset: 0x00154E44
	// (set) Token: 0x06004C59 RID: 19545 RVA: 0x00156C4C File Offset: 0x00154E4C
	public MainPaneltvOS adminControllertvOS
	{
		get
		{
			return this._mAD;
		}
		set
		{
			this._mAD = value;
		}
	}

	// Token: 0x170008E3 RID: 2275
	// (get) Token: 0x06004C5A RID: 19546 RVA: 0x00156C58 File Offset: 0x00154E58
	// (set) Token: 0x06004C5B RID: 19547 RVA: 0x00156C60 File Offset: 0x00154E60
	public int IdGateUnlocked
	{
		get
		{
			return this._idGateUnlocked;
		}
		set
		{
			this._idGateUnlocked = value;
		}
	}

	// Token: 0x170008E4 RID: 2276
	// (get) Token: 0x06004C5C RID: 19548 RVA: 0x00156C6C File Offset: 0x00154E6C
	// (set) Token: 0x06004C5D RID: 19549 RVA: 0x00156C74 File Offset: 0x00154E74
	public NodeMapPopUpController nodeMapPopUpController
	{
		get
		{
			return this._nMPC;
		}
		set
		{
			this._nMPC = value;
		}
	}

	// Token: 0x170008E5 RID: 2277
	// (get) Token: 0x06004C5E RID: 19550 RVA: 0x00156C80 File Offset: 0x00154E80
	// (set) Token: 0x06004C5F RID: 19551 RVA: 0x00156C88 File Offset: 0x00154E88
	public int DragonUnlocked
	{
		get
		{
			return this._idDragonUnlocked;
		}
		set
		{
			this._idDragonUnlocked = value;
		}
	}

	// Token: 0x170008E6 RID: 2278
	// (get) Token: 0x06004C60 RID: 19552 RVA: 0x00156C94 File Offset: 0x00154E94
	// (set) Token: 0x06004C61 RID: 19553 RVA: 0x00156C9C File Offset: 0x00154E9C
	public bool HasMoveOn
	{
		get
		{
			return this._hasMoveOn;
		}
		set
		{
			this._hasMoveOn = value;
		}
	}

	// Token: 0x170008E7 RID: 2279
	// (get) Token: 0x06004C62 RID: 19554 RVA: 0x00156CA8 File Offset: 0x00154EA8
	// (set) Token: 0x06004C63 RID: 19555 RVA: 0x00156CB0 File Offset: 0x00154EB0
	public SHOP_KIND ShopType
	{
		get
		{
			return this._shopType;
		}
		set
		{
			this._shopType = value;
		}
	}

	// Token: 0x170008E8 RID: 2280
	// (get) Token: 0x06004C64 RID: 19556 RVA: 0x00156CBC File Offset: 0x00154EBC
	// (set) Token: 0x06004C65 RID: 19557 RVA: 0x00156CC4 File Offset: 0x00154EC4
	public bool OpenPopupPlayOnBack
	{
		get
		{
			return this._openPopupPlayOnBack;
		}
		set
		{
			this._openPopupPlayOnBack = value;
		}
	}

	// Token: 0x06004C66 RID: 19558 RVA: 0x00156CD0 File Offset: 0x00154ED0
	public void Reset()
	{
		this._hasMoveOn = false;
		this._idDragonUnlocked = 0;
	}

	// Token: 0x06004C67 RID: 19559 RVA: 0x00156CE0 File Offset: 0x00154EE0
	public void OpenMultiplayerLobby()
	{
		this.openMultiplayerLobby = true;
	}

	// Token: 0x06004C68 RID: 19560 RVA: 0x00156CEC File Offset: 0x00154EEC
	public bool IsMultiplayerLobbyOpen()
	{
		bool result = this.openMultiplayerLobby;
		this.openMultiplayerLobby = false;
		return result;
	}

	// Token: 0x06004C69 RID: 19561 RVA: 0x00156D08 File Offset: 0x00154F08
	public bool CanOpenPopupAfterEvent()
	{
		return this._opePopupAfterEvent;
	}

	// Token: 0x06004C6A RID: 19562 RVA: 0x00156D10 File Offset: 0x00154F10
	public void OpenPopupAfterEvent(bool open)
	{
		this._opePopupAfterEvent = open;
		if (!open)
		{
			this.OpenPriorityPopup(false);
		}
		else if (this.nodeMapPopUpController != null)
		{
			this.nodeMapPopUpController.FirstTimeEnter = false;
		}
	}

	// Token: 0x06004C6B RID: 19563 RVA: 0x00156D54 File Offset: 0x00154F54
	public bool IsOpenedPriorityPopup()
	{
		return this._openedPriorityPopup;
	}

	// Token: 0x06004C6C RID: 19564 RVA: 0x00156D5C File Offset: 0x00154F5C
	public void OpenPriorityPopup(bool open)
	{
		this._openedPriorityPopup = open;
	}

	// Token: 0x06004C6D RID: 19565 RVA: 0x00156D68 File Offset: 0x00154F68
	public bool CanRateApp()
	{
		UserState instance = UserState.Instance;
		GameData instance2 = GameData.Instance;
		string shortVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		double asDouble = instance2.GetGlobalByKey("show_rate_pop_up_cooldown", "0").AsDouble;
		int timeStamp = TimeEx.GetTimeStamp();
		int asInt = instance2.GetGlobalByKey("unlock_rate_pop_up_level", "0").AsInt;
		int asInt2 = instance2.GetGlobalByKey("plays_to_show_rate", "0").AsInt;
		bool flag = shortVersion != instance.LastRatedVersion;
		bool flag2 = shortVersion != instance.LastUnhappyVersion;
		bool flag3 = instance.LastRateTime + asDouble < (double)timeStamp;
		bool flag4 = instance.MaxLevelReached >= asInt;
		bool flag5 = instance.SessionPlaysWon >= asInt2;
		bool flag6 = instance2.GetGlobalSettingsByKeyBool("show_rate_if_evolve_pending", false) || !instance.SomeDragonToEvolve();
		bool flag7 = instance2.GetGlobalSettingsByKeyBool("show_rate_if_buy_episode_pending", false) || !instance.SomeCampaignNeedsUnlock();
		return flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7;
	}

	// Token: 0x06004C6E RID: 19566 RVA: 0x00156E94 File Offset: 0x00155094
	public bool CanRecommendFacebookConnect()
	{
		ServiceLocator instance = ServiceLocator.Instance;
		UserState instance2 = UserState.Instance;
		GameData instance3 = GameData.Instance;
		int timeStamp = TimeEx.GetTimeStamp();
		bool asBool = instance3.GetGlobalByKey("show_facebook_connect_popup", "true").AsBool;
		int asInt = instance3.GetGlobalByKey("show_facebook_connect_popup_cooldown", "7200").AsInt;
		bool flag = !instance.HttpManager.FacebookIsConnected() && !instance2.GivenFacebookGift;
		bool flag2 = instance2.LastTimeRecommendedFacebookConnect + asInt < timeStamp;
		return asBool && flag2 && flag;
	}

	// Token: 0x06004C6F RID: 19567 RVA: 0x00156F28 File Offset: 0x00155128
	public bool CanUpgradeVersion()
	{
		return double.Parse(GlobalAppData.Version) < GameData.Instance.GetGlobalByKey("latest_client_version", "0").AsDouble && UserState.Instance.LastUpgradeTime + GameData.Instance.GetGlobalByKey("show_upgrade_pop_up_cooldown", "0").AsDouble < (double)TimeEx.GetTimeStamp();
	}

	// Token: 0x06004C70 RID: 19568 RVA: 0x00156F8C File Offset: 0x0015518C
	public bool CanShowInboxMessageCenter()
	{
		return GameData.Instance.GetMessageData().TotalMessages() > 0;
	}

	// Token: 0x06004C71 RID: 19569 RVA: 0x00156FA0 File Offset: 0x001551A0
	public void CenterShopOnDragon(int dragonId)
	{
		this.ShopType = SHOP_KIND.DRAGONS;
		this.ShouldOpenShop = true;
		this.ShouldCenterDragon = true;
		this.CenterDragonId = dragonId;
	}

	// Token: 0x06004C72 RID: 19570 RVA: 0x00156FC0 File Offset: 0x001551C0
	public void ProcessCenterShopOnDragon()
	{
		this.ShouldOpenShop = false;
		this.ShouldCenterDragon = false;
		this.CenterDragonId = -1;
	}

	// Token: 0x06004C73 RID: 19571 RVA: 0x00156FD8 File Offset: 0x001551D8
	public void CenterShopOnCrystal(GameResourcesManager.ResourceType crystalResource)
	{
		this.ShopType = SHOP_KIND.CRYSTALS;
		this.ShouldOpenShop = true;
		this.CenterCrystalType = crystalResource;
	}

	// Token: 0x06004C74 RID: 19572 RVA: 0x00156FF0 File Offset: 0x001551F0
	public void ProcessCenterShopOnCrystal()
	{
		this.ShouldOpenShop = false;
	}

	// Token: 0x04003BC4 RID: 15300
	private int _idDragonUnlocked;

	// Token: 0x04003BC5 RID: 15301
	private int _idGateUnlocked;

	// Token: 0x04003BC6 RID: 15302
	private int _idRecommendedItem = -1;

	// Token: 0x04003BC7 RID: 15303
	private bool _hasMoveOn;

	// Token: 0x04003BC8 RID: 15304
	private bool _isNotEnoughCoinsAfterTutorial;

	// Token: 0x04003BC9 RID: 15305
	private bool _enabledTutorialBoosters;

	// Token: 0x04003BCA RID: 15306
	private bool _enabledTutorialChest;

	// Token: 0x04003BCB RID: 15307
	private bool _usedTutorialBoosters;

	// Token: 0x04003BCC RID: 15308
	private bool _usedTutorialChest;

	// Token: 0x04003BCD RID: 15309
	private int _upgradeTaps = 2;

	// Token: 0x04003BCE RID: 15310
	private int _idLevelBonusUnlocked = -1;

	// Token: 0x04003BCF RID: 15311
	private SHOP_KIND _shopType = SHOP_KIND.ITEMS;

	// Token: 0x04003BD0 RID: 15312
	private bool _openPopupPlayOnBack;

	// Token: 0x04003BD1 RID: 15313
	private NodeMapController _nMC;

	// Token: 0x04003BD2 RID: 15314
	private NodeMapGUIController _nMG;

	// Token: 0x04003BD3 RID: 15315
	private NodeMapPopUpController _nMPC;

	// Token: 0x04003BD4 RID: 15316
	private AdminController _ad;

	// Token: 0x04003BD5 RID: 15317
	private MainPaneltvOS _mAD;

	// Token: 0x04003BD6 RID: 15318
	public int dragonToUpgrade;

	// Token: 0x04003BD7 RID: 15319
	[HideInInspector]
	public ChestOpenStorage Chest;

	// Token: 0x04003BD8 RID: 15320
	[HideInInspector]
	private bool openMultiplayerLobby;

	// Token: 0x04003BD9 RID: 15321
	[HideInInspector]
	private bool _opePopupAfterEvent = true;

	// Token: 0x04003BDA RID: 15322
	[HideInInspector]
	private bool _openedPriorityPopup;

	// Token: 0x04003BDB RID: 15323
	[HideInInspector]
	public bool ShowItemsInSpecificLevel = true;

	// Token: 0x04003BDC RID: 15324
	[HideInInspector]
	public bool ShouldOpenDragonUpgradeFromInGame;

	// Token: 0x04003BDD RID: 15325
	[HideInInspector]
	public bool GoToCampaignData = true;

	// Token: 0x04003BDE RID: 15326
	[HideInInspector]
	public bool CanOpenPopUpPause = true;

	// Token: 0x04003BDF RID: 15327
	private static SharedDataDragon _sharedData;

	// Token: 0x04003BE0 RID: 15328
	public bool ShouldOpenShop;

	// Token: 0x04003BE1 RID: 15329
	public bool ShouldCenterDragon;

	// Token: 0x04003BE2 RID: 15330
	public int CenterDragonId = -1;

	// Token: 0x04003BE3 RID: 15331
	public GameResourcesManager.ResourceType CenterCrystalType = GameResourcesManager.ResourceType.NONE;
}
