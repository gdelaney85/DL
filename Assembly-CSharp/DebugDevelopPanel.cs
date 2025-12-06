using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200093B RID: 2363
public class DebugDevelopPanel : IDebugPanel
{
	// Token: 0x06004408 RID: 17416 RVA: 0x001296E4 File Offset: 0x001278E4
	public DebugDevelopPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004409 RID: 17417 RVA: 0x001296F8 File Offset: 0x001278F8
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Enable facebook gift", Color.white, new IDebugPanel.Function(this.EnableFacebookGift), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show shop in game", Color.white, new IDebugPanel.Function(this.PushPopupInGameShop), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Thorw tuto", Color.white, new IDebugPanel.Function(this.ThrowRecommendedTuto), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Endless Energy", Color.white, new IDebugPanel.Function(this.EndlessEnergy), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Life Particles Player", Color.white, new IDebugPanel.Function(this.ShowLifeParticlesPlayer), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Life Particles Enemies", Color.white, new IDebugPanel.Function(this.ShowLifeParticlesEnemies), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show LifeBar Always", Color.white, new IDebugPanel.Function(this.ShowLifeBarAlways), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 0", Color.white, new IDebugPanel.Function(this.SetLifesToZero), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 1", Color.white, new IDebugPanel.Function(this.SetLifesToOne), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 4", Color.white, new IDebugPanel.Function(this.SetLifesToFour), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 5", Color.white, new IDebugPanel.Function(this.SetLifesToFive), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 10", Color.white, new IDebugPanel.Function(this.SetLifesToTen), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Lifes To 15", Color.white, new IDebugPanel.Function(this.SetLifesToFifteen), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Procedural 2D", Color.white, new IDebugPanel.Function(this.GoToProcedural2D), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Procedural 3D", Color.white, new IDebugPanel.Function(this.GoToProcedural3D), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Particles", Color.white, new IDebugPanel.Function(this.ToggleParticles), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Show NODEMAP notif", Color.white, new IDebugPanel.Function(this.ShowNodeMapNotifications), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Hide NODEMAP notif", Color.white, new IDebugPanel.Function(this.HideNodeMapNotifications), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Decrement Build Version", Color.white, new IDebugPanel.Function(this.DecrementAppVersion), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Correct Build Version", Color.white, new IDebugPanel.Function(this.CorrectAppVersion), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Increment Build Version", Color.white, new IDebugPanel.Function(this.IncrementAppVersion), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo(this.GetcorrectSaveName(), Color.white, new IDebugPanel.Function(this.DisableUserState), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Boss Plant", Color.white, new IDebugPanel.Function(this.BossPlant), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Boss Spiky", Color.white, new IDebugPanel.Function(this.BossSpiky), 0));
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x00129ABC File Offset: 0x00127CBC
	public override void OnDestroy()
	{
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x00129AC0 File Offset: 0x00127CC0
	public override void OnEnable()
	{
	}

	// Token: 0x0600440C RID: 17420 RVA: 0x00129AC4 File Offset: 0x00127CC4
	public override void OnDisable()
	{
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x00129AC8 File Offset: 0x00127CC8
	public override void Update()
	{
	}

	// Token: 0x0600440E RID: 17422 RVA: 0x00129ACC File Offset: 0x00127CCC
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600440F RID: 17423 RVA: 0x00129AEC File Offset: 0x00127CEC
	private void DisableUserState(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._saveUserStateForItems = !this._saveUserStateForItems;
		int value = (!this._saveUserStateForItems) ? 0 : 1;
		PlayerPrefs.SetInt("SaveUserStateForItems", value);
		buttonInfo.Text = this.GetcorrectSaveName();
	}

	// Token: 0x06004410 RID: 17424 RVA: 0x00129B34 File Offset: 0x00127D34
	private string GetcorrectSaveName()
	{
		bool flag = true;
		if (PlayerPrefs.HasKey("SaveUserStateForItems"))
		{
			flag = (PlayerPrefs.GetInt("SaveUserStateForItems") == 1);
		}
		this._saveUserStateForItems = flag;
		if (flag)
		{
			return "Disable Save State for items";
		}
		return "Enable Save State for items";
	}

	// Token: 0x06004411 RID: 17425 RVA: 0x00129B84 File Offset: 0x00127D84
	private void EnableFacebookGift(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminEnableFacebookGift();
	}

	// Token: 0x06004412 RID: 17426 RVA: 0x00129B90 File Offset: 0x00127D90
	private void ThrowRecommendedTuto(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ItemData itemById = GameData.Instance.GetItemById(8);
		UnityEngine.Object.FindObjectOfType<BoosterInventoryController>().SetRecommendedBooster(itemById);
	}

	// Token: 0x06004413 RID: 17427 RVA: 0x00129BB4 File Offset: 0x00127DB4
	private void PushPopupInGameShop(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP, true);
	}

	// Token: 0x06004414 RID: 17428 RVA: 0x00129BC4 File Offset: 0x00127DC4
	private void SetLifesToZero(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(0);
	}

	// Token: 0x06004415 RID: 17429 RVA: 0x00129BD4 File Offset: 0x00127DD4
	private void SetLifesToOne(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(1);
	}

	// Token: 0x06004416 RID: 17430 RVA: 0x00129BE4 File Offset: 0x00127DE4
	private void SetLifesToFour(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(4);
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x00129BF4 File Offset: 0x00127DF4
	private void SetLifesToFive(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(5);
	}

	// Token: 0x06004418 RID: 17432 RVA: 0x00129C04 File Offset: 0x00127E04
	private void SetLifesToTen(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(10);
	}

	// Token: 0x06004419 RID: 17433 RVA: 0x00129C14 File Offset: 0x00127E14
	private void SetLifesToFifteen(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(15);
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x00129C24 File Offset: 0x00127E24
	private void GoToProcedural2D(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("scene2DProcedural");
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x00129C30 File Offset: 0x00127E30
	private void GoToProcedural3D(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("scene3DProceduralLevel");
	}

	// Token: 0x0600441C RID: 17436 RVA: 0x00129C3C File Offset: 0x00127E3C
	private void ShowNodeMapNotifications(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = true;
		}
	}

	// Token: 0x0600441D RID: 17437 RVA: 0x00129C5C File Offset: 0x00127E5C
	private void HideNodeMapNotifications(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = false;
		}
	}

	// Token: 0x0600441E RID: 17438 RVA: 0x00129C7C File Offset: 0x00127E7C
	private void ToggleParticles(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		bool flag = buttonInfo.Color == Color.red;
		buttonInfo.Color = ((!flag) ? Color.red : Color.green);
		ParticleSystem[] array = UnityEngine.Object.FindObjectsOfType(typeof(ParticleSystem)) as ParticleSystem[];
		foreach (ParticleSystem particleSystem in array)
		{
			particleSystem.enableEmission = flag;
		}
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x00129CFC File Offset: 0x00127EFC
	private void CorrectAppVersion(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		PlayerPrefs.SetInt("pref_versionExtra", 0);
	}

	// Token: 0x06004420 RID: 17440 RVA: 0x00129D0C File Offset: 0x00127F0C
	private void DecrementAppVersion(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		int @int = PlayerPrefs.GetInt("pref_versionExtra");
		PlayerPrefs.SetInt("pref_versionExtra", @int - 1);
	}

	// Token: 0x06004421 RID: 17441 RVA: 0x00129D34 File Offset: 0x00127F34
	private void IncrementAppVersion(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		int @int = PlayerPrefs.GetInt("pref_versionExtra");
		PlayerPrefs.SetInt("pref_versionExtra", @int + 1);
	}

	// Token: 0x06004422 RID: 17442 RVA: 0x00129D5C File Offset: 0x00127F5C
	private void ShowLifeParticlesPlayer(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GUILifeDragon.LifeParticlesPlayer = !GUILifeDragon.LifeParticlesPlayer;
	}

	// Token: 0x06004423 RID: 17443 RVA: 0x00129D6C File Offset: 0x00127F6C
	private void ShowLifeParticlesEnemies(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GUILifeEnemy.LifeParticlesEnemies = !GUILifeEnemy.LifeParticlesEnemies;
	}

	// Token: 0x06004424 RID: 17444 RVA: 0x00129D7C File Offset: 0x00127F7C
	private void ShowLifeBarAlways(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		IEnemy.ShowLifeBar = !IEnemy.ShowLifeBar;
	}

	// Token: 0x06004425 RID: 17445 RVA: 0x00129D8C File Offset: 0x00127F8C
	private void BossPlant(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("level_boss_plant");
	}

	// Token: 0x06004426 RID: 17446 RVA: 0x00129D98 File Offset: 0x00127F98
	private void BossSpiky(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("level_boss_spiky");
	}

	// Token: 0x06004427 RID: 17447 RVA: 0x00129DA4 File Offset: 0x00127FA4
	private void EndlessEnergy(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		DragonMovementController.AdminEndlessEnergy = true;
	}

	// Token: 0x0400356F RID: 13679
	private const string prefVersionExtra = "pref_versionExtra";

	// Token: 0x04003570 RID: 13680
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x04003571 RID: 13681
	private bool _saveUserStateForItems = true;
}
