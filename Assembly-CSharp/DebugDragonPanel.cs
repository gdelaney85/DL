using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200093D RID: 2365
public class DebugDragonPanel : IDebugPanel
{
	// Token: 0x06004430 RID: 17456 RVA: 0x00129F68 File Offset: 0x00128168
	public DebugDragonPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004431 RID: 17457 RVA: 0x00129F74 File Offset: 0x00128174
	public override void Start()
	{
	}

	// Token: 0x06004432 RID: 17458 RVA: 0x00129F78 File Offset: 0x00128178
	public override void OnDestroy()
	{
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x00129F7C File Offset: 0x0012817C
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Upgrade dragons 2 levels", Color.white, new IDebugPanel.Function(this.UpdateDragon), 2));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Upgrade dragons 5 levels", Color.white, new IDebugPanel.Function(this.UpdateDragon), 5));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Upgrade dragons 10 levels", Color.white, new IDebugPanel.Function(this.UpdateDragon), 10));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clear Dragons", Color.white, new IDebugPanel.Function(this.ClearDragons), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clear Dragons Skins", Color.white, new IDebugPanel.Function(this.ClearDragonsSkins), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Buy All Dragons", Color.white, new IDebugPanel.Function(this.BuyDragons), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Unlock All Dragons", Color.white, new IDebugPanel.Function(this.UnlockDragons), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Level down (1) owned dragons", Color.white, new IDebugPanel.Function(this.LevelDownAllDragons), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Level up (MAX) owned dragons", Color.white, new IDebugPanel.Function(this.LevelUpAllDragons), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Clean cap", Color.white, new IDebugPanel.Function(this.CleanCap), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Fire Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonFire), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Earth Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonEarth), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Fire Earth Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonFireEarth), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Metal Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonMetal), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Plant Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonPlant), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Pharaoh Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonPharaoh), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Blizzard Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonBlizzard), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Pirate Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonPirate), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change to Ice cube Dragon", Color.white, new IDebugPanel.Function(this.ChangeDragonIceCube), 0));
		this.ShowAllSkins();
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x0012A280 File Offset: 0x00128480
	public override void OnDisable()
	{
	}

	// Token: 0x06004435 RID: 17461 RVA: 0x0012A284 File Offset: 0x00128484
	public override void Update()
	{
	}

	// Token: 0x06004436 RID: 17462 RVA: 0x0012A288 File Offset: 0x00128488
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x0012A2A8 File Offset: 0x001284A8
	private void ClearDragons(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragons();
			UserState.Instance.ChangeDragon(0, true);
		}
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x0012A2DC File Offset: 0x001284DC
	private void ClearDragonsSkins(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragonsSkins();
		}
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x0012A2F8 File Offset: 0x001284F8
	private void UpdateDragon(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AllowSync(true);
		int intParam = buttonInfo.IntParam;
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(i);
			if (dragonOwnedById != null)
			{
				for (int j = 0; j < intParam * 2; j++)
				{
					UserState.Instance.AddExperienceToDragon(dragonOwnedById.Id, false, false, Mathf.CeilToInt((float)dragonOwnedById.GetNextLevelExperience() / 2f), "g", "-1", 1);
				}
			}
		}
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x0600443A RID: 17466 RVA: 0x0012A3A0 File Offset: 0x001285A0
	private void ChangeSkinDragon(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		int intParam = buttonInfo.IntParam;
		int num = intParam / 1000;
		int num2 = intParam % 1000;
		DragonData dragonById = GameData.Instance.GetDragonById(num);
		if (UserState.Instance.HasSkinOwned(dragonById, num2) && num == UserState.Instance.CurrentDragonID)
		{
			UserState.Instance.SelectSkin(dragonById, num2, true);
			if (IGameController.IGCInstance && IGameController.IGCInstance.PlayerControllerProxyRef != null)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<SkinEffect>().ApplySkin(num, num2, 1);
			}
		}
	}

	// Token: 0x0600443B RID: 17467 RVA: 0x0012A438 File Offset: 0x00128638
	private void ShowAllSkins()
	{
		for (int i = 0; i < GameData.Instance.GetDragonSkinCount(); i++)
		{
			List<SkinsDragon> dragonSkinsByDragonId = GameData.Instance.GetDragonSkinsByDragonId(i);
			for (int j = 0; j < dragonSkinsByDragonId.Count; j++)
			{
				this._buttons.Add(new IDebugPanel.DebugButtonInfo("Change skin to " + ServiceLocator.Instance.LocalizationManager.GetWord(dragonSkinsByDragonId[j].Name, null), Color.white, new IDebugPanel.Function(this.ChangeSkinDragon), i * 1000 + j));
			}
		}
	}

	// Token: 0x0600443C RID: 17468 RVA: 0x0012A4D4 File Offset: 0x001286D4
	private void BuyDragons(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
	}

	// Token: 0x0600443D RID: 17469 RVA: 0x0012A4E0 File Offset: 0x001286E0
	private void UnlockDragons(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockAllDragons();
	}

	// Token: 0x0600443E RID: 17470 RVA: 0x0012A4EC File Offset: 0x001286EC
	private void ChangeDragonFire(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(0, true);
		DebugDragonPanel.ChangeDragon(0);
	}

	// Token: 0x0600443F RID: 17471 RVA: 0x0012A50C File Offset: 0x0012870C
	private void ChangeDragonEarth(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(1, true);
		DebugDragonPanel.ChangeDragon(1);
	}

	// Token: 0x06004440 RID: 17472 RVA: 0x0012A52C File Offset: 0x0012872C
	private void ChangeDragonFireEarth(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(2, true);
		DebugDragonPanel.ChangeDragon(2);
	}

	// Token: 0x06004441 RID: 17473 RVA: 0x0012A54C File Offset: 0x0012874C
	private void ChangeDragonMetal(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(4, true);
		DebugDragonPanel.ChangeDragon(4);
	}

	// Token: 0x06004442 RID: 17474 RVA: 0x0012A56C File Offset: 0x0012876C
	private void ChangeDragonPlant(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(3, true);
		DebugDragonPanel.ChangeDragon(3);
	}

	// Token: 0x06004443 RID: 17475 RVA: 0x0012A58C File Offset: 0x0012878C
	private void ChangeDragonPharaoh(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(5, true);
		DebugDragonPanel.ChangeDragon(5);
	}

	// Token: 0x06004444 RID: 17476 RVA: 0x0012A5AC File Offset: 0x001287AC
	private void ChangeDragonBlizzard(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(6, true);
		DebugDragonPanel.ChangeDragon(6);
	}

	// Token: 0x06004445 RID: 17477 RVA: 0x0012A5CC File Offset: 0x001287CC
	private void ChangeDragonPirate(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(7, true);
		DebugDragonPanel.ChangeDragon(7);
	}

	// Token: 0x06004446 RID: 17478 RVA: 0x0012A5EC File Offset: 0x001287EC
	private void ChangeDragonIceCube(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminBuyAllDragons();
		UserState.Instance.ChangeDragon(8, true);
		DebugDragonPanel.ChangeDragon(8);
	}

	// Token: 0x06004447 RID: 17479 RVA: 0x0012A60C File Offset: 0x0012880C
	public static void ChangeDragon(int id)
	{
		if (GameController.instance)
		{
			GameController.instance.ChangeDragon(id, Vector3.zero, Quaternion.identity);
		}
	}

	// Token: 0x06004448 RID: 17480 RVA: 0x0012A640 File Offset: 0x00128840
	private void LevelDownAllDragons(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminLevelDownAllDragons();
	}

	// Token: 0x06004449 RID: 17481 RVA: 0x0012A64C File Offset: 0x0012884C
	private void LevelUpAllDragons(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminLevelUpAllDragons();
	}

	// Token: 0x0600444A RID: 17482 RVA: 0x0012A658 File Offset: 0x00128858
	private void CleanCap(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.ClearDragons();
		UserState.Instance.AddCoins(1000000, true, false, string.Empty, string.Empty);
		UserState.Instance.AddGems(100000, false, false, string.Empty, string.Empty);
		UserState.Instance.SaveState(true);
	}

	// Token: 0x04003573 RID: 13683
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
