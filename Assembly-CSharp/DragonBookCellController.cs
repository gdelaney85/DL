using System;
using UnityEngine;

// Token: 0x02000A62 RID: 2658
public class DragonBookCellController : MonoBehaviour
{
	// Token: 0x170008F1 RID: 2289
	// (get) Token: 0x06004E20 RID: 20000 RVA: 0x0015FD30 File Offset: 0x0015DF30
	public UIButton Button
	{
		get
		{
			if (this._button == null)
			{
				this._button = base.GetComponent<UIButton>();
			}
			return this._button;
		}
	}

	// Token: 0x06004E21 RID: 20001 RVA: 0x0015FD58 File Offset: 0x0015DF58
	public void Init(int inde, DragonUserState aDus, int skinsID, DragonBookBottomSelector adbbs)
	{
		if (this.statSprite != null)
		{
			this.statSprite.gameObject.SetActive(false);
		}
		this.dus = aDus;
		this.dbbs = adbbs;
		this.SkinId = skinsID;
		if (aDus != null)
		{
			UnityEngine.Object.Destroy(this.NoDragonObj);
			if (this.badgeExp != null)
			{
				if (!this.inGame && !this.inPopupPlay && !this.inMPTournament && !this.isSkin)
				{
					this.badgeExp.AskBadge(aDus.Id);
				}
				else
				{
					this.badgeExp.gameObject.SetActive(false);
				}
			}
			this.cannotUseBackground.gameObject.SetActive(!UserState.Instance.HasSkinOwned(this.dus.DragonDataRef, skinsID));
			Transform child = this.upgradeButton.transform.GetChild(0);
			child.GetComponent<UILabel>().SetKey("UpgradeDragon", false);
		}
		else
		{
			UnityEngine.Object.Destroy(this.DragonObj);
		}
		base.gameObject.GetComponent<UIButton>().ApplyAllChildren = true;
		if (aDus != null)
		{
			this.levelLabel.SetText(aDus.Level.ToString(), false);
			this.nameLabel.SetKey(aDus.DragonDataRef.Name, false);
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				this.selectDragonSprite.SetActive(false);
			}
			else if (this.isSkin)
			{
				this.selectDragonSprite.SetActive(skinsID == aDus.SelectedSkin && (this.inPopupPlay || this.inGame || this.isSkin));
			}
			else
			{
				this.selectDragonSprite.SetActive(aDus.Id == UserState.Instance.CurrentDragonID && (this.inPopupPlay || this.inGame || this.isSkin));
			}
			this.ReloadDragon(skinsID);
		}
	}

	// Token: 0x06004E22 RID: 20002 RVA: 0x0015FF70 File Offset: 0x0015E170
	public void InitBooster(int inde, ItemData itemData, DragonBookBottomSelector adbbs)
	{
		this.dbbs = adbbs;
		this._itemData = itemData;
		this.isBooster = true;
		UnityEngine.Object.Destroy(this.NoDragonObj);
		this.loadingSprite.SetActive(false);
		this._dragon3D = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(this._itemData.PrefabName, ResourcesFolderPathHelper.BOOSTERS))) as GameObject);
		this._dragon3D.transform.parent = this.containerDragon.transform;
		this._dragon3D.transform.localPosition = Vector3.up * 123f;
		this._dragon3D.transform.localScale = Vector3.one * 110f;
		this._dragon3D.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
		this._dragon3D.transform.ChangeLayerAndChildrens(DLUIController.GUILayer3);
		InitializeBooster component = this._dragon3D.GetComponent<InitializeBooster>();
		component.SetUse(InitializeBooster.BoosterUse.GUI, null);
		if (UserState.Instance.GetAmountItem(this._itemData.Id) <= 0)
		{
			this.upgradeButton.SetActive(false);
			this.cannotUseBackground.gameObject.SetActive(true);
			this.grassFront.gameObject.SetActive(false);
			this.grassBack.gameObject.SetActive(false);
		}
		else
		{
			this.upgradeButton.SetActive(true);
			this.cannotUseBackground.gameObject.SetActive(false);
			this.grassFront.gameObject.SetActive(true);
			this.grassBack.gameObject.SetActive(true);
		}
		this.levelLabel.SetText("x" + UserState.Instance.GetAmountItem(this._itemData.Id), false);
		this.nameLabel.SetKey(this._itemData.Name, false);
		this.selectDragonSprite.SetActive(false);
	}

	// Token: 0x06004E23 RID: 20003 RVA: 0x0016016C File Offset: 0x0015E36C
	public void InitInGame(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs)
	{
		this.inGame = true;
		this.Init(inde, aDus, aDus.SelectedSkin, adbbs);
		Transform child = this.upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change", false);
		this.skillFront.gameObject.SetActive(true);
		this.textureSkill.mainTexture = (Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(aDus.Id).IconName) as Texture);
	}

	// Token: 0x06004E24 RID: 20004 RVA: 0x001601F8 File Offset: 0x0015E3F8
	public void InitInGameBooster(int inde, ItemData itemData, DragonBookBottomSelector adbbs)
	{
		this.inGame = true;
		this.InitBooster(inde, itemData, adbbs);
		Transform child = this.upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("Use", false);
	}

	// Token: 0x06004E25 RID: 20005 RVA: 0x00160238 File Offset: 0x0015E438
	public void InitInPopupPlay(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs, DragonRequirements req)
	{
		this.inPopupPlay = true;
		this.Init(inde, aDus, aDus.SelectedSkin, adbbs);
		if (req.IsStatRequirement())
		{
			this.statSprite.gameObject.SetActive(true);
			this.statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(req, aDus, true);
			this.statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
			this.statSprite.width = this.statSprite.atlas.GetSprite(this.statSprite.spriteName).width * this.statSprite.height / this.statSprite.atlas.GetSprite(this.statSprite.spriteName).height;
			switch (req.StatRequirement)
			{
			case DragonRequirements.Requirement.LIFE:
				this.amountStat.SetText(aDus.MaxHealth().ToString(), false);
				break;
			case DragonRequirements.Requirement.ATTACK_DMG:
				this.amountStat.SetText(aDus.AttackDamage().ToString(), false);
				break;
			}
		}
		Transform child = this.upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change", false);
	}

	// Token: 0x06004E26 RID: 20006 RVA: 0x00160378 File Offset: 0x0015E578
	public void InitInTournamentController(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs)
	{
		this.inMPTournament = true;
		this.Init(inde, aDus, aDus.SelectedSkin, adbbs);
		Transform child = this.upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change", false);
	}

	// Token: 0x06004E27 RID: 20007 RVA: 0x001603C0 File Offset: 0x0015E5C0
	public void InitInSkinSelector(int inde, DragonUserState aDus, int skinId, DragonBookBottomSelector adbbs)
	{
		this.isSkin = true;
		this.Init(inde, aDus, skinId, adbbs);
		Transform child = this.upgradeButton.transform.GetChild(0);
		if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(this.dus.Id), this.SkinId))
		{
			child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change", false);
		}
		else
		{
			child.GetComponent<UILabel>().SetKey("UnlockFirstInShop", false);
		}
		this.nameLabel.SetKey(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(aDus.Id, skinId).Name, false);
	}

	// Token: 0x06004E28 RID: 20008 RVA: 0x00160464 File Offset: 0x0015E664
	public void ReloadDragon(int skinID = 0)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(this.dus.Id);
		this.containerDragon.transform.localScale = Vector3.one;
		foreach (object obj in this.containerDragon.transform)
		{
			Transform transform = (Transform)obj;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		this.containerDragon.transform.localRotation = Quaternion.identity;
		this.InitLoading();
		this._dragon3D = (UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject);
		this._dragon3D.transform.parent = this.containerDragon.transform;
		this._dragon3D.transform.localPosition = Vector3.zero;
		this._dragon3D.transform.localScale = Vector3.one * 105f;
		this._dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		this._dragon3D.transform.ChangeLayerAndChildrens((!this.inGame) ? LayerMask.NameToLayer("GUILevel8") : LayerMask.NameToLayer("GUILevel3"));
		SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonById.Id, skinID, 1);
		}
		this.SetupLoadingDragon();
	}

	// Token: 0x06004E29 RID: 20009 RVA: 0x0016061C File Offset: 0x0015E81C
	private void InitLoading()
	{
		this._isPrefabLoaded = false;
		this._isSkinLoaded = false;
		this.loadingSprite.SetActive(true);
	}

	// Token: 0x06004E2A RID: 20010 RVA: 0x00160638 File Offset: 0x0015E838
	private void SetupLoadingDragon()
	{
		if (this._dragon3D != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._dragon3D.transform);
			if (componentInChildrenRecursive != null)
			{
				if (componentInChildrenRecursive.IsAssetReadyAndCached)
				{
					this.PrefabLoaded();
				}
				else
				{
					componentInChildrenRecursive.AssetDependentEvent += this.PrefabLoaded;
				}
			}
			SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				if (component.IsAssetLoaded)
				{
					this.SkinLoaded();
				}
				else
				{
					component.AssetLoadedEvent += this.SkinLoaded;
				}
			}
		}
	}

	// Token: 0x06004E2B RID: 20011 RVA: 0x001606E4 File Offset: 0x0015E8E4
	private void PrefabLoaded()
	{
		this._isPrefabLoaded = true;
		Animator componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<Animator>(this._dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			componentInChildrenRecursive.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
		this.EvaluateLoading();
	}

	// Token: 0x06004E2C RID: 20012 RVA: 0x00160724 File Offset: 0x0015E924
	private void SkinLoaded()
	{
		this._isSkinLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x06004E2D RID: 20013 RVA: 0x00160734 File Offset: 0x0015E934
	private void EvaluateLoading()
	{
		if (this._isPrefabLoaded && this._isSkinLoaded)
		{
			this.loadingSprite.SetActive(false);
		}
	}

	// Token: 0x06004E2E RID: 20014 RVA: 0x00160764 File Offset: 0x0015E964
	public void SelectDragon()
	{
		if ((TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && !this.dbbs.CanPress) || !this._isPrefabLoaded)
		{
			return;
		}
		if (!(this.NoDragonObj != null))
		{
			this.UpgradeDragon();
			return;
		}
		if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			return;
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
		this.OpenShop(SHOP_KIND.DRAGONS);
	}

	// Token: 0x06004E2F RID: 20015 RVA: 0x001607E8 File Offset: 0x0015E9E8
	public void UnselectDragon()
	{
		this.selectDragonSprite.SetActive(false);
	}

	// Token: 0x06004E30 RID: 20016 RVA: 0x001607F8 File Offset: 0x0015E9F8
	private void SelectSkin()
	{
		this.dbbs.deactivateCallback = delegate()
		{
			UserState.Instance.SelectSkin(GameData.Instance.GetDragonById(this.dus.Id), this.SkinId, true);
			if (NodemapScenesController.Instance.DragonUpgradeIsValid && NodemapScenesController.Instance.DragonUpgradeScreenUI.gameObject.activeInHierarchy)
			{
				NodemapScenesController.Instance.DragonUpgradeScreenUI.ChangeSkin();
			}
		};
		this.dbbs.Close();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
	}

	// Token: 0x06004E31 RID: 20017 RVA: 0x0016083C File Offset: 0x0015EA3C
	public void UpgradeDragon()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
		if (this.isSkin)
		{
			if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(this.dus.Id), this.SkinId))
			{
				this.SelectSkin();
			}
			else
			{
				this.OpenShop(SHOP_KIND.DRAGON_SKINS);
			}
		}
		else if (this.inMPTournament)
		{
			UserState.Instance.ChangeDragon(this.dus.Id, true);
			this.dbbs.Close();
			NodemapScenesController.Instance.MultiPlayerRankingUI.ReloadData();
		}
		else if (this.inPopupPlay)
		{
			UserState.Instance.ChangeDragon(this.dus.Id, true);
			this.dbbs.Close();
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			}
			UnityEngine.Object.FindObjectOfType<PopUpEffectPlay>().ReloadInfo(UserState.Instance.CurrentDragonID);
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPlay, true);
		}
		else if (!this.inGame)
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			SharedDataDragon.Instance.dragonToUpgrade = this.dus.Id;
			this.dbbs.deactivateCallback = delegate()
			{
				NodemapScenesController.Instance.OpenUpgradeDragon();
			};
			this.dbbs.Close();
		}
		else if (this.isBooster)
		{
			TutorialManager.Instance.CheckSkipTutorial(TutorialManager.Tutorials.BOOSTER_STORAGE);
			GameController.instance.PlayerUsedItem(this._itemData);
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			this.dbbs.deactivateCallback = delegate()
			{
				GUIMain.Instance.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
			};
			this.dbbs.Close();
		}
		else if (UserState.Instance.CurrentDragonID != this.dus.Id)
		{
			UserState.Instance.ChangeDragon(this.dus.Id, false);
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			changeDragonEffect.IdNewDragon = this.dus.Id;
			GUIMain.Instance.PauseGameWithPopup(false, false, POPUP_TYPE.BASE);
			this.dbbs.Close();
			GUIMain.Instance.UpdateDragon(this.dus.Id);
			GameController.instance.UseDragon(this.dus.Id);
		}
		else if (UserState.Instance.CurrentDragonID == this.dus.Id)
		{
			this.dbbs.deactivateCallback = delegate()
			{
				GUIMain.Instance.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
			};
			this.dbbs.Close();
		}
	}

	// Token: 0x06004E32 RID: 20018 RVA: 0x00160B3C File Offset: 0x0015ED3C
	public void OpenShop(SHOP_KIND typeShop)
	{
		this.dbbs.deactivateCallback = delegate()
		{
			if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
			{
				TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
				SharedDataDragon.Instance.ShopType = typeShop;
				NodemapScenesController.Instance.OpenShop();
			}
		};
		this.dbbs.Close();
	}

	// Token: 0x04003D73 RID: 15731
	private const float kScaleDragon = 105f;

	// Token: 0x04003D74 RID: 15732
	public GameObject DragonObj;

	// Token: 0x04003D75 RID: 15733
	public GameObject NoDragonObj;

	// Token: 0x04003D76 RID: 15734
	public GameObject upgradeButton;

	// Token: 0x04003D77 RID: 15735
	public GameObject loadingSprite;

	// Token: 0x04003D78 RID: 15736
	public UILabel levelLabel;

	// Token: 0x04003D79 RID: 15737
	public UILabel nameLabel;

	// Token: 0x04003D7A RID: 15738
	public GameObject containerDragon;

	// Token: 0x04003D7B RID: 15739
	public GameObject selectDragonSprite;

	// Token: 0x04003D7C RID: 15740
	public BadgePotionExpController badgeExp;

	// Token: 0x04003D7D RID: 15741
	public UISprite cannotUseBackground;

	// Token: 0x04003D7E RID: 15742
	public UISprite grassBack;

	// Token: 0x04003D7F RID: 15743
	public UISprite grassFront;

	// Token: 0x04003D80 RID: 15744
	public UISprite skillFront;

	// Token: 0x04003D81 RID: 15745
	public UITexture textureSkill;

	// Token: 0x04003D82 RID: 15746
	private UIButton _button;

	// Token: 0x04003D83 RID: 15747
	private DragonUserState dus;

	// Token: 0x04003D84 RID: 15748
	private ItemData _itemData;

	// Token: 0x04003D85 RID: 15749
	private DragonBookBottomSelector dbbs;

	// Token: 0x04003D86 RID: 15750
	private int SkinId;

	// Token: 0x04003D87 RID: 15751
	private GameObject _dragon3D;

	// Token: 0x04003D88 RID: 15752
	private bool _isPrefabLoaded;

	// Token: 0x04003D89 RID: 15753
	private bool _isSkinLoaded;

	// Token: 0x04003D8A RID: 15754
	private bool inGame;

	// Token: 0x04003D8B RID: 15755
	private bool inPopupPlay;

	// Token: 0x04003D8C RID: 15756
	private bool isBooster;

	// Token: 0x04003D8D RID: 15757
	private bool isSkin;

	// Token: 0x04003D8E RID: 15758
	private bool inMPTournament;

	// Token: 0x04003D8F RID: 15759
	public UISprite statSprite;

	// Token: 0x04003D90 RID: 15760
	public UILabel amountStat;
}
