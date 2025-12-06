using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000947 RID: 2375
public class DebugLevelDesignPanel : IDebugPanel
{
	// Token: 0x060044BE RID: 17598 RVA: 0x0012C794 File Offset: 0x0012A994
	public DebugLevelDesignPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x0012C7A0 File Offset: 0x0012A9A0
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("TESTMODE", Color.white, new IDebugPanel.Function(this.TestModeOn), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Levels", Color.white, new IDebugPanel.Function(this.ShowLevels), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("TEST Levels", Color.white, new IDebugPanel.Function(this.ShowTestLevels), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Force Fast Track", Color.white, new IDebugPanel.Function(this.ShowFastTrackLevels), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Full Micro Series", Color.white, new IDebugPanel.Function(this.ResetFullMicroSeries), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Reset Micro Series", Color.white, new IDebugPanel.Function(this.ResetMicroSeries), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Automatic Debug Micro Series", Color.white, new IDebugPanel.Function(this.AutomaticDebugMicroSeries), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Select Dragon By SKill", Color.white, new IDebugPanel.Function(this.OpenDragonSkillDebug), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Give Level Crystals", Color.white, new IDebugPanel.Function(this.GiveLevelCrystals), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Automatic Debug Episode Nodes", Color.white, new IDebugPanel.Function(this.DebugEpisodeNodes), 0));
		this._levelPanel = new DebugLevelPanel(this._rootPanel, this);
		this._levelPanel.Start();
		this._testLevelsPanel = new DebugTestLevelsPanel(this._rootPanel, this);
		this._testLevelsPanel.Start();
		this._fastTrackLevelsPanel = new DebugFastTrackLevels(this._rootPanel, this);
		this._fastTrackLevelsPanel.Start();
		this._dragonChangeBySkill = new DebugDragonChangeBySkill(this._rootPanel, this);
		this._dragonChangeBySkill.Start();
		this._crystalsPanel = new DebugGiveCrystalsPanel(this._rootPanel, this);
		this._crystalsPanel.Start();
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x0012C9D0 File Offset: 0x0012ABD0
	public override void OnDestroy()
	{
		if (this._levelPanel != null)
		{
			this._levelPanel.OnDestroy();
		}
		if (this._testLevelsPanel != null)
		{
			this._testLevelsPanel.OnDestroy();
		}
		if (this._fastTrackLevelsPanel != null)
		{
			this._fastTrackLevelsPanel.OnDestroy();
		}
		if (this._dragonChangeBySkill != null)
		{
			this._dragonChangeBySkill.OnDestroy();
		}
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x0012CA38 File Offset: 0x0012AC38
	public override void OnEnable()
	{
	}

	// Token: 0x060044C2 RID: 17602 RVA: 0x0012CA3C File Offset: 0x0012AC3C
	public override void OnDisable()
	{
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x0012CA40 File Offset: 0x0012AC40
	public override void Update()
	{
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x0012CA44 File Offset: 0x0012AC44
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x0012CA64 File Offset: 0x0012AC64
	private void GiveLevelCrystals(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._crystalsPanel);
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x0012CA78 File Offset: 0x0012AC78
	private void TestModeOn(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<BasicPackLogicGO>();
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x0012CA94 File Offset: 0x0012AC94
	private void ShowLevels(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._levelPanel);
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x0012CAA8 File Offset: 0x0012ACA8
	private void ShowTestLevels(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._testLevelsPanel);
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x0012CABC File Offset: 0x0012ACBC
	private void ResetMicroSeries(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveAndResetMicroSeries(false);
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x0012CACC File Offset: 0x0012ACCC
	private void ResetFullMicroSeries(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminRemoveAndResetMicroSeries(true);
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x0012CADC File Offset: 0x0012ACDC
	private void ShowFastTrackLevels(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._fastTrackLevelsPanel);
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x0012CAF0 File Offset: 0x0012ACF0
	private void AutomaticDebugMicroSeries(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		MicroSeriesUserState.AdminAutomaticDebug = true;
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x0012CAF8 File Offset: 0x0012ACF8
	private void OpenDragonSkillDebug(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._rootPanel.SetCurrentPanel(this._dragonChangeBySkill);
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x0012CB0C File Offset: 0x0012AD0C
	private void DebugEpisodeNodes(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		new GameObject
		{
			name = "Automatic Debug Episode Nodes"
		}.AddComponent<TestEpisodeNodes>();
		this._rootPanel.CloseAdminPanel();
	}

	// Token: 0x04003599 RID: 13721
	private DebugLevelPanel _levelPanel;

	// Token: 0x0400359A RID: 13722
	private DebugTestLevelsPanel _testLevelsPanel;

	// Token: 0x0400359B RID: 13723
	private DebugFastTrackLevels _fastTrackLevelsPanel;

	// Token: 0x0400359C RID: 13724
	private DebugDragonChangeBySkill _dragonChangeBySkill;

	// Token: 0x0400359D RID: 13725
	private DebugGiveCrystalsPanel _crystalsPanel;

	// Token: 0x0400359E RID: 13726
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
