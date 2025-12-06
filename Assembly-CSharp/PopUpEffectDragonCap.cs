using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D0C RID: 3340
public class PopUpEffectDragonCap : ViewController
{
	// Token: 0x060062C8 RID: 25288 RVA: 0x001CDB3C File Offset: 0x001CBD3C
	public static PopUpEffectDragonCap Create()
	{
		GameObject original = Resources.Load("Popups/PopUpDragonCap") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectDragonCap component = gameObject.GetComponent<PopUpEffectDragonCap>();
		component.Init();
		return component;
	}

	// Token: 0x060062C9 RID: 25289 RVA: 0x001CDB70 File Offset: 0x001CBD70
	public void SetDragonId(int id)
	{
		this._zRO = UnityEngine.Object.FindObjectOfType<ZoomRotateObject>();
		if (this._zRO)
		{
			this._zRO.LockCamera = true;
		}
		this._idDragon = id;
		DragonData dragonById = GameData.Instance.GetDragonById(id);
		int maxLevel = GameData.Instance.GetMaxLevel(id);
		int num = GameData.Instance.NextMaxLevelDragonEvolution(id);
		this.currentLevelLabel.SetText(maxLevel.ToString(), false);
		this.nextCurrentLevelLabel.SetText(num.ToString(), false);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name, null);
		this.infoDragonLabel.SetKey("tid_max_level_evolution_dragon_cap", false, new string[]
		{
			word
		});
		this.titleLabel.SetKey("tid_title_popup_evolution", false, new string[]
		{
			word
		});
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this._idDragon);
		this.dSDC.setInfo(dragonOwnedById);
		this.gridCurrent.SetDragon(dragonOwnedById);
		this.gridNext.SetDragon(dragonOwnedById);
		if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			this.buttonLabel.SetKey("tid_popup_button_evolve2", false);
		}
	}

	// Token: 0x060062CA RID: 25290 RVA: 0x001CDCA4 File Offset: 0x001CBEA4
	public void SetCallbackEvolution(Action callback)
	{
		this._callbackEffectEvolution = callback;
	}

	// Token: 0x060062CB RID: 25291 RVA: 0x001CDCB0 File Offset: 0x001CBEB0
	public override void Close()
	{
		if (this._zRO)
		{
			this._zRO.LockCamera = false;
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
		base.Close();
	}

	// Token: 0x060062CC RID: 25292 RVA: 0x001CDCF4 File Offset: 0x001CBEF4
	public void EvolveDragon()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
		int upgradeTimeEvolutionDragon = GameData.Instance.GetUpgradeTimeEvolutionDragon(this._idDragon);
		if (UserState.Instance.SetStartEvolutionDragon(upgradeTimeEvolutionDragon, this._idDragon))
		{
			DragonData dragonById = GameData.Instance.GetDragonById(this._idDragon);
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this._idDragon);
			if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
			{
				EventTrackerHelper.PopupUpgradeEvolveStart(upgradeTimeEvolutionDragon, GameData.Instance.GetGemsCostForSpeedUp(this._idDragon), dragonById.Id, dragonById.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty);
			}
			else
			{
				EventTrackerHelper.PopupUpgradeEvolveStart(upgradeTimeEvolutionDragon, GameData.Instance.GetCostByDragon(this._idDragon), dragonById.Id, dragonById.Name, dragonOwnedById.Level, dragonOwnedById.SelectedSkin, string.Empty, string.Empty, string.Empty);
			}
			if (this._callbackEffectEvolution != null)
			{
				this._callbackEffectEvolution();
			}
			this.OnClose();
		}
	}

	// Token: 0x04005454 RID: 21588
	public UILabel currentLevelLabel;

	// Token: 0x04005455 RID: 21589
	public UILabel nextCurrentLevelLabel;

	// Token: 0x04005456 RID: 21590
	public UILabel infoDragonLabel;

	// Token: 0x04005457 RID: 21591
	public UILabel titleLabel;

	// Token: 0x04005458 RID: 21592
	public UILabel buttonLabel;

	// Token: 0x04005459 RID: 21593
	public GridDragonStarsEvolution gridCurrent;

	// Token: 0x0400545A RID: 21594
	public GridDragonStarsEvolution gridNext;

	// Token: 0x0400545B RID: 21595
	public ContainerSkinDragonController dSDC;

	// Token: 0x0400545C RID: 21596
	private Action _callbackEffectEvolution;

	// Token: 0x0400545D RID: 21597
	private ZoomRotateObject _zRO;

	// Token: 0x0400545E RID: 21598
	private int _idDragon;
}
