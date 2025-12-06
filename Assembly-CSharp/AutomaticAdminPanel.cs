using System;
using UnityEngine;

// Token: 0x02000933 RID: 2355
public class AutomaticAdminPanel : MonoBehaviour
{
	// Token: 0x060043A1 RID: 17313 RVA: 0x00128070 File Offset: 0x00126270
	public void Start()
	{
		this._cheatPanel = new DebugCheatPanel();
		this._resourcesPanel = new DebugResourcesPanel();
		this._giveCrystalsPanel = new DebugGiveCrystalsPanel();
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x00128094 File Offset: 0x00126294
	public void PassLevel()
	{
		Debug.Log("pressed button1 - PassLevel");
		this._cheatPanel.PassLevelMethod();
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x001280AC File Offset: 0x001262AC
	public void PassLevelToGUI()
	{
		Debug.Log("pressed button2 - PassLevelToGUI");
		this._cheatPanel.PassLevelByGUIMethod();
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x001280C4 File Offset: 0x001262C4
	public void FillLives()
	{
		Debug.Log("pressed button3 - FillLives");
		this._resourcesPanel.FillLivesMethod();
	}

	// Token: 0x060043A5 RID: 17317 RVA: 0x001280DC File Offset: 0x001262DC
	public void FillCoins()
	{
		Debug.Log("pressed button4 - FillCoins");
		this._resourcesPanel.FillCoinsMethod();
	}

	// Token: 0x060043A6 RID: 17318 RVA: 0x001280F4 File Offset: 0x001262F4
	public void ResetUser()
	{
		Debug.Log("pressed button5 - ResetUser");
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.RestartApp();
	}

	// Token: 0x060043A7 RID: 17319 RVA: 0x00128128 File Offset: 0x00126328
	public void GiveEpisode1Crystals()
	{
		Debug.Log("pressed button6 - GiveEpisode1Crystals");
		this._giveCrystalsPanel.GiveCrystalsForEpisode1();
	}

	// Token: 0x060043A8 RID: 17320 RVA: 0x00128140 File Offset: 0x00126340
	public void OpenAdminPanel()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x060043A9 RID: 17321 RVA: 0x00128150 File Offset: 0x00126350
	public void CloseAdminPanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0400355E RID: 13662
	public AdminPanel adminPanel;

	// Token: 0x0400355F RID: 13663
	private DebugCheatPanel _cheatPanel;

	// Token: 0x04003560 RID: 13664
	private DebugResourcesPanel _resourcesPanel;

	// Token: 0x04003561 RID: 13665
	private DebugGiveCrystalsPanel _giveCrystalsPanel;
}
