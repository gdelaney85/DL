using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000937 RID: 2359
public class DebugCampaignPhasePanel : IDebugPanel
{
	// Token: 0x060043BE RID: 17342 RVA: 0x001283F8 File Offset: 0x001265F8
	public DebugCampaignPhasePanel(GAMEMODE mode, string campaignId, AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._mode = mode;
		this._campaignId = campaignId;
	}

	// Token: 0x17000891 RID: 2193
	// (get) Token: 0x060043BF RID: 17343 RVA: 0x00128414 File Offset: 0x00126614
	public string CampaignId
	{
		get
		{
			return this._campaignId;
		}
	}

	// Token: 0x060043C0 RID: 17344 RVA: 0x0012841C File Offset: 0x0012661C
	public override void Start()
	{
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x00128420 File Offset: 0x00126620
	public override void OnDestroy()
	{
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x00128424 File Offset: 0x00126624
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(this._mode);
		if (containerLevel == null)
		{
			return;
		}
		Dictionary<int, LevelData> levels = containerLevel.GetLevels(this._campaignId);
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> keyValuePair in levels)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(keyValuePair.Key.ToString(), Color.white, new IDebugPanel.Function(this.CompleteLevel), keyValuePair.Key));
		}
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x001284F0 File Offset: 0x001266F0
	public override void OnDisable()
	{
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x001284F4 File Offset: 0x001266F4
	public override void Update()
	{
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x001284F8 File Offset: 0x001266F8
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060043C6 RID: 17350 RVA: 0x00128518 File Offset: 0x00126718
	private void CompleteLevel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(this._mode, this._campaignId, buttonInfo.IntParam, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x04003566 RID: 13670
	private GAMEMODE _mode;

	// Token: 0x04003567 RID: 13671
	private string _campaignId;

	// Token: 0x04003568 RID: 13672
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
