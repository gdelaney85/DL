using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000942 RID: 2370
public class DebugFastTrackLevels : IDebugPanel
{
	// Token: 0x06004467 RID: 17511 RVA: 0x0012AC08 File Offset: 0x00128E08
	public DebugFastTrackLevels(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x06004468 RID: 17512 RVA: 0x0012AC14 File Offset: 0x00128E14
	public override void Start()
	{
	}

	// Token: 0x06004469 RID: 17513 RVA: 0x0012AC18 File Offset: 0x00128E18
	public override void OnDestroy()
	{
	}

	// Token: 0x0600446A RID: 17514 RVA: 0x0012AC1C File Offset: 0x00128E1C
	public override void OnDisable()
	{
	}

	// Token: 0x0600446B RID: 17515 RVA: 0x0012AC20 File Offset: 0x00128E20
	public override void Update()
	{
	}

	// Token: 0x0600446C RID: 17516 RVA: 0x0012AC24 File Offset: 0x00128E24
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("NONE", Color.white, new IDebugPanel.Function(this.SetFastTrackLevelNone), 0));
		List<LevelData> allLevels = GameData.Instance.LevelsMicro.GetAllLevels();
		allLevels.Sort((LevelData x, LevelData y) => x.SceneName.CompareTo(y.SceneName));
		for (int i = 0; i < allLevels.Count; i++)
		{
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(allLevels[i].SceneName, Color.white, new IDebugPanel.Function(this.SetOnlyFastTrackLevel), allLevels[i].Id));
		}
	}

	// Token: 0x0600446D RID: 17517 RVA: 0x0012ACE8 File Offset: 0x00128EE8
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x0600446E RID: 17518 RVA: 0x0012AD08 File Offset: 0x00128F08
	private void SetFastTrackLevelNone(IDebugPanel.DebugButtonInfo button)
	{
		MicroSeriesUserState.AdminForceMicroLevel = -1;
	}

	// Token: 0x0600446F RID: 17519 RVA: 0x0012AD10 File Offset: 0x00128F10
	private void SetOnlyFastTrackLevel(IDebugPanel.DebugButtonInfo button)
	{
		MicroSeriesUserState.AdminForceMicroLevel = button.IntParam;
	}

	// Token: 0x04003589 RID: 13705
	private List<IDebugPanel.DebugButtonInfo> _buttons;
}
