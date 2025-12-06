using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000948 RID: 2376
public class DebugLevelPanel : IDebugPanel
{
	// Token: 0x060044CF RID: 17615 RVA: 0x0012CB3C File Offset: 0x0012AD3C
	public DebugLevelPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._episodePanel = new DebugCampaignPanel(GAMEMODE.EPISODE, rootPanel, this);
	}

	// Token: 0x060044D0 RID: 17616 RVA: 0x0012CB54 File Offset: 0x0012AD54
	public override void Start()
	{
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x0012CB58 File Offset: 0x0012AD58
	public override void OnDestroy()
	{
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x0012CB5C File Offset: 0x0012AD5C
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Complete Episodes", Color.white, new IDebugPanel.Function(this.CompleteEpisodes), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Unlock Game Modes", Color.white, new IDebugPanel.Function(this.UnlockGameModes), 0));
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x0012CBC4 File Offset: 0x0012ADC4
	public override void OnDisable()
	{
	}

	// Token: 0x060044D4 RID: 17620 RVA: 0x0012CBC8 File Offset: 0x0012ADC8
	public override void Update()
	{
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x0012CBCC File Offset: 0x0012ADCC
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x0012CBEC File Offset: 0x0012ADEC
	private void CompleteEpisodes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._episodePanel);
	}

	// Token: 0x060044D7 RID: 17623 RVA: 0x0012CC00 File Offset: 0x0012AE00
	private void UnlockGameModes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockGameModes();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x060044D8 RID: 17624 RVA: 0x0012CC18 File Offset: 0x0012AE18
	private void UnlockEpisodes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AminUnlockEpisodes();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x060044D9 RID: 17625 RVA: 0x0012CC30 File Offset: 0x0012AE30
	private void UnlockAll(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminUnlockGameModes();
		UserState.Instance.AminUnlockEpisodes();
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.SetMessagesTime();
		}
	}

	// Token: 0x0400359F RID: 13727
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x040035A0 RID: 13728
	private DebugCampaignPanel _episodePanel;
}
