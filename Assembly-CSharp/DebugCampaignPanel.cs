using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000936 RID: 2358
public class DebugCampaignPanel : IDebugPanel
{
	// Token: 0x060043B6 RID: 17334 RVA: 0x00128298 File Offset: 0x00126498
	public DebugCampaignPanel(GAMEMODE mode, AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
		this._mode = mode;
	}

	// Token: 0x060043B7 RID: 17335 RVA: 0x001282AC File Offset: 0x001264AC
	public override void Start()
	{
	}

	// Token: 0x060043B8 RID: 17336 RVA: 0x001282B0 File Offset: 0x001264B0
	public override void OnDestroy()
	{
	}

	// Token: 0x060043B9 RID: 17337 RVA: 0x001282B4 File Offset: 0x001264B4
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._panels = new List<DebugCampaignPhasePanel>();
		Dictionary<string, CampaignPhaseData> campaigns = GameData.Instance.GetCampaigns(this._mode);
		if (campaigns == null)
		{
			return;
		}
		foreach (KeyValuePair<string, CampaignPhaseData> keyValuePair in campaigns)
		{
			this._panels.Add(new DebugCampaignPhasePanel(this._mode, keyValuePair.Key, this._rootPanel, this));
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(keyValuePair.Key, Color.white, new IDebugPanel.Function(this.CompleteCampaignPhase), 0));
		}
	}

	// Token: 0x060043BA RID: 17338 RVA: 0x0012838C File Offset: 0x0012658C
	public override void OnDisable()
	{
	}

	// Token: 0x060043BB RID: 17339 RVA: 0x00128390 File Offset: 0x00126590
	public override void Update()
	{
	}

	// Token: 0x060043BC RID: 17340 RVA: 0x00128394 File Offset: 0x00126594
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060043BD RID: 17341 RVA: 0x001283B4 File Offset: 0x001265B4
	private void CompleteCampaignPhase(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		DebugCampaignPhasePanel debugCampaignPhasePanel = this._panels.Find((DebugCampaignPhasePanel debugPanel) => debugPanel.CampaignId == buttonInfo.Text);
		if (debugCampaignPhasePanel != null)
		{
			this._rootPanel.SetCurrentPanel(debugCampaignPhasePanel);
		}
	}

	// Token: 0x04003563 RID: 13667
	private GAMEMODE _mode;

	// Token: 0x04003564 RID: 13668
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x04003565 RID: 13669
	private List<DebugCampaignPhasePanel> _panels;
}
